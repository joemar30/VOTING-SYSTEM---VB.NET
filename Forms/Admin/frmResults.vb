Imports System.Windows.Forms.DataVisualization.Charting
Imports System.IO
Imports System.Linq
Imports System.Drawing.Printing

Public Class frmResults

    Private Sub frmResults_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.StyleForm(Me)
        LoadElections()
        AddBackButton()
    End Sub

    Private Sub AddBackButton()
        Dim btn As New Button()
        btn.Text = "←"
        btn.Size = New Size(40, 40)
        btn.Location = New Point(5, 5)
        btn.FlatStyle = FlatStyle.Flat
        btn.ForeColor = Color.White
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.Transparent
        btn.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        btn.Cursor = Cursors.Hand
        AddHandler btn.Click, Sub(s, e) Me.Close()
        pnlHeader.Controls.Add(btn)
        btn.BringToFront()
    End Sub

    Private Sub LoadElections()
        Try
            Dim dt As DataTable = DatabaseModule.ExecuteQuery("SELECT ElectionID, Title FROM Elections ORDER BY Title")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                cmbElection.DataSource = dt
                cmbElection.DisplayMember = "Title"
                cmbElection.ValueMember = "ElectionID"
            Else
                cmbElection.DataSource = Nothing
            End If
        Catch ex As Exception
            MsgBox("Error loading elections: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnTally_Click(sender As Object, e As EventArgs) Handles btnTally.Click
        If cmbElection.SelectedValue IsNot Nothing Then
            Dim eid = Convert.ToInt32(cmbElection.SelectedValue)
            ShowTally(eid)
            UpdateCharts(eid)
            DatabaseModule.LogAudit("View Tally", "Admin viewed results for election ID: " & eid)
        End If
    End Sub

    Private Sub ShowTally(electionID As Integer)
        Dim query As String = "SELECT " &
            "c.PartyList AS [Party], " &
            "p.PositionName AS [Position], " &
            "c.FullName AS [Candidate], " &
            "COUNT(v.VoteID) AS [Votes] " &
            "FROM Positions p " &
            "INNER JOIN Candidates c ON c.PositionID = p.PositionID " &
            "LEFT JOIN Votes v ON v.CandidateID = c.CandidateID AND v.ElectionID = @eid " &
            "WHERE p.ElectionID = @eid " &
            "GROUP BY c.PartyList, p.PositionName, c.FullName, p.PositionID " &
            "ORDER BY c.PartyList, p.PositionID, [Votes] DESC"

        Dim params As New Dictionary(Of String, Object) From {{"@eid", electionID}}
        Dim dt As DataTable = DatabaseModule.ExecuteQuery(query, params)

        If dt IsNot Nothing Then
            dgvResults.DataSource = dt
            FormatGrid()
        End If

        Dim totalObj = DatabaseModule.ExecuteScalar("SELECT COUNT(DISTINCT VoterID) FROM Votes WHERE ElectionID=@eid", params)
        lblTotalVoters.Text = "Total Participation: " & If(totalObj IsNot Nothing, totalObj.ToString(), "0") & " Voters"
    End Sub

    Private Sub UpdateCharts(electionID As Integer)
        Try
            Dim query As String = "SELECT c.FullName, COUNT(v.VoteID) as VoteCount " &
                                 "FROM Candidates c " &
                                 "JOIN Positions p ON c.PositionID = p.PositionID " &
                                 "LEFT JOIN Votes v ON c.CandidateID = v.CandidateID " &
                                 "WHERE p.ElectionID = @eid " &
                                 "GROUP BY c.FullName"
            Dim params As New Dictionary(Of String, Object) From {{"@eid", electionID}}
            Dim dt As DataTable = DatabaseModule.ExecuteQuery(query, params)

            chartResults.Series("Votes").Points.Clear()
            chartResults.Series("Votes").ChartType = SeriesChartType.Column

            For Each row As DataRow In dt.Rows
                chartResults.Series("Votes").Points.AddXY(row("FullName").ToString(), Convert.ToInt32(row("VoteCount")))
            Next
        Catch ex As Exception
            Debug.WriteLine("Chart Update Error: " & ex.Message)
        End Try
    End Sub

    Private Sub FormatGrid()
        Dim lastParty As String = ""
        For Each row As DataGridViewRow In dgvResults.Rows
            If row.Cells("Party").Value.ToString() = lastParty Then
                row.Cells("Party").Value = ""
            Else
                lastParty = row.Cells("Party").Value.ToString()
                row.DefaultCellStyle.BackColor = Color.WhiteSmoke
            End If
        Next
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            If dgvResults.Rows.Count = 0 Then
                MsgBox("No data to export.", MsgBoxStyle.Information)
                Return
            End If

            Dim sfd As New SaveFileDialog()
            sfd.Filter = "CSV files (*.csv)|*.csv"
            sfd.FileName = "ElectionResults_" & cmbElection.Text.Replace(" ", "_") & "_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"

            If sfd.ShowDialog() = DialogResult.OK Then
                Using sw As New StreamWriter(sfd.FileName)
                    Dim headers = dgvResults.Columns.Cast(Of DataGridViewColumn)().Select(Function(c) """" & c.HeaderText & """")
                    sw.WriteLine(String.Join(",", headers))

                    For Each row As DataGridViewRow In dgvResults.Rows
                        Dim cells = row.Cells.Cast(Of DataGridViewCell)().Select(Function(c) """" & c.Value.ToString().Replace("""", """""") & """")
                        sw.WriteLine(String.Join(",", cells))
                    Next
                End Using
                MsgBox("Results exported successfully!", MsgBoxStyle.Information)
                DatabaseModule.LogAudit("Export Results", "Admin exported results to CSV for " & cmbElection.Text)
            End If
        Catch ex As Exception
            MsgBox("Export Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private WithEvents prntDoc As New PrintDocument()

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If dgvResults.Rows.Count = 0 Then
            MsgBox("Please tally the results first before printing.", MsgBoxStyle.Exclamation)
            Return
        End If

        Dim prntPreview As New PrintPreviewDialog()
        prntPreview.Document = prntDoc
        prntPreview.WindowState = FormWindowState.Maximized
        prntPreview.ShowDialog()
        DatabaseModule.LogAudit("Print Results", "Admin printed results for " & cmbElection.Text)
    End Sub

    Private Sub prntDoc_PrintPage(sender As Object, e As PrintPageEventArgs) Handles prntDoc.PrintPage
        Dim fontHeader As New Font("Segoe UI", 16.0F, FontStyle.Bold)
        Dim fontSubHeader As New Font("Segoe UI", 12.0F, FontStyle.Bold)
        Dim fontBody As New Font("Segoe UI", 10.0F, FontStyle.Regular)
        Dim fontFooter As New Font("Segoe UI", 8.0F, FontStyle.Italic)

        Dim y As Integer = 50
        Dim x As Integer = 50
        Dim rowHeight As Integer = 30
        Dim colWidths As Integer() = {150, 200, 250, 100} ' Party, Position, Candidate, Votes

        ' Header
        e.Graphics.DrawString("OFFICIAL ELECTION RESULTS", fontHeader, Brushes.Black, CSng(x), CSng(y))
        y += 40
        e.Graphics.DrawString("Election: " & cmbElection.Text, fontSubHeader, Brushes.Black, CSng(x), CSng(y))
        y += 25
        e.Graphics.DrawString("Generated on: " & DateTime.Now.ToString("MMMM dd, yyyy HH:mm"), fontBody, Brushes.Black, CSng(x), CSng(y))
        y += 40

        ' Table Headers
        Dim headers As String() = {"Party", "Position", "Candidate", "Votes"}
        For i As Integer = 0 To headers.Length - 1
            Dim colX As Integer = x + colWidths.Take(i).Sum()
            e.Graphics.DrawRectangle(Pens.Black, CInt(colX), CInt(y), CInt(colWidths(i)), CInt(rowHeight))
            e.Graphics.DrawString(headers(i), fontSubHeader, Brushes.Black, CSng(colX + 5), CSng(y + 5))
        Next
        y += rowHeight

        ' Table Body
        For Each row As DataGridViewRow In dgvResults.Rows
            If Not row.IsNewRow Then
                For i As Integer = 0 To 3
                    Dim cellValue As String = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString(), "")
                    Dim colX As Integer = x + colWidths.Take(i).Sum()
                    e.Graphics.DrawRectangle(Pens.Black, CInt(colX), CInt(y), CInt(colWidths(i)), CInt(rowHeight))
                    e.Graphics.DrawString(cellValue, fontBody, Brushes.Black, CSng(colX + 5), CSng(y + 5))
                Next
                y += rowHeight
            End If

            ' Simple page overflow check
            If y > e.MarginBounds.Bottom Then
                e.HasMorePages = True
                Return
            End If
        Next

        y += 40
        e.Graphics.DrawString("--- End of Official Report ---", fontFooter, Brushes.Gray, CSng(x), CSng(y))
    End Sub
End Class
