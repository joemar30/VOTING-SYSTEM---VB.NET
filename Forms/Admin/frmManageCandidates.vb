Public Class frmManageCandidates

    Private Sub frmManageCandidates_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.StyleForm(Me)

        ' Ensure ComboBoxes are readable (override any theme styling)
        cmbElection.BackColor = Color.White
        cmbElection.ForeColor = Color.Black
        cmbPosition.BackColor = Color.White
        cmbPosition.ForeColor = Color.Black

        LoadElections()
        AddBackButton()
    End Sub

    ' Programmatically add a minimal Back button
    Private Sub AddBackButton()
        Dim btn As New Button()
        btn.Text = "←"
        btn.Size = New Size(40, 40)
        btn.Location = New Point(10, 10)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.Transparent
        btn.ForeColor = UIHelper.PrimaryColor
        btn.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        btn.Cursor = Cursors.Hand
        AddHandler btn.Click, Sub(s, e) Me.Close()
        Me.Controls.Add(btn)
        btn.BringToFront()
    End Sub

    Private Sub LoadElections()
        Try
            Dim dt As DataTable = DatabaseModule.ExecuteQuery("SELECT ElectionID, Title FROM Elections")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                ' Temporarily detach event to avoid double-fire on binding
                RemoveHandler cmbElection.SelectedIndexChanged, AddressOf cmbElection_SelectedIndexChanged
                cmbElection.DataSource = dt
                cmbElection.DisplayMember = "Title"
                cmbElection.ValueMember = "ElectionID"
                AddHandler cmbElection.SelectedIndexChanged, AddressOf cmbElection_SelectedIndexChanged

                ' Manually load positions for the first election
                If cmbElection.SelectedValue IsNot Nothing Then
                    Dim elecID As Integer = 0
                    If Integer.TryParse(cmbElection.SelectedValue.ToString(), elecID) Then
                        LoadPositions(elecID)
                    End If
                End If
            Else
                cmbElection.DataSource = Nothing
                cmbPosition.DataSource = Nothing
                MsgBox("No elections found. Please create an election first.", MsgBoxStyle.Information)
            End If
        Catch ex As Exception
            MsgBox("Error loading elections: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub cmbElection_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbElection.SelectedIndexChanged
        If cmbElection.SelectedValue IsNot Nothing Then
            Dim elecID As Integer = 0
            If Integer.TryParse(cmbElection.SelectedValue.ToString(), elecID) AndAlso elecID > 0 Then
                LoadPositions(elecID)
            End If
        End If
    End Sub

    Private Sub LoadPositions(electionID As Integer)
        Try
            Dim query As String = "SELECT PositionID, PositionName FROM Positions WHERE ElectionID = @eid ORDER BY PositionName"
            Dim params As New Dictionary(Of String, Object) From {{"@eid", electionID}}
            Dim dt As DataTable = DatabaseModule.ExecuteQuery(query, params)

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                cmbPosition.DataSource = Nothing   ' Reset first to force refresh
                cmbPosition.DataSource = dt
                cmbPosition.DisplayMember = "PositionName"
                cmbPosition.ValueMember = "PositionID"
                cmbPosition.SelectedIndex = 0
                ' Re-apply readable colors after datasource bind
                cmbPosition.BackColor = Color.White
                cmbPosition.ForeColor = Color.Black
            Else
                ' If no positions exist, auto-create defaults
                EnsureDefaultPositions(electionID)
            End If
        Catch ex As Exception
            MsgBox("Error loading positions: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub EnsureDefaultPositions(electionID As Integer)
        Dim defaults As String() = {"President", "Vice President", "Secretary", "Treasurer", "Auditor", "PIO", "Protocol Officer"}
        For Each pName As String In defaults
            Dim query As String = "INSERT INTO Positions (PositionName, ElectionID) VALUES (@name, @eid)"
            Dim params As New Dictionary(Of String, Object) From {{"@name", pName}, {"@eid", electionID}}
            DatabaseModule.ExecuteNonQuery(query, params)
        Next
        LoadPositions(electionID)
    End Sub

    Private Sub btnUploadPhoto_Click(sender As Object, e As EventArgs) Handles btnUploadPhoto.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png"
            If ofd.ShowDialog() = DialogResult.OK Then
                picCandidate.ImageLocation = ofd.FileName
                txtPhotoPath.Text = ofd.FileName
            End If
        End Using
    End Sub

    Private Sub btnAddCandidate_Click(sender As Object, e As EventArgs) Handles btnAddCandidate.Click
        ' Validation
        If String.IsNullOrWhiteSpace(txtFullName.Text) OrElse cmbPosition.SelectedValue Is Nothing Then
            MsgBox("Please enter a name and select a position.", MsgBoxStyle.Exclamation)
            Return
        End If

        Try
            Dim query As String = "INSERT INTO Candidates (FullName, PositionID, Grade, Section, Platform, PartyList, PhotoPath) " &
                                  "VALUES (@name, @posID, @grade, @sec, @plat, @party, @photo)"
            
            Dim params As New Dictionary(Of String, Object) From {
                {"@name", txtFullName.Text.Trim()},
                {"@posID", cmbPosition.SelectedValue},
                {"@grade", txtGrade.Text.Trim()},
                {"@sec", txtSection.Text.Trim()},
                {"@plat", txtPlatform.Text.Trim()},
                {"@party", If(String.IsNullOrWhiteSpace(txtPartyList.Text), "Independent", txtPartyList.Text.Trim())},
                {"@photo", txtPhotoPath.Text.Trim()}
            }

            If DatabaseModule.ExecuteNonQuery(query, params) > 0 Then
                MsgBox("Candidate saved successfully!", MsgBoxStyle.Information)
                ClearFields()
            End If
        Catch ex As Exception
            MsgBox("Error saving candidate: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub ClearFields()
        txtFullName.Clear()
        txtGrade.Clear()
        txtSection.Clear()
        txtPlatform.Clear()
        txtPartyList.Clear()
        txtPhotoPath.Clear()
        picCandidate.Image = Nothing
    End Sub
End Class
