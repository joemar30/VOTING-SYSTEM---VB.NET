Public Class frmVoteReceipt

    Private Sub frmVoteReceipt_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadReceipt()
    End Sub

    Private Sub LoadReceipt()
        ' ── Voter info ──
        lblVoterName.Text = "Voter:      " & SessionModule.CurrentFullName
        lblTimestamp.Text = "Date & Time: " & DateTime.Now.ToString("MMMM dd, yyyy  hh:mm tt")

        ' ── Election label: show all active elections they voted in ──
        Dim elecQuery As String =
            "SELECT DISTINCT e.Title " &
            "FROM Votes v " &
            "INNER JOIN Elections e ON v.ElectionID = e.ElectionID " &
            "WHERE v.VoterID = @vid"
        Dim elecParams As New Dictionary(Of String, Object) From {{"@vid", SessionModule.CurrentUserID}}
        Dim dtElec As DataTable = DatabaseModule.ExecuteQuery(elecQuery, elecParams)

        If dtElec IsNot Nothing AndAlso dtElec.Rows.Count > 0 Then
            Dim titles As New List(Of String)
            For Each r As DataRow In dtElec.Rows
                titles.Add(r(0).ToString())
            Next
            lblElectionName.Text = "Election:   " & String.Join(", ", titles)
        Else
            lblElectionName.Text = "Election:   (All active elections)"
        End If

        ' ── Load ALL votes for this voter across ALL elections ──
        Dim query As String =
            "SELECT " &
            "    e.Title         AS [Party List], " &
            "    p.PositionName  AS [Position], " &
            "    c.FullName      AS [Candidate Voted], " &
            "    c.Grade         AS [Grade], " &
            "    c.Section       AS [Section] " &
            "FROM Votes v " &
            "INNER JOIN Candidates c  ON v.CandidateID  = c.CandidateID " &
            "INNER JOIN Positions  p  ON v.PositionID   = p.PositionID " &
            "INNER JOIN Elections  e  ON v.ElectionID   = e.ElectionID " &
            "WHERE v.VoterID = @vid " &
            "ORDER BY e.Title, p.PositionID"

        Dim params As New Dictionary(Of String, Object) From {{"@vid", SessionModule.CurrentUserID}}
        Dim dt As DataTable = DatabaseModule.ExecuteQuery(query, params)

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            dgvReceipt.DataSource = dt
        Else
            ' Fallback: show a message row
            Dim empty As New DataTable()
            empty.Columns.Add("Info")
            empty.Rows.Add("No vote records found for this voter.")
            dgvReceipt.DataSource = empty
        End If

        dgvReceipt.AllowUserToAddRows = False
        dgvReceipt.ReadOnly = True
        dgvReceipt.RowHeadersVisible = False
        dgvReceipt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvReceipt.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
        frmLogin.Show()
    End Sub
End Class
