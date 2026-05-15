Public Class frmManageVoters
    Private Sub frmManageVoters_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.StyleForm(Me)
        
        ' Ensure the layout is clean and controls are visible
        SetupLayout()

        LoadVoters()
        SetupGradeAutocomplete()
    End Sub

    Private Sub SetupLayout()
        ' Create a container for the input fields if not already in one
        ' This ensures they stay grouped and accessible
        Dim pnlInputs As New Panel()
        pnlInputs.Name = "pnlInputs"
        pnlInputs.Dock = DockStyle.Left
        pnlInputs.Width = 320
        pnlInputs.Padding = New Padding(20)
        pnlInputs.BackColor = Color.White
        pnlInputs.AutoScroll = True ' Enable scrolling for small screens
        Me.Controls.Add(pnlInputs)

        ' Create a container for the grid
        Dim pnlList As New Panel()
        pnlList.Name = "pnlList"
        pnlList.Dock = DockStyle.Fill
        pnlList.Padding = New Padding(10)
        Me.Controls.Add(pnlList)

        ' Move all input-related controls to the input panel
        Dim inputControls As Control() = {
            Label1, txtFullName,
            Label2, txtStudentID,
            Label3, txtGrade,
            Label4, txtUsername,
            Label5, txtPassword, btnTogglePwd,
            btnAdd, btnDelete, btnBulkImport
        }

        Dim lblTitle As New Label()
        lblTitle.Text = "STUDENT REGISTRATION"
        lblTitle.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
        lblTitle.ForeColor = Color.SteelBlue
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(20, 20)
        pnlInputs.Controls.Add(lblTitle)

        Dim currentY As Integer = 55
        For Each ctrl As Control In inputControls
            If ctrl Is Nothing Then Continue For
            
            pnlInputs.Controls.Add(ctrl)
            
            ' Reposition within the panel for a clean vertical list
            If TypeOf ctrl Is Label Then
                ctrl.Location = New Point(20, currentY)
                currentY += 20
            ElseIf TypeOf ctrl Is TextBox Then
                ctrl.Location = New Point(20, currentY)
                ctrl.Width = pnlInputs.Width - 40
                currentY += 35
            ElseIf TypeOf ctrl Is Button Then
                If ctrl Is btnTogglePwd Then
                    ' Position eye toggle next to password
                    ctrl.Location = New Point(pnlInputs.Width - 70, txtPassword.Top)
                    ctrl.Width = 50
                Else
                    ctrl.Location = New Point(20, currentY)
                    ctrl.Width = pnlInputs.Width - 40
                    currentY += 45
                End If
            End If
        Next

        ' Add a spacer at the bottom
        Dim pnlSpacer As New Panel()
        pnlSpacer.Height = 40
        pnlSpacer.Location = New Point(0, currentY)
        pnlInputs.Controls.Add(pnlSpacer)

        ' Move search and grid to the list panel
        pnlList.Controls.Add(dgvVoters)
        dgvVoters.Dock = DockStyle.Fill
        
        ' Add search bar at the top of the list panel
        Dim pnlSearch As New Panel()
        pnlSearch.Dock = DockStyle.Top
        pnlSearch.Height = 50
        pnlSearch.Padding = New Padding(0, 0, 0, 10)
        pnlList.Controls.Add(pnlSearch)
        pnlSearch.BringToFront()

        pnlSearch.Controls.Add(btnSearch)
        pnlSearch.Controls.Add(txtSearch)
        
        btnSearch.Dock = DockStyle.Right
        btnSearch.Width = 100
        txtSearch.Dock = DockStyle.Fill
        txtSearch.Font = New Font("Segoe UI", 12.0!)
        
        ' Ensure the header stays at the top
        pnlHeader.SendToBack()
        pnlInputs.BringToFront()
        pnlList.BringToFront()
    End Sub

    Private Sub SetupGradeAutocomplete()
        Try
            Dim dt As DataTable = DatabaseModule.ExecuteQuery("SELECT DISTINCT Grade FROM Users WHERE Role='Voter' AND Grade IS NOT NULL")
            Dim source As New AutoCompleteStringCollection()
            
            ' Add some common defaults just in case DB is empty
            source.AddRange(New String() {"Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12", "1ST YEAR", "2ND YEAR", "3RD YEAR", "4TH YEAR"})

            For Each row As DataRow In dt.Rows
                Dim g = row("Grade").ToString()
                If Not source.Contains(g) Then source.Add(g)
            Next

            txtGrade.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            txtGrade.AutoCompleteSource = AutoCompleteSource.CustomSource
            txtGrade.AutoCompleteCustomSource = source
        Catch ex As Exception
            Debug.WriteLine("Autocomplete Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadVoters(Optional search As String = "")
        ' Exclude soft-deleted voters
        Dim query As String = "SELECT UserID, FullName, StudentID, Grade, Username, IsActive FROM Users WHERE Role='Voter' AND (IsDeleted IS NULL OR IsDeleted = 0)"
        Dim params As New Dictionary(Of String, Object)

        If Not String.IsNullOrEmpty(search) Then
            query &= " AND (FullName LIKE @search OR StudentID LIKE @search)"
            params.Add("@search", "%" & search & "%")
        End If

        dgvVoters.DataSource = DatabaseModule.ExecuteQuery(query, params)
        
        ' Optimize column widths to ensure data is visible
        If dgvVoters.Columns.Count > 0 Then
            ' Set specific modes for better visibility
            If dgvVoters.Columns.Contains("FullName") Then
                dgvVoters.Columns("FullName").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                dgvVoters.Columns("FullName").HeaderText = "Full Name"
            End If
            
            If dgvVoters.Columns.Contains("StudentID") Then
                dgvVoters.Columns("StudentID").HeaderText = "Student ID"
                dgvVoters.Columns("StudentID").Width = 100
            End If

            ' Ensure the ID column is small
            If dgvVoters.Columns.Contains("UserID") Then
                dgvVoters.Columns("UserID").Width = 60
            End If
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim fullName = txtFullName.Text.Trim()
        Dim studentID = txtStudentID.Text.Trim()
        Dim grade = txtGrade.Text.Trim()
        Dim username = txtUsername.Text.Trim()
        Dim password = ValidationHelper.HashPassword(txtPassword.Text.Trim())

        If String.IsNullOrEmpty(fullName) Or String.IsNullOrEmpty(studentID) Or String.IsNullOrEmpty(username) Then
            MsgBox("Please fill in required fields.")
            Return
        End If

        ' Check if studentID or username already exists
        Dim checkQuery = "SELECT COUNT(*) FROM Users WHERE StudentID=@sid OR Username=@user"
        Dim checkParams As New Dictionary(Of String, Object) From {
            {"@sid", studentID},
            {"@user", username}
        }

        If Convert.ToInt32(DatabaseModule.ExecuteScalar(checkQuery, checkParams)) > 0 Then
            MsgBox("Student ID or Username already exists.")
            Return
        End If

        Dim insertQuery = "INSERT INTO Users (FullName, StudentID, Grade, Username, Password, Role, IsActive) VALUES (@name, @sid, @grade, @user, @pass, 'Voter', 1)"
        Dim insertParams As New Dictionary(Of String, Object) From {
            {"@name", fullName},
            {"@sid", studentID},
            {"@grade", grade},
            {"@user", username},
            {"@pass", password}
        }

        If DatabaseModule.ExecuteNonQuery(insertQuery, insertParams) > 0 Then
            MsgBox("Voter added successfully.")
            LoadVoters()
            ClearFields()
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadVoters(txtSearch.Text.Trim())
    End Sub

    Private Sub ClearFields()
        txtFullName.Clear()
        txtStudentID.Clear()
        txtGrade.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
    End Sub

    ' ── Eye Toggle: Show/Hide Password ──
    Private Sub btnTogglePwd_Click(sender As Object, e As EventArgs) Handles btnTogglePwd.Click
        If txtPassword.PasswordChar = Chr(0) Then
            txtPassword.PasswordChar = ChrW(8226)
            btnTogglePwd.Text = "Show"
        Else
            txtPassword.PasswordChar = Chr(0)
            btnTogglePwd.Text = "Hide"
        End If
    End Sub

    ' ── Soft-Delete Voter ──
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvVoters.SelectedRows.Count = 0 Then
            MsgBox("Please select a voter row to delete.", MsgBoxStyle.Exclamation, "No Selection")
            Return
        End If

        Dim row As DataGridViewRow = dgvVoters.SelectedRows(0)
        Dim voterID As Integer = Convert.ToInt32(row.Cells("UserID").Value)
        Dim voterName As String = row.Cells("FullName").Value.ToString()

        Dim confirm As MsgBoxResult = MsgBox(
            "Are you sure you want to delete voter:" & vbCrLf &
            "  Name: " & voterName & vbCrLf & vbCrLf &
            "This voter will be deactivated and hidden from the system.",
            MsgBoxStyle.YesNo Or MsgBoxStyle.Exclamation, "Confirm Delete Voter")

        If confirm = MsgBoxResult.Yes Then
            Dim query As String = "UPDATE Users SET IsDeleted = 1, IsActive = 0 WHERE UserID = @id"
            Dim params As New Dictionary(Of String, Object) From {{"@id", voterID}}
            If DatabaseModule.ExecuteNonQuery(query, params) > 0 Then
                MsgBox("Voter '" & voterName & "' has been deleted.", MsgBoxStyle.Information, "Deleted")
                LoadVoters()
            End If
        End If
    End Sub

    ' ── Bulk Import CSV ──
    Private Sub btnBulkImport_Click(sender As Object, e As EventArgs) Handles btnBulkImport.Click
        Dim ofd As New OpenFileDialog()
        ofd.Filter = "CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt"
        ofd.Title = "Select Voters CSV File"

        If ofd.ShowDialog() = DialogResult.OK Then
            Try
                Dim successCount As Integer = 0
                Dim skipCount As Integer = 0
                Dim duplicates As New List(Of String)()

                Using parser As New Microsoft.VisualBasic.FileIO.TextFieldParser(ofd.FileName)
                    parser.TextFieldType = Microsoft.VisualBasic.FileIO.FieldType.Delimited
                    parser.SetDelimiters(",")

                    ' Skip header if it exists
                    Dim firstLine = parser.ReadFields()
                    If firstLine IsNot Nothing AndAlso firstLine(0).ToLower().Contains("name") Then
                        ' It's a header, keep going
                    Else
                        ' Not a header, process this first row
                        ProcessVoterRow(firstLine, successCount, skipCount, duplicates)
                    End If

                    While Not parser.EndOfData
                        Dim fields = parser.ReadFields()
                        ProcessVoterRow(fields, successCount, skipCount, duplicates)
                    End While
                End Using

                Dim msg As String = "Import Completed!" & vbCrLf &
                                   "Successfully added: " & successCount & " voters." & vbCrLf &
                                   "Skipped/Failed: " & skipCount
                If duplicates.Count > 0 Then
                    msg &= vbCrLf & vbCrLf & "Duplicate Student IDs or Usernames found for: " & String.Join(", ", duplicates.Take(5))
                    If duplicates.Count > 5 Then msg &= "..."
                End If

                MsgBox(msg, MsgBoxStyle.Information, "Import Result")
                LoadVoters()

            Catch ex As Exception
                MsgBox("Error importing CSV: " & ex.Message, MsgBoxStyle.Critical, "Import Error")
            End Try
        End If
    End Sub

    Private Sub ProcessVoterRow(fields As String(), ByRef success As Integer, ByRef skip As Integer, ByRef dups As List(Of String))
        If fields Is Nothing OrElse fields.Length < 4 Then
            skip += 1
            Return
        End If

        Dim name = fields(0).Trim()
        Dim sid = fields(1).Trim()
        Dim grade = fields(2).Trim()
        Dim user = fields(3).Trim()
        ' Default password to student ID if not provided in CSV column 5
        Dim passRaw = If(fields.Length >= 5, fields(4).Trim(), sid)
        
        If String.IsNullOrEmpty(name) Or String.IsNullOrEmpty(sid) Or String.IsNullOrEmpty(user) Then
            skip += 1
            Return
        End If

        ' Check duplicates
        Dim checkQuery = "SELECT COUNT(*) FROM Users WHERE StudentID=@sid OR Username=@user"
        Dim checkParams As New Dictionary(Of String, Object) From {{"@sid", sid}, {"@user", user}}
        If Convert.ToInt32(DatabaseModule.ExecuteScalar(checkQuery, checkParams)) > 0 Then
            dups.Add(sid)
            skip += 1
            Return
        End If

        ' Insert
        Dim passHash = ValidationHelper.HashPassword(passRaw)
        Dim query = "INSERT INTO Users (FullName, StudentID, Grade, Username, Password, Role, IsActive) VALUES (@n, @s, @g, @u, @p, 'Voter', 1)"
        Dim params As New Dictionary(Of String, Object) From {
            {"@n", name}, {"@s", sid}, {"@g", grade}, {"@u", user}, {"@p", passHash}
        }

        If DatabaseModule.ExecuteNonQuery(query, params) > 0 Then
            success += 1
        Else
            skip += 1
        End If
    End Sub

    ' ── Back Button ──
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub
End Class
