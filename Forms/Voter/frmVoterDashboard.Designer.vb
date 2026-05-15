<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmVoterDashboard
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.lblElectionLabel = New System.Windows.Forms.Label()
        Me.splitOuter = New System.Windows.Forms.SplitContainer()
        Me.lblPartyTitle = New System.Windows.Forms.Label()
        Me.dgvElections = New System.Windows.Forms.DataGridView()
        Me.lblNoElections = New System.Windows.Forms.Label()
        Me.splitInner = New System.Windows.Forms.SplitContainer()
        Me.lblCandidatesTitle = New System.Windows.Forms.Label()
        Me.pnlCandidates = New System.Windows.Forms.Panel()
        Me.lblPickHint = New System.Windows.Forms.Label()
        Me.lblHoldingTitle = New System.Windows.Forms.Label()
        Me.pnlHoldingList = New System.Windows.Forms.Panel()
        Me.lblHoldingEmpty = New System.Windows.Forms.Label()
        Me.pnlBottom = New System.Windows.Forms.Panel()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.btnSubmitVote = New System.Windows.Forms.Button()
        Me.lblCountdown = New System.Windows.Forms.Label()
        Me.lblProgress = New System.Windows.Forms.Label()
        Me.tmrCountdown = New System.Windows.Forms.Timer(Me.components)
        Me.pnlHeader.SuspendLayout()
        CType(Me.splitOuter, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitOuter.Panel1.SuspendLayout()
        Me.splitOuter.Panel2.SuspendLayout()
        Me.splitOuter.SuspendLayout()
        CType(Me.dgvElections, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.splitInner, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitInner.Panel1.SuspendLayout()
        Me.splitInner.Panel2.SuspendLayout()
        Me.splitInner.SuspendLayout()
        Me.pnlBottom.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblWelcome)
        Me.pnlHeader.Controls.Add(Me.lblElectionLabel)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(984, 80)
        Me.pnlHeader.TabIndex = 4
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblWelcome.ForeColor = System.Drawing.Color.White
        Me.lblWelcome.Location = New System.Drawing.Point(20, 15)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(177, 30)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Welcome, Voter!"
        '
        'lblElectionLabel
        '
        Me.lblElectionLabel.AutoSize = True
        Me.lblElectionLabel.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.lblElectionLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(189, Byte), Integer), CType(CType(195, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.lblElectionLabel.Location = New System.Drawing.Point(22, 50)
        Me.lblElectionLabel.Name = "lblElectionLabel"
        Me.lblElectionLabel.Size = New System.Drawing.Size(465, 17)
        Me.lblElectionLabel.TabIndex = 1
        Me.lblElectionLabel.Text = "Select a party list to view its candidates. Click a candidate to add to your ballot."
        '
        'splitOuter
        '
        Me.splitOuter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.splitOuter.Location = New System.Drawing.Point(0, 80)
        Me.splitOuter.Name = "splitOuter"
        '
        'splitOuter.Panel1
        '
        Me.splitOuter.Panel1.Controls.Add(Me.lblNoElections)
        Me.splitOuter.Panel1.Controls.Add(Me.dgvElections)
        Me.splitOuter.Panel1.Controls.Add(Me.lblPartyTitle)
        Me.splitOuter.Panel1.Padding = New System.Windows.Forms.Padding(10)
        '
        'splitOuter.Panel2
        '
        Me.splitOuter.Panel2.Controls.Add(Me.splitInner)
        Me.splitOuter.Size = New System.Drawing.Size(984, 501)
        Me.splitOuter.SplitterDistance = 250
        Me.splitOuter.TabIndex = 2
        '
        'lblPartyTitle
        '
        Me.lblPartyTitle.AutoSize = True
        Me.lblPartyTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblPartyTitle.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold)
        Me.lblPartyTitle.Location = New System.Drawing.Point(10, 10)
        Me.lblPartyTitle.Name = "lblPartyTitle"
        Me.lblPartyTitle.Size = New System.Drawing.Size(83, 20)
        Me.lblPartyTitle.TabIndex = 0
        Me.lblPartyTitle.Text = "Party Lists"
        '
        'dgvElections
        '
        Me.dgvElections.AllowUserToAddRows = False
        Me.dgvElections.AllowUserToDeleteRows = False
        Me.dgvElections.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvElections.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvElections.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvElections.Location = New System.Drawing.Point(10, 30)
        Me.dgvElections.MultiSelect = False
        Me.dgvElections.Name = "dgvElections"
        Me.dgvElections.ReadOnly = True
        Me.dgvElections.RowHeadersVisible = False
        Me.dgvElections.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvElections.Size = New System.Drawing.Size(230, 461)
        Me.dgvElections.TabIndex = 1
        '
        'lblNoElections
        '
        Me.lblNoElections.BackColor = System.Drawing.Color.White
        Me.lblNoElections.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNoElections.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.lblNoElections.ForeColor = System.Drawing.Color.Gray
        Me.lblNoElections.Location = New System.Drawing.Point(10, 30)
        Me.lblNoElections.Name = "lblNoElections"
        Me.lblNoElections.Size = New System.Drawing.Size(230, 461)
        Me.lblNoElections.TabIndex = 2
        Me.lblNoElections.Text = "No active elections found."
        Me.lblNoElections.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblNoElections.Visible = False
        '
        'splitInner
        '
        Me.splitInner.Dock = System.Windows.Forms.DockStyle.Fill
        Me.splitInner.Location = New System.Drawing.Point(0, 0)
        Me.splitInner.Name = "splitInner"
        '
        'splitInner.Panel1
        '
        Me.splitInner.Panel1.Controls.Add(Me.pnlCandidates)
        Me.splitInner.Panel1.Controls.Add(Me.lblPickHint)
        Me.splitInner.Panel1.Controls.Add(Me.lblCandidatesTitle)
        Me.splitInner.Panel1.Padding = New System.Windows.Forms.Padding(10)
        '
        'splitInner.Panel2
        '
        Me.splitInner.Panel2.Controls.Add(Me.pnlHoldingList)
        Me.splitInner.Panel2.Controls.Add(Me.lblHoldingEmpty)
        Me.splitInner.Panel2.Controls.Add(Me.lblHoldingTitle)
        Me.splitInner.Panel2.Padding = New System.Windows.Forms.Padding(10)
        Me.splitInner.Panel2Collapsed = True
        Me.splitInner.Size = New System.Drawing.Size(730, 501)
        Me.splitInner.SplitterDistance = 430
        Me.splitInner.TabIndex = 0
        '
        'lblCandidatesTitle
        '
        Me.lblCandidatesTitle.AutoSize = True
        Me.lblCandidatesTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblCandidatesTitle.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold)
        Me.lblCandidatesTitle.Location = New System.Drawing.Point(10, 10)
        Me.lblCandidatesTitle.Name = "lblCandidatesTitle"
        Me.lblCandidatesTitle.Size = New System.Drawing.Size(86, 20)
        Me.lblCandidatesTitle.TabIndex = 0
        Me.lblCandidatesTitle.Text = "Candidates"
        '
        'lblPickHint
        '
        Me.lblPickHint.AutoSize = True
        Me.lblPickHint.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblPickHint.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Italic)
        Me.lblPickHint.ForeColor = System.Drawing.Color.Gray
        Me.lblPickHint.Location = New System.Drawing.Point(10, 30)
        Me.lblPickHint.Name = "lblPickHint"
        Me.lblPickHint.Padding = New System.Windows.Forms.Padding(0, 0, 0, 5)
        Me.lblPickHint.Size = New System.Drawing.Size(243, 18)
        Me.lblPickHint.TabIndex = 1
        Me.lblPickHint.Text = "Click [+ Select] to add a candidate to your ballot"
        '
        'pnlCandidates
        '
        Me.pnlCandidates.AutoScroll = True
        Me.pnlCandidates.BackColor = System.Drawing.Color.White
        Me.pnlCandidates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlCandidates.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCandidates.Location = New System.Drawing.Point(10, 48)
        Me.pnlCandidates.Name = "pnlCandidates"
        Me.pnlCandidates.Size = New System.Drawing.Size(410, 443)
        Me.pnlCandidates.TabIndex = 2
        '
        'lblHoldingTitle
        '
        Me.lblHoldingTitle.AutoSize = True
        Me.lblHoldingTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblHoldingTitle.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold)
        Me.lblHoldingTitle.Location = New System.Drawing.Point(10, 10)
        Me.lblHoldingTitle.Name = "lblHoldingTitle"
        Me.lblHoldingTitle.Size = New System.Drawing.Size(150, 20)
        Me.lblHoldingTitle.TabIndex = 0
        Me.lblHoldingTitle.Text = "My Ballot Selections"
        '
        'pnlHoldingList
        '
        Me.pnlHoldingList.AutoScroll = True
        Me.pnlHoldingList.BackColor = System.Drawing.Color.White
        Me.pnlHoldingList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHoldingList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlHoldingList.Location = New System.Drawing.Point(10, 30)
        Me.pnlHoldingList.Name = "pnlHoldingList"
        Me.pnlHoldingList.Size = New System.Drawing.Size(276, 461)
        Me.pnlHoldingList.TabIndex = 2
        Me.pnlHoldingList.Visible = False
        '
        'lblHoldingEmpty
        '
        Me.lblHoldingEmpty.BackColor = System.Drawing.Color.White
        Me.lblHoldingEmpty.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHoldingEmpty.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.lblHoldingEmpty.ForeColor = System.Drawing.Color.Gray
        Me.lblHoldingEmpty.Location = New System.Drawing.Point(10, 30)
        Me.lblHoldingEmpty.Name = "lblHoldingEmpty"
        Me.lblHoldingEmpty.Size = New System.Drawing.Size(276, 461)
        Me.lblHoldingEmpty.TabIndex = 1
        Me.lblHoldingEmpty.Text = "No candidates selected yet." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Click [+ Select] on a candidate."
        Me.lblHoldingEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlBottom
        '
        Me.pnlBottom.BackColor = System.Drawing.Color.White
        Me.pnlBottom.Controls.Add(Me.btnLogout)
        Me.pnlBottom.Controls.Add(Me.btnSubmitVote)
        Me.pnlBottom.Controls.Add(Me.lblCountdown)
        Me.pnlBottom.Controls.Add(Me.lblProgress)
        Me.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBottom.Location = New System.Drawing.Point(0, 581)
        Me.pnlBottom.Name = "pnlBottom"
        Me.pnlBottom.Size = New System.Drawing.Size(984, 50)
        Me.pnlBottom.TabIndex = 3
        '
        'btnLogout
        '
        Me.btnLogout.Location = New System.Drawing.Point(12, 8)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(120, 34)
        Me.btnLogout.TabIndex = 2
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = True
        '
        'btnSubmitVote
        '
        Me.btnSubmitVote.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSubmitVote.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnSubmitVote.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSubmitVote.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnSubmitVote.ForeColor = System.Drawing.Color.White
        Me.btnSubmitVote.Location = New System.Drawing.Point(792, 8)
        Me.btnSubmitVote.Name = "btnSubmitVote"
        Me.btnSubmitVote.Size = New System.Drawing.Size(180, 34)
        Me.btnSubmitVote.TabIndex = 1
        Me.btnSubmitVote.Text = "Submit Vote"
        Me.btnSubmitVote.UseVisualStyleBackColor = False
        '
        'lblCountdown
        '
        Me.lblCountdown.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblCountdown.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold)
        Me.lblCountdown.ForeColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.lblCountdown.Location = New System.Drawing.Point(342, 13)
        Me.lblCountdown.Name = "lblCountdown"
        Me.lblCountdown.Size = New System.Drawing.Size(300, 23)
        Me.lblCountdown.TabIndex = 3
        Me.lblCountdown.Text = "⏱ Loading timer..."
        Me.lblCountdown.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblProgress
        '
        Me.lblProgress.AutoSize = True
        Me.lblProgress.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.lblProgress.ForeColor = System.Drawing.Color.DimGray
        Me.lblProgress.Location = New System.Drawing.Point(150, 18)
        Me.lblProgress.Name = "lblProgress"
        Me.lblProgress.Size = New System.Drawing.Size(117, 15)
        Me.lblProgress.TabIndex = 0
        Me.lblProgress.Text = "0 candidates selected"
        '
        'tmrCountdown
        '
        Me.tmrCountdown.Enabled = True
        Me.tmrCountdown.Interval = 1000
        '
        'frmVoterDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(984, 631)
        Me.Controls.Add(Me.splitOuter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlBottom)
        Me.MinimumSize = New System.Drawing.Size(900, 500)
        Me.Name = "frmVoterDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Voter Dashboard"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.splitOuter.Panel1.ResumeLayout(False)
        Me.splitOuter.Panel1.PerformLayout()
        Me.splitOuter.Panel2.ResumeLayout(False)
        CType(Me.splitOuter, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitOuter.ResumeLayout(False)
        CType(Me.dgvElections, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitInner.Panel1.ResumeLayout(False)
        Me.splitInner.Panel1.PerformLayout()
        Me.splitInner.Panel2.ResumeLayout(False)
        CType(Me.splitInner, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitInner.ResumeLayout(False)
        Me.pnlBottom.ResumeLayout(False)
        Me.pnlBottom.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblWelcome As System.Windows.Forms.Label
    Friend WithEvents lblElectionLabel As System.Windows.Forms.Label
    Friend WithEvents splitOuter As System.Windows.Forms.SplitContainer
    Friend WithEvents lblPartyTitle As System.Windows.Forms.Label
    Friend WithEvents dgvElections As System.Windows.Forms.DataGridView
    Friend WithEvents lblNoElections As System.Windows.Forms.Label
    Friend WithEvents splitInner As System.Windows.Forms.SplitContainer
    Friend WithEvents lblCandidatesTitle As System.Windows.Forms.Label
    Friend WithEvents lblPickHint As System.Windows.Forms.Label
    Friend WithEvents pnlCandidates As System.Windows.Forms.Panel
    Friend WithEvents lblHoldingTitle As System.Windows.Forms.Label
    Friend WithEvents lblHoldingEmpty As System.Windows.Forms.Label
    Friend WithEvents pnlHoldingList As System.Windows.Forms.Panel
    Friend WithEvents pnlBottom As System.Windows.Forms.Panel
    Friend WithEvents lblCountdown As System.Windows.Forms.Label
    Friend WithEvents lblProgress As System.Windows.Forms.Label
    Friend WithEvents btnSubmitVote As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents tmrCountdown As System.Windows.Forms.Timer
End Class
