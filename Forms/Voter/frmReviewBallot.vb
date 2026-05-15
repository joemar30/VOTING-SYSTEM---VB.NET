Imports System.Data.SqlClient

Public Class frmReviewBallot
    Public Property VotedItems As List(Of BallotItem)
    Public Property ElectionID As Integer

    Private Sub frmReviewBallot_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If VotedItems Is Nothing OrElse VotedItems.Count = 0 Then
            MsgBox("No selections to review.", MsgBoxStyle.Information)
            Me.Close()
            Return
        End If

        LoadData()
    End Sub

    Private Sub LoadData()
        Dim dt As New DataTable()
        dt.Columns.Add("Party List")
        dt.Columns.Add("Position")
        dt.Columns.Add("Candidate")

        For Each item As BallotItem In VotedItems
            dt.Rows.Add(item.PartyName, item.PositionName, item.CandidateName)
        Next

        dgvReview.DataSource = dt
        dgvReview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvReview.RowHeadersVisible = False
        dgvReview.AllowUserToAddRows = False
        dgvReview.ReadOnly = True
        dgvReview.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

    Private Sub btnFinalSubmit_Click(sender As Object, e As EventArgs) Handles btnFinalSubmit.Click
        ' ── Double-check: already voted? ──
        Dim checkQuery As String =
            "SELECT TOP 1 1 FROM VoterLog WHERE VoterID = @vid AND HasVoted = 1"
        Dim checkParams As New Dictionary(Of String, Object) From {{"@vid", SessionModule.CurrentUserID}}
        If DatabaseModule.ExecuteScalar(checkQuery, checkParams) IsNot Nothing Then
            MsgBox("Your vote has already been recorded." & vbCrLf &
                   "Duplicate voting is strictly not allowed.",
                   MsgBoxStyle.Critical, "Already Voted")
            Me.Close()
            Return
        End If

        ' ── Confirm before final submit ──
        If MsgBox("Submit your final vote?" & vbCrLf &
                  "This action cannot be undone.",
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Question,
                  "Confirm Submission") = MsgBoxResult.No Then Return

        Using conn As SqlConnection = DatabaseModule.GetConnection()
            conn.Open()
            Dim trans As SqlTransaction = conn.BeginTransaction()
            Try
                For Each item As BallotItem In VotedItems
                    ' Store vote — includes CandidateID (name stored in Candidates table)
                    Dim voteQuery As String =
                        "INSERT INTO Votes (ElectionID, VoterID, CandidateID, PositionID) " &
                        "VALUES (@eid, @vid, @cid, @pid)"
                    Using cmd As New SqlCommand(voteQuery, conn, trans)
                        cmd.Parameters.AddWithValue("@eid", ElectionID)
                        cmd.Parameters.AddWithValue("@vid", SessionModule.CurrentUserID)
                        cmd.Parameters.AddWithValue("@cid", item.CandidateID)
                        cmd.Parameters.AddWithValue("@pid", item.PositionID)
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                ' ── Mark this voter as voted (prevents re-voting) ──
                Dim logQuery As String =
                    "IF EXISTS(SELECT 1 FROM VoterLog WHERE ElectionID=@eid AND VoterID=@vid) " &
                    "    UPDATE VoterLog SET HasVoted=1, VotedAt=GETDATE() " &
                    "    WHERE ElectionID=@eid AND VoterID=@vid " &
                    "ELSE " &
                    "    INSERT INTO VoterLog (ElectionID, VoterID, HasVoted, VotedAt) " &
                    "    VALUES (@eid, @vid, 1, GETDATE())"
                Using cmdLog As New SqlCommand(logQuery, conn, trans)
                    cmdLog.Parameters.AddWithValue("@eid", ElectionID)
                    cmdLog.Parameters.AddWithValue("@vid", SessionModule.CurrentUserID)
                    cmdLog.ExecuteNonQuery()
                End Using

                trans.Commit()

                MsgBox("Your vote has been submitted successfully!",
                       MsgBoxStyle.Information, "Vote Submitted")

                ' Show receipt
                SessionModule.CurrentElectionID = ElectionID
                Dim receipt As New frmVoteReceipt()
                receipt.ShowDialog()

                ' Close review + close dashboard (voter is done)
                Me.Close()
                frmVoterDashboard.Close()

            Catch ex As Exception
                trans.Rollback()
                MsgBox("Submission Error: " & ex.Message, MsgBoxStyle.Critical)
            End Try
        End Using
    End Sub
End Class
