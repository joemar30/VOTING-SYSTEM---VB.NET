Imports System.Data.SqlClient

Public Class frmVoterDashboard

    Private flow As FlowLayoutPanel
    Private holdingList As New Dictionary(Of Integer, BallotItem)()
    Private currentElectionID As Integer = 0
    Private partyScrollMap As New Dictionary(Of Integer, Integer)()
    Private votingEndTime As DateTime = DateTime.MaxValue ' Will be set after elections load

    ' ── Responsive Layout Logic (WinForms Grid) ──
    Private Sub frmVoterDashboard_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        If flow IsNot Nothing Then
            flow.SuspendLayout()
            flow.Width = pnlCandidates.ClientSize.Width - 2
            flow.ResumeLayout()
        End If
    End Sub

    ' ─────────────────────────────────────────────
    '  FORM LOAD — check if already voted FIRST
    ' ─────────────────────────────────────────────
    Private Sub frmVoterDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIHelper.StyleForm(Me)
        lblWelcome.Text = "Welcome, " & SessionModule.CurrentFullName & "!"
        pnlCandidates.AutoScroll = True
        pnlHoldingList.AutoScroll = True
        lblHoldingEmpty.Visible = True

        ' ── Already-voted guard ──
        If HasAlreadyVoted() Then
            MsgBox("You have already cast your vote." & vbCrLf &
                   "Voting again is not permitted." & vbCrLf & vbCrLf &
                   "Your receipt will be shown now.",
                   MsgBoxStyle.Information, "Already Voted")
            ' Show the receipt for the election they voted in
            Dim receipt As New frmVoteReceipt()
            receipt.ShowDialog()
            Me.Close()
            Return
        End If

        LoadAllPartiesAndCandidates()
        StartCountdown() ' ✔ Start the countdown after loading
    End Sub

    ' Returns True if the voter has already voted in ANY active election
    Private Function HasAlreadyVoted() As Boolean
        Dim query As String =
            "SELECT TOP 1 1 FROM VoterLog " &
            "WHERE VoterID = @vid AND HasVoted = 1"
        Dim params As New Dictionary(Of String, Object) From {{"@vid", SessionModule.CurrentUserID}}
        Dim result As Object = DatabaseModule.ExecuteScalar(query, params)
        Return (result IsNot Nothing)
    End Function

    ' ─────────────────────────────────────────────
    '  LOAD ALL PARTIES + ALL CANDIDATES AT ONCE
    '  Built ONCE. Never rebuilt after selection.
    ' ─────────────────────────────────────────────
    Private Sub LoadAllPartiesAndCandidates()
        pnlCandidates.SuspendLayout()
        pnlCandidates.Controls.Clear()
        partyScrollMap.Clear()

        Dim electQuery As String =
            "SELECT ElectionID, Title FROM Elections WHERE Status='Active' ORDER BY Title"
        Dim dtElections As DataTable = DatabaseModule.ExecuteQuery(electQuery)

        If dtElections Is Nothing OrElse dtElections.Rows.Count = 0 Then
            Dim lbl As New Label()
            lbl.Text = "No active elections found."
            lbl.Font = New Font("Segoe UI", 11.0!, FontStyle.Italic)
            lbl.ForeColor = Color.Gray
            lbl.AutoSize = True
            lbl.Location = New Point(10, 10)
            pnlCandidates.Controls.Add(lbl)
            pnlCandidates.ResumeLayout()
            Return
        End If

        ' Store first election as default for Submit
        If dtElections.Rows.Count > 0 Then
            currentElectionID = Convert.ToInt32(dtElections.Rows(0)("ElectionID"))
        End If

        ' Single FlowLayoutPanel — all content, one scroll
        Dim flow As New FlowLayoutPanel()
        flow.FlowDirection = FlowDirection.TopDown
        flow.WrapContents = False
        flow.AutoSize = True
        flow.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flow.Width = pnlCandidates.Width - 25 ' Leave room for scrollbar
        flow.Padding = New Padding(5, 5, 5, 20)
        flow.Location = New Point(0, 0)

        For Each elecRow As DataRow In dtElections.Rows
            Dim elecID As Integer = Convert.ToInt32(elecRow("ElectionID"))
            Dim elecTitle As String = elecRow("Title").ToString()

            ' ── Party List Header ──
            Dim lblPartyHeader As New Label()
            lblPartyHeader.Text = "  " & elecTitle.ToUpper()
            lblPartyHeader.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
            lblPartyHeader.Size = New Size(flow.Width - 20, 34)
            lblPartyHeader.TextAlign = ContentAlignment.MiddleLeft
            lblPartyHeader.BackColor = Color.FromArgb(240, 240, 240)
            lblPartyHeader.BorderStyle = BorderStyle.FixedSingle
            lblPartyHeader.Margin = New Padding(0, 10, 0, 5)
            flow.Controls.Add(lblPartyHeader)

            ' Map this party's position for side-nav scrolling
            partyScrollMap(elecID) = lblPartyHeader.Top ' Will be corrected after adding to panel

            ' ── Load candidates for this party ──
            Dim candQuery As String =
                "SELECT p.PositionID, p.PositionName, c.CandidateID, c.FullName, c.Grade, c.Section, c.Platform, c.PhotoPath " &
                "FROM Positions p " &
                "LEFT JOIN Candidates c ON c.PositionID = p.PositionID " &
                "WHERE p.ElectionID = @eid ORDER BY p.PositionID ASC, c.FullName ASC"
            Dim candParams As New Dictionary(Of String, Object) From {{"@eid", elecID}}
            Dim dtCandidates As DataTable = DatabaseModule.ExecuteQuery(candQuery, candParams)

            If dtCandidates Is Nothing OrElse dtCandidates.Rows.Count = 0 Then
                Dim lblNone As New Label()
                lblNone.Text = "    No candidates registered for this party."
                lblNone.Font = New Font("Segoe UI", 9.0!, FontStyle.Italic)
                lblNone.ForeColor = Color.Gray
                lblNone.Size = New Size(flow.Width - 20, 24)
                flow.Controls.Add(lblNone)
            Else
                Dim lastPosID As Integer = -1
                For Each row As DataRow In dtCandidates.Rows
                    Dim posID As Integer = Convert.ToInt32(row("PositionID"))
                    Dim posName As String = row("PositionName").ToString()
                    Dim candID As Integer = If(IsDBNull(row("CandidateID")), 0, Convert.ToInt32(row("CandidateID")))
                    Dim candName As String = If(IsDBNull(row("FullName")), "(No candidate)", row("FullName").ToString())
                    Dim grade As String = If(IsDBNull(row("Grade")), "", row("Grade").ToString())
                    Dim section As String = If(IsDBNull(row("Section")), "", row("Section").ToString())

                    ' Position sub-header (once per position group)
                    If posID <> lastPosID Then
                        Dim lblPos As New Label()
                        lblPos.Text = "    " & posName.ToUpper()
                        lblPos.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold)
                        lblPos.ForeColor = Color.SteelBlue
                        lblPos.Size = New Size(flow.Width - 20, 22)
                        lblPos.Margin = New Padding(0, 8, 0, 2)
                        flow.Controls.Add(lblPos)
                        lastPosID = posID
                    End If

                    ' ── Participant card ──
                    Dim card As New Panel()
                    card.Size = New Size(flow.Width - 25, 85) ' Increased height for photo/platform
                    card.BorderStyle = BorderStyle.FixedSingle
                    card.BackColor = Color.White
                    card.Margin = New Padding(15, 4, 0, 4)

                    ' Participant Photo
                    Dim pic As New PictureBox()
                    pic.Size = New Size(65, 65)
                    pic.Location = New Point(10, 10)
                    pic.SizeMode = PictureBoxSizeMode.StretchImage
                    pic.BorderStyle = BorderStyle.FixedSingle
                    pic.BackColor = Color.FromArgb(245, 245, 245) ' Default placeholder color

                    Try
                        If Not IsDBNull(row("PhotoPath")) AndAlso Not String.IsNullOrEmpty(row("PhotoPath").ToString()) Then
                            Dim path = row("PhotoPath").ToString()
                            If System.IO.File.Exists(path) Then
                                pic.Image = Image.FromFile(path)
                            End If
                        End If
                    Catch
                        ' Silently fail and keep placeholder
                    End Try
                    card.Controls.Add(pic)

                    ' Participant name label
                    Dim lblName As New Label()
                    lblName.Text = candName
                    lblName.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
                    lblName.Location = New Point(85, 10)
                    lblName.Size = New Size(card.Width - 210, 20)
                    card.Controls.Add(lblName)

                    ' Grade/Section label
                    Dim lblInfo As New Label()
                    lblInfo.Text = If(candID > 0, "Grade " & grade & " - " & section, "")
                    lblInfo.Font = New Font("Segoe UI", 8.0!)
                    lblInfo.ForeColor = Color.DimGray
                    lblInfo.Location = New Point(85, 30)
                    lblInfo.Size = New Size(card.Width - 210, 18)
                    card.Controls.Add(lblInfo)

                    ' Platform / Slogan label
                    Dim lblPlatform As New Label()
                    lblPlatform.Text = If(candID > 0, If(IsDBNull(row("Platform")), "", row("Platform").ToString()), "")
                    lblPlatform.Font = New Font("Segoe UI", 8.0!, FontStyle.Italic)
                    lblPlatform.ForeColor = Color.Gray
                    lblPlatform.Location = New Point(85, 48)
                    lblPlatform.Size = New Size(card.Width - 210, 30)
                    lblPlatform.AutoEllipsis = True
                    card.Controls.Add(lblPlatform)

                    ' "+ Select" button
                    If candID > 0 Then
                        Dim btnSelect As New Button()
                        btnSelect.Text = "+ Select"
                        btnSelect.Size = New Size(110, 34)
                        btnSelect.Location = New Point(card.Width - 125, 25)
                        btnSelect.Cursor = Cursors.Hand
                        ' Tag: posID|candID|posName|candName|partyName
                        btnSelect.Tag = posID & "|" & candID & "|" & posName & "|" & candName & "|" & elecTitle
                        AddHandler btnSelect.Click, AddressOf BtnSelect_Click
                        card.Controls.Add(btnSelect)
                    End If

                    flow.Controls.Add(card)
                Next
            End If
        Next

        pnlCandidates.Controls.Add(flow)

        ' Final pass to set accurate scroll positions after layout is calculated
        pnlCandidates.ResumeLayout()
        Application.DoEvents() ' Force layout to calculate tops

        ' Re-map scroll points using actual Control.Top values
        For Each elecRow As DataRow In dtElections.Rows
            Dim eid As Integer = Convert.ToInt32(elecRow("ElectionID"))
            Dim title = elecRow("Title").ToString().ToUpper()
            For Each ctrl As Control In flow.Controls
                If TypeOf ctrl Is Label AndAlso ctrl.Text.Trim() = title Then
                    partyScrollMap(eid) = ctrl.Top
                    Exit For
                End If
            Next
        Next

        ' Populate left nav grid
        pnlCandidates.ResumeLayout()

        ' Populate left nav grid
        Dim navQuery As String =
            "SELECT ElectionID, Title AS [Party List], " &
            "CONVERT(VARCHAR,StartDate,107) AS [Start], " &
            "CONVERT(VARCHAR,EndDate,107) AS [End] " &
            "FROM Elections WHERE Status='Active' ORDER BY Title"
        Dim dtNav As DataTable = DatabaseModule.ExecuteQuery(navQuery)
        If dtNav IsNot Nothing AndAlso dtNav.Rows.Count > 0 Then
            dgvElections.DataSource = dtNav
            If dgvElections.Columns.Contains("ElectionID") Then
                dgvElections.Columns("ElectionID").Visible = False
            End If
        End If

        lblCandidatesTitle.Text = "All Candidates — Scroll to Browse"
    End Sub

    ' ─────────────────────────────────────────────
    '  Left grid click → scroll to that party section
    ' ─────────────────────────────────────────────
    Private Sub dgvElections_SelectionChanged(sender As Object, e As EventArgs) Handles dgvElections.SelectionChanged
        If dgvElections.SelectedRows.Count > 0 Then
            Try
                Dim elecID As Integer = Convert.ToInt32(dgvElections.SelectedRows(0).Cells("ElectionID").Value)
                currentElectionID = elecID
                If partyScrollMap.ContainsKey(elecID) Then
                    ' Smoothly scroll to the party section
                    pnlCandidates.AutoScrollPosition = New Point(0, partyScrollMap(elecID))
                End If
            Catch
            End Try
        End If
    End Sub

    ' ─────────────────────────────────────────────
    '  SELECT clicked — update button in-place only
    ' ─────────────────────────────────────────────
    Private Sub BtnSelect_Click(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim parts() As String = btn.Tag.ToString().Split("|"c)
        If parts.Length < 5 Then Return

        Dim posID As Integer = Convert.ToInt32(parts(0))
        Dim candID As Integer = Convert.ToInt32(parts(1))
        Dim posName As String = parts(2)
        Dim candName As String = parts(3)
        Dim partyName As String = parts(4)

        ' If position already taken by a different candidate, ask to replace
        If holdingList.ContainsKey(posID) Then
            Dim existing As BallotItem = holdingList(posID)
            If existing.CandidateID = candID Then Return ' Same candidate — do nothing

            Dim ans As MsgBoxResult = MsgBox(
                "You already selected """ & existing.CandidateName & """ for " & posName & "." & vbCrLf &
                "Replace with """ & candName & """?",
                MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Replace Selection?")

            If ans = MsgBoxResult.No Then Return
            ' Reset the OLD button back to "+ Select"
            ResetSelectButton(posID, existing.CandidateID)
        End If

        ' Save to holding list
        Dim newItem As New BallotItem()
        newItem.PositionID = posID
        newItem.CandidateID = candID
        newItem.PositionName = posName
        newItem.CandidateName = candName
        newItem.PartyName = partyName
        holdingList(posID) = newItem

        ' Update THIS button only — visual feedback
        btn.Text = "Selected"
        btn.BackColor = Color.LightGreen

        RefreshHoldingList()
    End Sub

    ' ─────────────────────────────────────────────
    '  RIGHT PANEL — Holding list
    ' ─────────────────────────────────────────────
    Private Sub RefreshHoldingList()
        pnlHoldingList.SuspendLayout()
        pnlHoldingList.Controls.Clear()
        lblHoldingEmpty.Visible = (holdingList.Count = 0)
        lblProgress.Text = holdingList.Count & " candidates selected"

        Dim y As Integer = 5
        For Each kvp As KeyValuePair(Of Integer, BallotItem) In holdingList
            Dim item As BallotItem = kvp.Value
            Dim cW As Integer = pnlHoldingList.Width - 18

            Dim card As New Panel()
            card.Size = New Size(cW, 72)
            card.Location = New Point(4, y)
            card.BorderStyle = BorderStyle.FixedSingle
            card.BackColor = Color.White

            Dim lblPos As New Label()
            lblPos.Text = item.PositionName.ToUpper()
            lblPos.Font = New Font("Segoe UI", 7.5!, FontStyle.Bold)
            lblPos.ForeColor = Color.DimGray
            lblPos.Location = New Point(6, 5)
            lblPos.Size = New Size(cW - 36, 16)
            card.Controls.Add(lblPos)

            Dim lblCand As New Label()
            lblCand.Text = item.CandidateName
            lblCand.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            lblCand.Location = New Point(6, 23)
            lblCand.Size = New Size(cW - 36, 18)
            lblCand.AutoEllipsis = True
            card.Controls.Add(lblCand)

            Dim lblParty As New Label()
            lblParty.Text = item.PartyName
            lblParty.Font = New Font("Segoe UI", 7.5!, FontStyle.Italic)
            lblParty.ForeColor = Color.Gray
            lblParty.Location = New Point(6, 45)
            lblParty.Size = New Size(cW - 36, 16)
            card.Controls.Add(lblParty)

            Dim btnX As New Button()
            btnX.Text = "X"
            btnX.Size = New Size(26, 26)
            btnX.Location = New Point(cW - 30, 5)
            btnX.UseVisualStyleBackColor = True
            btnX.Tag = item.PositionID & "|" & item.CandidateID
            AddHandler btnX.Click, Sub(s, ev)
                                       Dim tag As String = CType(s, Button).Tag.ToString()
                                       Dim t() As String = tag.Split("|"c)
                                       Dim pid As Integer = Convert.ToInt32(t(0))
                                       Dim cid As Integer = Convert.ToInt32(t(1))
                                       holdingList.Remove(pid)
                                       ResetSelectButton(pid, cid)
                                       RefreshHoldingList()
                                   End Sub
            card.Controls.Add(btnX)

            pnlHoldingList.Controls.Add(card)
            y += 77
        Next

        pnlHoldingList.ResumeLayout()
    End Sub

    ' ─────────────────────────────────────────────
    '  Reset a specific candidate's button text
    ' ─────────────────────────────────────────────
    Private Sub ResetSelectButton(posID As Integer, candID As Integer)
        Dim tagPrefix As String = posID.ToString() & "|" & candID.ToString() & "|"
        For Each ctrl As Control In pnlCandidates.Controls
            If TypeOf ctrl Is FlowLayoutPanel Then
                For Each child As Control In CType(ctrl, FlowLayoutPanel).Controls
                    If TypeOf child Is Panel Then
                        For Each inner As Control In child.Controls
                            If TypeOf inner Is Button Then
                                Dim btn As Button = CType(inner, Button)
                                If btn.Tag IsNot Nothing AndAlso btn.Tag.ToString().StartsWith(tagPrefix) Then
                                    btn.Text = "+ Select"
                                    For Each lbl As Control In child.Controls
                                        If TypeOf lbl Is Label Then
                                            CType(lbl, Label).Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
                                        End If
                                    Next
                                End If
                            End If
                        Next
                    End If
                Next
            End If
        Next
    End Sub

    ' ─────────────────────────────────────────────
    '  SUBMIT VOTE button
    ' ─────────────────────────────────────────────
    Private Sub btnSubmitVote_Click(sender As Object, e As EventArgs) Handles btnSubmitVote.Click
        If holdingList.Count = 0 Then
            MsgBox("Please select at least one candidate before submitting.",
                   MsgBoxStyle.Exclamation, "No Selections")
            Return
        End If

        Dim reviewData As New List(Of BallotItem)()
        For Each kvp As KeyValuePair(Of Integer, BallotItem) In holdingList
            reviewData.Add(kvp.Value)
        Next

        Dim reviewForm As New frmReviewBallot()
        reviewForm.VotedItems = reviewData
        reviewForm.ElectionID = currentElectionID
        reviewForm.ShowDialog()
    End Sub

    ' ─────────────────────────────────────────────
    '  LOGOUT
    ' ─────────────────────────────────────────────
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        SessionModule.ClearSession()
        frmLogin.Show()
        Me.Close()
    End Sub

    ' ─────────────────────────────────────────────
    '  COUNTDOWN TIMER
    ' ─────────────────────────────────────────────
    Private Sub StartCountdown()
        ' Fetch the soonest EndDate from all active elections
        Dim query As String =
            "SELECT TOP 1 EndDate FROM Elections WHERE Status='Active' ORDER BY EndDate ASC"
        Dim result As Object = DatabaseModule.ExecuteScalar(query)

        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
            votingEndTime = Convert.ToDateTime(result)
            tmrCountdown.Start()
        Else
            lblCountdown.Text = "⚠️ No active election"
            lblCountdown.ForeColor = Color.DarkGoldenrod
            tmrCountdown.Stop()
        End If
    End Sub

    Private Sub tmrCountdown_Tick(sender As Object, e As EventArgs) Handles tmrCountdown.Tick
        Dim remaining As TimeSpan = votingEndTime - DateTime.Now

        If remaining.TotalSeconds <= 0 Then
            tmrCountdown.Stop()
            lblCountdown.Text = "🔴 VOTING CLOSED!"
            lblCountdown.ForeColor = Color.DarkRed

            ' Disable the Submit Vote button
            btnSubmitVote.Enabled = False
            btnSubmitVote.Text = "Voting Closed"

            ' Disable all Select buttons inside candidate cards
            DisableAllSelectButtons()

            MsgBox("The voting period has ended. Your ballot has been locked.",
                   MsgBoxStyle.Exclamation, "Voting Closed")
        Else
            ' Update color based on urgency
            If remaining.TotalMinutes < 5 Then
                lblCountdown.ForeColor = Color.Red
            ElseIf remaining.TotalMinutes < 15 Then
                lblCountdown.ForeColor = Color.OrangeRed
            Else
                lblCountdown.ForeColor = Color.FromArgb(200, 50, 50)
            End If

            lblCountdown.Text = String.Format("⏱ Voting ends in: {0}h {1}m {2}s",
                Math.Floor(remaining.TotalHours),
                remaining.Minutes,
                remaining.Seconds)
        End If
    End Sub

    ''' <summary>Disables all candidate select buttons when voting closes.</summary>
    Private Sub DisableAllSelectButtons()
        For Each ctrl As Control In pnlCandidates.Controls
            If TypeOf ctrl Is FlowLayoutPanel Then
                For Each child As Control In CType(ctrl, FlowLayoutPanel).Controls
                    If TypeOf child Is Panel Then
                        For Each inner As Control In child.Controls
                            If TypeOf inner Is Button Then
                                CType(inner, Button).Enabled = False
                            End If
                        Next
                    End If
                Next
            End If
        Next
    End Sub
End Class
