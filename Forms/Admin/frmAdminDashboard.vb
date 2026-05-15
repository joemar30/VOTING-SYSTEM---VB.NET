Public Class frmAdminDashboard
    Private Sub frmAdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.StyleForm(Me)
        Try
            lblWelcome.Text = "Welcome, " & If(String.IsNullOrEmpty(SessionModule.CurrentFullName), "Administrator", SessionModule.CurrentFullName)
            LoadStats()
        Catch ex As Exception
            ' Don't let a stat-load failure block the dashboard from opening
            Debug.WriteLine("Dashboard Load Error: " & ex.Message)
        End Try
    End Sub

    Private Function SafeCount(result As Object) As String
        If result Is Nothing OrElse result Is DBNull.Value Then Return "0"
        Return result.ToString()
    End Function

    Private Sub LoadStats()
        Try
            Dim totalVoters = DatabaseModule.ExecuteScalar("SELECT COUNT(*) FROM Users WHERE Role='Voter'")
            Dim activeElections = DatabaseModule.ExecuteScalar("SELECT COUNT(*) FROM Elections WHERE Status='Active'")
            Dim totalVotes = DatabaseModule.ExecuteScalar("SELECT COUNT(*) FROM Votes")

            lblTotalVoters.Text = "Total Voters: " & SafeCount(totalVoters)
            lblActiveElections.Text = "Active Elections: " & SafeCount(activeElections)
            lblTotalVotes.Text = "Total Votes Cast: " & SafeCount(totalVotes)
        Catch ex As Exception
            lblTotalVoters.Text = "Total Voters: —"
            lblActiveElections.Text = "Active Elections: —"
            lblTotalVotes.Text = "Total Votes Cast: —"
            Debug.WriteLine("LoadStats Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnManageVoters_Click(sender As Object, e As EventArgs) Handles btnManageVoters.Click
        frmManageVoters.Show()
    End Sub

    Private Sub btnManageElections_Click(sender As Object, e As EventArgs) Handles btnManageElections.Click
        frmManageElections.Show()
    End Sub

    Private Sub btnManageCandidates_Click(sender As Object, e As EventArgs) Handles btnManageCandidates.Click
        frmManageCandidates.Show()
    End Sub

    Private Sub btnViewResults_Click(sender As Object, e As EventArgs) Handles btnViewResults.Click
        DatabaseModule.LogAudit("Open Results", "Admin opened results view")
        frmResults.Show()
    End Sub

    Private Sub btnAnalytics_Click(sender As Object, e As EventArgs) Handles btnAnalytics.Click
        DatabaseModule.LogAudit("Open Analytics", "Admin opened voting analytics")
        frmAnalytics.Show()
    End Sub

    Private Sub btnAuditLogs_Click(sender As Object, e As EventArgs) Handles btnAuditLogs.Click
        DatabaseModule.LogAudit("Open Audit Logs", "Admin viewed system audit trail")
        frmAuditLog.Show()
    End Sub

    Private Sub btnBackup_Click(sender As Object, e As EventArgs) Handles btnBackup.Click
        BackupModule.BackupDatabase()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        DatabaseModule.LogAudit("Logout", "Admin logged out")
        SessionModule.ClearSession()
        frmLogin.Show()
        Me.Close()
    End Sub
End Class
