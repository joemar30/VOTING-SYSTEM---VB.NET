Public Class frmElectionHistory

    Private Sub frmElectionHistory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadHistory()
    End Sub

    Private Sub LoadHistory()
        Dim query As String =
            "SELECT HistoryID, ElectionID, Title, Description, StartDate, EndDate, Status, DeletedAt, DeletedBy " &
            "FROM ElectionHistory ORDER BY DeletedAt DESC"
        Dim dt As DataTable = DatabaseModule.ExecuteQuery(query)
        If dt IsNot Nothing Then
            dgvHistory.DataSource = dt
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End If
    End Sub

    ' ── Restore a selected archived election back to Elections table ──
    Private Sub btnRestore_Click(sender As Object, e As EventArgs) Handles btnRestore.Click
        If dgvHistory.SelectedRows.Count = 0 Then
            MsgBox("Please select an archived election to restore.", MsgBoxStyle.Exclamation, "No Selection")
            Return
        End If

        Dim row As DataGridViewRow = dgvHistory.SelectedRows(0)
        Dim histID As Integer  = Convert.ToInt32(row.Cells("HistoryID").Value)
        Dim elecTitle As String = row.Cells("Title").Value.ToString()

        Dim confirm As MsgBoxResult = MsgBox(
            "Restore election: '" & elecTitle & "'?" & vbCrLf &
            "It will be added back to the active elections list with 'Pending' status.",
            MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Confirm Restore")

        If confirm = MsgBoxResult.Yes Then
            ' Re-insert into Elections
            Dim restoreQuery As String =
                "INSERT INTO Elections (Title, Description, StartDate, EndDate, Status) " &
                "SELECT Title, Description, StartDate, EndDate, 'Pending' " &
                "FROM ElectionHistory WHERE HistoryID = @hid"
            Dim restoreParams As New Dictionary(Of String, Object) From {{"@hid", histID}}
            Dim rows As Integer = DatabaseModule.ExecuteNonQuery(restoreQuery, restoreParams)

            If rows > 0 Then
                ' Remove from history
                Dim removeQuery As String = "DELETE FROM ElectionHistory WHERE HistoryID = @hid"
                DatabaseModule.ExecuteNonQuery(removeQuery, restoreParams)
                MsgBox("Election '" & elecTitle & "' restored successfully!", MsgBoxStyle.Information, "Restored")
                LoadHistory()
            End If
        End If
    End Sub

    ' ── Permanently delete from history ──
    Private Sub btnDeletePermanent_Click(sender As Object, e As EventArgs) Handles btnDeletePermanent.Click
        If dgvHistory.SelectedRows.Count = 0 Then
            MsgBox("Please select a record to permanently delete.", MsgBoxStyle.Exclamation, "No Selection")
            Return
        End If

        Dim row As DataGridViewRow = dgvHistory.SelectedRows(0)
        Dim histID As Integer  = Convert.ToInt32(row.Cells("HistoryID").Value)
        Dim elecTitle As String = row.Cells("Title").Value.ToString()

        Dim confirm As MsgBoxResult = MsgBox(
            "Permanently delete archived election: '" & elecTitle & "'?" & vbCrLf &
            "This CANNOT be undone.",
            MsgBoxStyle.YesNo Or MsgBoxStyle.Critical, "Permanent Delete")

        If confirm = MsgBoxResult.Yes Then
            Dim query As String = "DELETE FROM ElectionHistory WHERE HistoryID = @hid"
            Dim params As New Dictionary(Of String, Object) From {{"@hid", histID}}
            If DatabaseModule.ExecuteNonQuery(query, params) > 0 Then
                MsgBox("Record permanently deleted.", MsgBoxStyle.Information, "Deleted")
                LoadHistory()
            End If
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

End Class
