Imports System.Data.SqlClient

Public Class frmBallot
    ' Stores PositionID -> CandidateID selections
    Private selections As New Dictionary(Of Integer, Integer)
    Private totalPositions As Integer = 0

    Private Sub frmBallot_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Official Ballot"
        LoadBallot()
    End Sub

    Private Sub LoadBallot()
        ' Clear any existing controls from the panel
        pnlBallot.Controls.Clear()
        selections.Clear()

        If SessionModule.CurrentElectionID = 0 Then
            MsgBox("No election selected. Please go back and select an election.", MsgBoxStyle.Exclamation)
            Me.Close()
            Return
        End If

        Dim posQuery As String = "SELECT * FROM Positions WHERE ElectionID=@eid ORDER BY PositionID"
        Dim posParams As New Dictionary(Of String, Object)
        posParams.Add("@eid", SessionModule.CurrentElectionID)
        Dim dtPositions As DataTable = DatabaseModule.ExecuteQuery(posQuery, posParams)

        If dtPositions Is Nothing OrElse dtPositions.Rows.Count = 0 Then
            Dim lblEmpty As New Label()
            lblEmpty.Text = "No positions found for this election."
            lblEmpty.Font = New Font("Segoe UI", 12.0!, FontStyle.Italic)
            lblEmpty.ForeColor = Color.Gray
            lblEmpty.AutoSize = True
            lblEmpty.Location = New Point(20, 20)
            pnlBallot.Controls.Add(lblEmpty)
            Return
        End If

        totalPositions = dtPositions.Rows.Count
        Dim yOffset As Integer = 10

        For Each rowPos As DataRow In dtPositions.Rows
            Dim posID As Integer = Convert.ToInt32(rowPos("PositionID"))
            Dim posName As String = rowPos("PositionName").ToString()

            ' --- Position Header Label ---
            Dim lblPosition As New Label()
            lblPosition.Text = posName.ToUpper()
            lblPosition.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
            lblPosition.Size = New Size(pnlBallot.Width - 20, 28)
            lblPosition.Location = New Point(10, yOffset)
            pnlBallot.Controls.Add(lblPosition)
            yOffset += 34

            ' Load candidates for this position
            Dim candQuery As String = "SELECT * FROM Candidates WHERE PositionID=@pid"
            Dim candParams As New Dictionary(Of String, Object)
            candParams.Add("@pid", posID)
            Dim dtCandidates As DataTable = DatabaseModule.ExecuteQuery(candQuery, candParams)

            If dtCandidates Is Nothing OrElse dtCandidates.Rows.Count = 0 Then
                Dim lblNoCand As New Label()
                lblNoCand.Text = "   No candidates registered for this position."
                lblNoCand.Font = New Font("Segoe UI", 9.0!, FontStyle.Italic)
                lblNoCand.ForeColor = Color.Gray
                lblNoCand.AutoSize = True
                lblNoCand.Location = New Point(20, yOffset)
                pnlBallot.Controls.Add(lblNoCand)
                yOffset += 30
            Else
                For Each rowCand As DataRow In dtCandidates.Rows
                    Dim candID As Integer = Convert.ToInt32(rowCand("CandidateID"))
                    Dim candName As String = rowCand("FullName").ToString()
                    Dim candGrade As String = If(IsDBNull(rowCand("Grade")), "", rowCand("Grade").ToString())
                    Dim candSection As String = If(IsDBNull(rowCand("Section")), "", rowCand("Section").ToString())

                    ' --- Candidate Panel Card ---
                    Dim cardPanel As New Panel()
                    cardPanel.Size = New Size(pnlBallot.Width - 30, 70)
                    cardPanel.Location = New Point(10, yOffset)
                    cardPanel.BorderStyle = BorderStyle.FixedSingle
                    cardPanel.Tag = posID

                    ' --- Candidate Photo ---
                    Dim pic As New PictureBox()
                    pic.Size = New Size(50, 50)
                    pic.Location = New Point(10, 10)
                    pic.SizeMode = PictureBoxSizeMode.StretchImage
                    pic.BorderStyle = BorderStyle.FixedSingle
                    pic.BackColor = Color.LightGray

                    Dim photoPath As String = If(IsDBNull(rowCand("PhotoPath")), "", rowCand("PhotoPath").ToString())
                    If IO.File.Exists(photoPath) Then
                        Try
                            pic.Image = Image.FromFile(photoPath)
                        Catch
                            ' leave default gray
                        End Try
                    End If
                    cardPanel.Controls.Add(pic)

                    ' --- Candidate Name ---
                    Dim lblName As New Label()
                    lblName.Text = candName
                    lblName.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
                    lblName.Location = New Point(70, 10)
                    lblName.Size = New Size(300, 20)
                    cardPanel.Controls.Add(lblName)

                    ' --- Grade & Section ---
                    Dim lblInfo As New Label()
                    lblInfo.Text = "Grade: " & candGrade & "   Section: " & candSection
                    lblInfo.Font = New Font("Segoe UI", 8.0!)
                    lblInfo.ForeColor = Color.Gray
                    lblInfo.Location = New Point(70, 30)
                    lblInfo.Size = New Size(300, 16)
                    cardPanel.Controls.Add(lblInfo)

                    ' --- Radio Button (Vote Selector) ---
                    Dim rb As New RadioButton()
                    rb.Text = "Select"
                    rb.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
                    rb.Location = New Point(cardPanel.Width - 100, 22)
                    rb.Size = New Size(80, 24)
                    rb.Tag = candID.ToString() & "|" & posID.ToString()
                    AddHandler rb.CheckedChanged, AddressOf RadioButton_CheckedChanged
                    cardPanel.Controls.Add(rb)

                    pnlBallot.Controls.Add(cardPanel)
                    yOffset += 78
                Next
            End If

            yOffset += 10
        Next

        ' Update the ballot height to fit all content
        pnlBallot.AutoScrollMinSize = New Size(0, yOffset)
    End Sub

    Private Sub RadioButton_CheckedChanged(sender As Object, e As EventArgs)
        Dim rb As RadioButton = CType(sender, RadioButton)
        If rb.Checked Then
            Dim parts() As String = rb.Tag.ToString().Split("|")
            Dim candID As Integer = Convert.ToInt32(parts(0))
            Dim posID As Integer = Convert.ToInt32(parts(1))
            ' Update or add this position's selection
            selections(posID) = candID
        End If
    End Sub

    Private Sub btnSubmitVote_Click(sender As Object, e As EventArgs) Handles btnSubmitVote.Click
        ' Validate that all positions have a selection
        If selections.Count < totalPositions Then
            MsgBox("Please select a candidate for every position before submitting!", MsgBoxStyle.Exclamation)
            Return
        End If

        If MsgBox("Are you sure you want to submit your vote? This cannot be undone.", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then
            Return
        End If

        Using conn As SqlConnection = DatabaseModule.GetConnection()
            conn.Open()
            Dim trans As SqlTransaction = conn.BeginTransaction()
            Try
                For Each pair As KeyValuePair(Of Integer, Integer) In selections
                    Dim posID As Integer = pair.Key
                    Dim candID As Integer = pair.Value

                    Dim voteQuery As String = "INSERT INTO Votes (ElectionID, VoterID, CandidateID, PositionID) VALUES (@eid, @vid, @cid, @pid)"
                    Using cmd As New SqlCommand(voteQuery, conn, trans)
                        cmd.Parameters.AddWithValue("@eid", SessionModule.CurrentElectionID)
                        cmd.Parameters.AddWithValue("@vid", SessionModule.CurrentUserID)
                        cmd.Parameters.AddWithValue("@cid", candID)
                        cmd.Parameters.AddWithValue("@pid", posID)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                ' Log that this voter has voted
                Dim logQuery As String = "IF EXISTS(SELECT 1 FROM VoterLog WHERE ElectionID=@eid AND VoterID=@vid) " &
                                         "UPDATE VoterLog SET HasVoted=1, VotedAt=GETDATE() WHERE ElectionID=@eid AND VoterID=@vid " &
                                         "ELSE INSERT INTO VoterLog (ElectionID, VoterID, HasVoted, VotedAt) VALUES (@eid, @vid, 1, GETDATE())"

                Using cmdLog As New SqlCommand(logQuery, conn, trans)
                    cmdLog.Parameters.AddWithValue("@eid", SessionModule.CurrentElectionID)
                    cmdLog.Parameters.AddWithValue("@vid", SessionModule.CurrentUserID)
                    cmdLog.ExecuteNonQuery()
                End Using

                trans.Commit()
                ' Show the vote receipt
                Dim receipt As New frmVoteReceipt()
                receipt.Show()
                Me.Close()
            Catch ex As Exception
                trans.Rollback()
                MsgBox("Error submitting vote: " & ex.Message, MsgBoxStyle.Critical)
            End Try
        End Using
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If MsgBox("Are you sure you want to cancel? Your selections will be lost.", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.Yes Then
            Me.Close()
            frmVoterDashboard.Show()
        End If
    End Sub
End Class
