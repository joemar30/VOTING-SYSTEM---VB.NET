<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAdminDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.btnManageVoters = New System.Windows.Forms.Button()
        Me.btnManageElections = New System.Windows.Forms.Button()
        Me.btnManageCandidates = New System.Windows.Forms.Button()
        Me.btnViewResults = New System.Windows.Forms.Button()
        Me.btnAnalytics = New System.Windows.Forms.Button()
        Me.btnAuditLogs = New System.Windows.Forms.Button()
        Me.btnBackup = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.pnlStats = New System.Windows.Forms.Panel()
        Me.lblTotalVoters = New System.Windows.Forms.Label()
        Me.pnlActiveElections = New System.Windows.Forms.Panel()
        Me.lblActiveElections = New System.Windows.Forms.Label()
        Me.pnlTotalVotes = New System.Windows.Forms.Panel()
        Me.lblTotalVotes = New System.Windows.Forms.Label()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.pnlMain = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlStats.SuspendLayout()
        Me.pnlActiveElections.SuspendLayout()
        Me.pnlTotalVotes.SuspendLayout()
        Me.pnlSidebar.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlMain.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(44, 62, 80)
        Me.pnlSidebar.Controls.Add(Me.btnManageVoters)
        Me.pnlSidebar.Controls.Add(Me.btnManageElections)
        Me.pnlSidebar.Controls.Add(Me.btnManageCandidates)
        Me.pnlSidebar.Controls.Add(Me.btnViewResults)
        Me.pnlSidebar.Controls.Add(Me.btnAnalytics)
        Me.pnlSidebar.Controls.Add(Me.btnAuditLogs)
        Me.pnlSidebar.Controls.Add(Me.btnBackup)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(220, 500)
        Me.pnlSidebar.TabIndex = 7
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(52, 152, 219)
        Me.pnlHeader.Controls.Add(Me.lblWelcome)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(220, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(764, 70)
        Me.pnlHeader.TabIndex = 8
        '
        'pnlMain
        '
        Me.pnlMain.AutoScroll = True
        Me.pnlMain.Controls.Add(Me.pnlStats)
        Me.pnlMain.Controls.Add(Me.pnlActiveElections)
        Me.pnlMain.Controls.Add(Me.pnlTotalVotes)
        Me.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMain.Location = New System.Drawing.Point(220, 70)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Padding = New System.Windows.Forms.Padding(20)
        Me.pnlMain.Size = New System.Drawing.Size(764, 430)
        Me.pnlMain.TabIndex = 9
        '
        'lblWelcome
        '
        Me.lblWelcome.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI Semibold", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblWelcome.ForeColor = System.Drawing.Color.White
        Me.lblWelcome.Location = New System.Drawing.Point(0, 0)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(764, 70)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Welcome, Administrator"
        Me.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblWelcome.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        '
        'btnManageVoters
        '
        Me.btnManageVoters.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnManageVoters.ForeColor = System.Drawing.Color.White
        Me.btnManageVoters.FlatAppearance.BorderSize = 0
        Me.btnManageVoters.BackColor = System.Drawing.Color.FromArgb(52, 73, 94)
        Me.btnManageVoters.Location = New System.Drawing.Point(0, 20)
        Me.btnManageVoters.Name = "btnManageVoters"
        Me.btnManageVoters.Size = New System.Drawing.Size(220, 50)
        Me.btnManageVoters.TabIndex = 1
        Me.btnManageVoters.Text = "  Manage Students & Voters"
        Me.btnManageVoters.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnManageVoters.UseVisualStyleBackColor = False
        '
        'btnManageElections
        '
        Me.btnManageElections.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnManageElections.ForeColor = System.Drawing.Color.White
        Me.btnManageElections.FlatAppearance.BorderSize = 0
        Me.btnManageElections.BackColor = System.Drawing.Color.FromArgb(52, 73, 94)
        Me.btnManageElections.Location = New System.Drawing.Point(0, 75)
        Me.btnManageElections.Name = "btnManageElections"
        Me.btnManageElections.Size = New System.Drawing.Size(220, 50)
        Me.btnManageElections.TabIndex = 2
        Me.btnManageElections.Text = "  Manage Elections"
        Me.btnManageElections.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnManageElections.UseVisualStyleBackColor = False
        '
        'btnManageCandidates
        '
        Me.btnManageCandidates.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnManageCandidates.ForeColor = System.Drawing.Color.White
        Me.btnManageCandidates.FlatAppearance.BorderSize = 0
        Me.btnManageCandidates.BackColor = System.Drawing.Color.FromArgb(52, 73, 94)
        Me.btnManageCandidates.Location = New System.Drawing.Point(0, 130)
        Me.btnManageCandidates.Name = "btnManageCandidates"
        Me.btnManageCandidates.Size = New System.Drawing.Size(220, 50)
        Me.btnManageCandidates.TabIndex = 3
        Me.btnManageCandidates.Text = "  Manage Candidates"
        Me.btnManageCandidates.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnManageCandidates.UseVisualStyleBackColor = False
        '
        'btnViewResults
        '
        Me.btnViewResults.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnViewResults.ForeColor = System.Drawing.Color.White
        Me.btnViewResults.FlatAppearance.BorderSize = 0
        Me.btnViewResults.BackColor = System.Drawing.Color.FromArgb(52, 73, 94)
        Me.btnViewResults.Location = New System.Drawing.Point(0, 185)
        Me.btnViewResults.Name = "btnViewResults"
        Me.btnViewResults.Size = New System.Drawing.Size(220, 50)
        Me.btnViewResults.TabIndex = 4
        Me.btnViewResults.Text = "  View Results"
        Me.btnViewResults.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnViewResults.UseVisualStyleBackColor = False
        '
        'btnAnalytics
        '
        Me.btnAnalytics.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAnalytics.ForeColor = System.Drawing.Color.White
        Me.btnAnalytics.FlatAppearance.BorderSize = 0
        Me.btnAnalytics.BackColor = System.Drawing.Color.FromArgb(52, 73, 94)
        Me.btnAnalytics.Location = New System.Drawing.Point(0, 240)
        Me.btnAnalytics.Name = "btnAnalytics"
        Me.btnAnalytics.Size = New System.Drawing.Size(220, 50)
        Me.btnAnalytics.TabIndex = 6
        Me.btnAnalytics.Text = "  Voting Analytics"
        Me.btnAnalytics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAnalytics.UseVisualStyleBackColor = False
        '
        'btnAuditLogs
        '
        Me.btnAuditLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAuditLogs.ForeColor = System.Drawing.Color.White
        Me.btnAuditLogs.FlatAppearance.BorderSize = 0
        Me.btnAuditLogs.BackColor = System.Drawing.Color.FromArgb(52, 73, 94)
        Me.btnAuditLogs.Location = New System.Drawing.Point(0, 295)
        Me.btnAuditLogs.Name = "btnAuditLogs"
        Me.btnAuditLogs.Size = New System.Drawing.Size(220, 50)
        Me.btnAuditLogs.TabIndex = 7
        Me.btnAuditLogs.Text = "  System Audit Trail"
        Me.btnAuditLogs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAuditLogs.UseVisualStyleBackColor = False
        '
        'btnBackup
        '
        Me.btnBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBackup.ForeColor = System.Drawing.Color.White
        Me.btnBackup.FlatAppearance.BorderSize = 0
        Me.btnBackup.BackColor = System.Drawing.Color.FromArgb(52, 73, 94)
        Me.btnBackup.Location = New System.Drawing.Point(0, 350)
        Me.btnBackup.Name = "btnBackup"
        Me.btnBackup.Size = New System.Drawing.Size(220, 50)
        Me.btnBackup.TabIndex = 8
        Me.btnBackup.Text = "  Backup System"
        Me.btnBackup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBackup.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60)
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.BackColor = System.Drawing.Color.Transparent
        Me.btnLogout.Location = New System.Drawing.Point(0, 450)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(220, 50)
        Me.btnLogout.TabIndex = 5
        Me.btnLogout.Text = "  Logout"
        Me.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'pnlStats
        '
        Me.pnlStats.BackColor = System.Drawing.Color.White
        Me.pnlStats.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.pnlStats.Controls.Add(Me.lblTotalVoters)
        Me.pnlStats.Location = New System.Drawing.Point(23, 23)
        Me.pnlStats.Name = "pnlStats"
        Me.pnlStats.Size = New System.Drawing.Size(220, 100)
        Me.pnlStats.TabIndex = 6
        Me.pnlStats.Tag = "card"
        '
        'lblTotalVoters
        '
        Me.lblTotalVoters.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalVoters.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalVoters.Location = New System.Drawing.Point(0, 0)
        Me.lblTotalVoters.Name = "lblTotalVoters"
        Me.lblTotalVoters.Size = New System.Drawing.Size(220, 100)
        Me.lblTotalVoters.TabIndex = 0
        Me.lblTotalVoters.Text = "Total Voters: 0"
        Me.lblTotalVoters.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlActiveElections
        '
        Me.pnlActiveElections.BackColor = System.Drawing.Color.White
        Me.pnlActiveElections.Controls.Add(Me.lblActiveElections)
        Me.pnlActiveElections.Location = New System.Drawing.Point(250, 23)
        Me.pnlActiveElections.Name = "pnlActiveElections"
        Me.pnlActiveElections.Size = New System.Drawing.Size(220, 100)
        Me.pnlActiveElections.TabIndex = 10
        Me.pnlActiveElections.Tag = "card"
        '
        'lblActiveElections
        '
        Me.lblActiveElections.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblActiveElections.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblActiveElections.Location = New System.Drawing.Point(0, 0)
        Me.lblActiveElections.Name = "lblActiveElections"
        Me.lblActiveElections.Size = New System.Drawing.Size(220, 100)
        Me.lblActiveElections.TabIndex = 0
        Me.lblActiveElections.Text = "Active Elections: 0"
        Me.lblActiveElections.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlTotalVotes
        '
        Me.pnlTotalVotes.BackColor = System.Drawing.Color.White
        Me.pnlTotalVotes.Controls.Add(Me.lblTotalVotes)
        Me.pnlTotalVotes.Location = New System.Drawing.Point(480, 23)
        Me.pnlTotalVotes.Name = "pnlTotalVotes"
        Me.pnlTotalVotes.Size = New System.Drawing.Size(220, 100)
        Me.pnlTotalVotes.TabIndex = 11
        Me.pnlTotalVotes.Tag = "card"
        '
        'lblTotalVotes
        '
        Me.lblTotalVotes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalVotes.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalVotes.Location = New System.Drawing.Point(0, 0)
        Me.lblTotalVotes.Name = "lblTotalVotes"
        Me.lblTotalVotes.Size = New System.Drawing.Size(220, 100)
        Me.lblTotalVotes.TabIndex = 0
        Me.lblTotalVotes.Text = "Total Votes: 0"
        Me.lblTotalVotes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmAdminDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(984, 500)
        Me.Controls.Add(Me.pnlMain)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlSidebar)
        Me.MinimumSize = New System.Drawing.Size(800, 500)
        Me.Name = "frmAdminDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Admin Dashboard"
        Me.pnlStats.ResumeLayout(False)
        Me.pnlActiveElections.ResumeLayout(False)
        Me.pnlTotalVotes.ResumeLayout(False)
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlMain.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblWelcome As System.Windows.Forms.Label
    Friend WithEvents btnManageVoters As System.Windows.Forms.Button
    Friend WithEvents btnManageElections As System.Windows.Forms.Button
    Friend WithEvents btnManageCandidates As System.Windows.Forms.Button
    Friend WithEvents btnViewResults As System.Windows.Forms.Button
    Friend WithEvents btnAnalytics As System.Windows.Forms.Button
    Friend WithEvents btnAuditLogs As System.Windows.Forms.Button
    Friend WithEvents btnBackup As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents pnlStats As System.Windows.Forms.Panel
    Friend WithEvents lblTotalVoters As System.Windows.Forms.Label
    Friend WithEvents pnlActiveElections As System.Windows.Forms.Panel
    Friend WithEvents lblActiveElections As System.Windows.Forms.Label
    Friend WithEvents pnlTotalVotes As System.Windows.Forms.Panel
    Friend WithEvents lblTotalVotes As System.Windows.Forms.Label
    Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents pnlMain As System.Windows.Forms.FlowLayoutPanel
End Class
