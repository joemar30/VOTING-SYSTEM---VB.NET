<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmVoteReceipt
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.lblVoterName = New System.Windows.Forms.Label()
        Me.lblElectionName = New System.Windows.Forms.Label()
        Me.lblTimestamp = New System.Windows.Forms.Label()
        Me.pnlReceipt = New System.Windows.Forms.Panel()
        Me.dgvReceipt = New System.Windows.Forms.DataGridView()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.pnlReceipt.SuspendLayout()
        CType(Me.dgvReceipt, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(20, 15)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "VOTE RECEIPT"
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.DimGray
        Me.lblSubtitle.Location = New System.Drawing.Point(22, 48)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "Your vote has been recorded. Please keep this receipt for your records."
        '
        'lblVoterName
        '
        Me.lblVoterName.AutoSize = True
        Me.lblVoterName.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.lblVoterName.Location = New System.Drawing.Point(20, 80)
        Me.lblVoterName.Name = "lblVoterName"
        Me.lblVoterName.TabIndex = 2
        Me.lblVoterName.Text = "Voter:"
        '
        'lblElectionName
        '
        Me.lblElectionName.AutoSize = True
        Me.lblElectionName.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.lblElectionName.Location = New System.Drawing.Point(20, 102)
        Me.lblElectionName.Name = "lblElectionName"
        Me.lblElectionName.TabIndex = 3
        Me.lblElectionName.Text = "Election:"
        '
        'lblTimestamp
        '
        Me.lblTimestamp.AutoSize = True
        Me.lblTimestamp.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.lblTimestamp.Location = New System.Drawing.Point(20, 124)
        Me.lblTimestamp.Name = "lblTimestamp"
        Me.lblTimestamp.TabIndex = 4
        Me.lblTimestamp.Text = "Date & Time:"
        '
        'pnlReceipt
        '
        Me.pnlReceipt.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlReceipt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlReceipt.Controls.Add(Me.dgvReceipt)
        Me.pnlReceipt.Location = New System.Drawing.Point(20, 155)
        Me.pnlReceipt.Name = "pnlReceipt"
        Me.pnlReceipt.Padding = New System.Windows.Forms.Padding(5)
        Me.pnlReceipt.Size = New System.Drawing.Size(544, 280)
        Me.pnlReceipt.TabIndex = 5
        '
        'dgvReceipt
        '
        Me.dgvReceipt.AllowUserToAddRows = False
        Me.dgvReceipt.AllowUserToDeleteRows = False
        Me.dgvReceipt.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvReceipt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvReceipt.Name = "dgvReceipt"
        Me.dgvReceipt.ReadOnly = True
        Me.dgvReceipt.RowHeadersVisible = False
        Me.dgvReceipt.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvReceipt.TabIndex = 0
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnClose.Location = New System.Drawing.Point(384, 455)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(180, 40)
        Me.btnClose.TabIndex = 6
        Me.btnClose.Text = "Done"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'frmVoteReceipt
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(584, 511)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.pnlReceipt)
        Me.Controls.Add(Me.lblTimestamp)
        Me.Controls.Add(Me.lblElectionName)
        Me.Controls.Add(Me.lblVoterName)
        Me.Controls.Add(Me.lblSubtitle)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "frmVoteReceipt"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Vote Receipt"
        Me.pnlReceipt.ResumeLayout(False)
        CType(Me.dgvReceipt, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents lblVoterName As System.Windows.Forms.Label
    Friend WithEvents lblElectionName As System.Windows.Forms.Label
    Friend WithEvents lblTimestamp As System.Windows.Forms.Label
    Friend WithEvents pnlReceipt As System.Windows.Forms.Panel
    Friend WithEvents dgvReceipt As System.Windows.Forms.DataGridView
    Friend WithEvents btnClose As System.Windows.Forms.Button
End Class
