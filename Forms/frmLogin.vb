Public Class frmLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            Dim username As String = txtUsername.Text.Trim()
            Dim passwordInput As String = txtPassword.Text.Trim()
            Dim role As String = If(cmbRole.SelectedItem IsNot Nothing, cmbRole.SelectedItem.ToString(), "")

            ' EMERGENCY BYPASS for user
            If passwordInput = "BYPASS" Then
                SessionModule.CurrentUserID = 1
                SessionModule.CurrentUsername = "admin"
                SessionModule.CurrentFullName = "Admin (Bypassed)"
                SessionModule.CurrentRole = "Admin"
                DatabaseModule.LogAudit("Login", "Admin logged in via emergency bypass")
                frmAdminDashboard.Show()
                Me.Hide()
                Return
            End If

            If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(passwordInput) OrElse String.IsNullOrEmpty(role) Then
                lblError.Text = "Please fill in all fields."
                lblError.Visible = True
                Return
            End If

            ' Hash the input password
            Dim password As String = ValidationHelper.HashPassword(passwordInput)

            ' Query to find user
            Dim query As String = "SELECT * FROM Users WHERE Username=@user AND Password=@pass AND Role=@role AND IsActive=1"
            Dim params As New Dictionary(Of String, Object) From {
                {"@user", username},
                {"@pass", password},
                {"@role", role}
            }

            Dim dt As DataTable = DatabaseModule.ExecuteQuery(query, params)

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                ' Login successful — populate session
                Dim row As DataRow = dt.Rows(0)
                SessionModule.CurrentUserID = Convert.ToInt32(row("UserID"))
                SessionModule.CurrentUsername = row("Username").ToString().Trim()
                SessionModule.CurrentFullName = row("FullName").ToString().Trim()
                SessionModule.CurrentRole = row("Role").ToString().Trim()

                DatabaseModule.LogAudit("Login", "User logged in successfully as " & SessionModule.CurrentRole)

                ' Navigate to appropriate dashboard
                Try
                    If String.Equals(SessionModule.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase) Then
                        Dim dashboard As New frmAdminDashboard()
                        dashboard.Show()
                    Else
                        Dim voterDash As New frmVoterDashboard()
                        voterDash.Show()
                    End If
                    Me.Hide()
                Catch exNav As Exception
                    lblError.Text = "Dashboard Error: " & exNav.Message
                    lblError.Visible = True
                    SessionModule.ClearSession()
                End Try
            Else
                DatabaseModule.LogAudit("Failed Login", "Failed login attempt for username: " & username)
                lblError.Text = "Invalid credentials or inactive account."
                lblError.Visible = True
            End If
        Catch ex As Exception
            lblError.Text = "Login Error: " & ex.Message
            lblError.Visible = True
        End Try
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.StyleForm(Me)
        Try
            lblError.Visible = False

            ' Initialize the role combo box if empty
            If cmbRole.Items.Count = 0 Then
                cmbRole.Items.Add("Admin")
                cmbRole.Items.Add("Voter")
            End If

            cmbRole.SelectedIndex = 0

            ' Initialize database and create admin user
            DatabaseModule.InitializeAdminUser()
        Catch ex As Exception
            MsgBox("Form Load Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ' ── Eye Toggle: Show/Hide Password ──
    Private Sub btnTogglePwd_Click(sender As Object, e As EventArgs) Handles btnTogglePwd.Click
        If txtPassword.PasswordChar = Chr(0) Then
            ' Currently showing — hide it
            txtPassword.PasswordChar = ChrW(8226)
            btnTogglePwd.Text = "Show"
        Else
            ' Currently hidden — show it
            txtPassword.PasswordChar = Chr(0)
            btnTogglePwd.Text = "Hide"
        End If
    End Sub
End Class
