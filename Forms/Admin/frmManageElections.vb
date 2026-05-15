Public Class frmManageElections
    Private Sub frmManageElections_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.StyleForm(Me)
        LoadElections()
    End Sub

    Private Sub LoadElections()
        dgvElections.DataSource = DatabaseModule.ExecuteQuery("SELECT ElectionID, Title, Description, StartDate, EndDate, Status FROM Elections ORDER BY StartDate DESC")
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim title = txtTitle.Text.Trim()
        Dim desc = txtDescription.Text.Trim()
        Dim startDate = dtpStart.Value
        Dim endDate = dtpEnd.Value

        If String.IsNullOrEmpty(title) Then
            MsgBox("Title is required.")
            Return
        End If

        Dim query = "INSERT INTO Elections (Title, Description, StartDate, EndDate, Status) VALUES (@title, @desc, @start, @end, 'Pending')"
        Dim params As New Dictionary(Of String, Object) From {
            {"@title", title},
            {"@desc", desc},
            {"@start", startDate},
            {"@end", endDate}
        }

        If DatabaseModule.ExecuteNonQuery(query, params) > 0 Then
            DatabaseModule.LogAudit("Create Election", "Created new election: " & title)
            MsgBox("Election created.")
            LoadElections()
        End If
    End Sub

    Private Sub btnClone_Click(sender As Object, e As EventArgs) Handles btnClone.Click
        If dgvElections.SelectedRows.Count = 0 Then
            MsgBox("Please select an election to clone.")
            Return
        End If

        Dim row As DataGridViewRow = dgvElections.SelectedRows(0)
        Dim oldID As Integer = Convert.ToInt32(row.Cells("ElectionID").Value)
        Dim oldTitle As String = row.Cells("Title").Value.ToString()

        Dim newTitle As String = InputBox("Enter title for the cloned election:", "Clone Election", oldTitle & " (Clone)")
        If String.IsNullOrEmpty(newTitle) Then Return

        Try
            ' 1. Create New Election Record
            Dim cloneElecQuery = "INSERT INTO Elections (Title, Description, StartDate, EndDate, Status) " &
                                "OUTPUT INSERTED.ElectionID " &
                                "SELECT @title, Description, StartDate, EndDate, 'Pending' " &
                                "FROM Elections WHERE ElectionID = @oldID"
            Dim newID = DatabaseModule.ExecuteScalar(cloneElecQuery, New Dictionary(Of String, Object) From {{"@title", newTitle}, {"@oldID", oldID}})

            If newID IsNot Nothing Then
                ' 2. Clone Positions
                Dim clonePosQuery = "INSERT INTO Positions (ElectionID, PositionName, MaxVotes) " &
                                   "SELECT @newID, PositionName, MaxVotes " &
                                   "FROM Positions WHERE ElectionID = @oldID"
                DatabaseModule.ExecuteNonQuery(clonePosQuery, New Dictionary(Of String, Object) From {{"@newID", newID}, {"@oldID", oldID}})
                
                DatabaseModule.LogAudit("Clone Election", $"Cloned election ID {oldID} to new ID {newID}")
                MsgBox("Election and positions cloned successfully!")
                LoadElections()
            End If
        Catch ex As Exception
            MsgBox("Cloning Error: " & ex.Message)
        End Try
    End Sub

    ' ── Archive (Delete) selected election to ElectionHistory ──
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvElections.SelectedRows.Count = 0 Then
            MsgBox("Please select an election row to archive.", MsgBoxStyle.Exclamation, "No Selection")
            Return
        End If

        Dim row As DataGridViewRow = dgvElections.SelectedRows(0)
        Dim elecID As Integer = Convert.ToInt32(row.Cells("ElectionID").Value)
        Dim elecTitle As String = row.Cells("Title").Value.ToString()

        Dim confirm As MsgBoxResult = MsgBox(
            "Archive election: '" & elecTitle & "'?" & vbCrLf &
            "It will be moved to Election History and removed from the active list." & vbCrLf &
            "(Warning: All associated candidates, positions, and votes will be permanently deleted from the active tables.)",
            MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Confirm Archive")

        If confirm = MsgBoxResult.Yes Then
            Try
                ' 1. Copy to ElectionHistory
                Dim archiveQuery As String =
                    "INSERT INTO ElectionHistory (ElectionID, Title, Description, StartDate, EndDate, Status, DeletedAt, DeletedBy) " &
                    "SELECT ElectionID, Title, Description, StartDate, EndDate, Status, GETDATE(), @who " &
                    "FROM Elections WHERE ElectionID = @eid"
                Dim archiveParams As New Dictionary(Of String, Object) From {
                    {"@eid", elecID},
                    {"@who", SessionModule.CurrentUsername}
                }
                DatabaseModule.ExecuteNonQuery(archiveQuery, archiveParams)

                ' 2. Delete related data in order to satisfy FK constraints
                Dim params As New Dictionary(Of String, Object) From {{"@eid", elecID}}

                ' Delete Voter Logs
                DatabaseModule.ExecuteNonQuery("DELETE FROM VoterLog WHERE ElectionID = @eid", params)
                ' Delete Votes
                DatabaseModule.ExecuteNonQuery("DELETE FROM Votes WHERE ElectionID = @eid", params)
                ' Delete Candidates (linked through Positions)
                DatabaseModule.ExecuteNonQuery("DELETE FROM Candidates WHERE PositionID IN (SELECT PositionID FROM Positions WHERE ElectionID = @eid)", params)
                ' Delete Positions
                DatabaseModule.ExecuteNonQuery("DELETE FROM Positions WHERE ElectionID = @eid", params)

                ' 3. Finally, delete from Elections
                Dim deleteQuery As String = "DELETE FROM Elections WHERE ElectionID = @eid"
                If DatabaseModule.ExecuteNonQuery(deleteQuery, params) > 0 Then
                    DatabaseModule.LogAudit("Archive Election", "Archived election: " & elecTitle)
                    MsgBox("Election '" & elecTitle & "' archived successfully.", MsgBoxStyle.Information, "Archived")
                    LoadElections()
                End If
            Catch ex As Exception
                MsgBox("Error archiving election: " & ex.Message, MsgBoxStyle.Critical, "Database Error")
            End Try
        End If
    End Sub

    ' ── Open Election History form ──
    Private Sub btnViewHistory_Click(sender As Object, e As EventArgs) Handles btnViewHistory.Click
        Dim histForm As New frmElectionHistory()
        histForm.ShowDialog()
        LoadElections() ' Refresh in case something was restored
    End Sub

    ' ── Back to Admin Dashboard ──
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

    Private Sub tmrElectionCheck_Tick(sender As Object, e As EventArgs) Handles tmrElectionCheck.Tick
        Dim now = DateTime.Now
        ' Activate pending elections that should start
        DatabaseModule.ExecuteNonQuery("UPDATE Elections SET Status='Active' WHERE StartDate <= @now AND Status='Pending'", New Dictionary(Of String, Object) From {{"@now", now}})
        ' Close active elections that should end
        DatabaseModule.ExecuteNonQuery("UPDATE Elections SET Status='Closed' WHERE EndDate <= @now AND Status='Active'", New Dictionary(Of String, Object) From {{"@now", now}})
    End Sub
End Class
