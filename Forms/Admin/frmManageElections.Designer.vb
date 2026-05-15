<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmManageElections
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
        Me.dgvElections = New System.Windows.Forms.DataGridView()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.txtTitle = New System.Windows.Forms.TextBox()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.dtpStart = New System.Windows.Forms.DateTimePicker()
        Me.dtpEnd = New System.Windows.Forms.DateTimePicker()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnViewHistory = New System.Windows.Forms.Button()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.btnClone = New System.Windows.Forms.Button()
        Me.btnTemplates = New System.Windows.Forms.Button()
        Me.tmrElectionCheck = New System.Windows.Forms.Timer(Me.components)
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        CType(Me.dgvElections, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.SteelBlue
        Me.pnlHeader.Controls.Add(Me.btnBack)
        Me.pnlHeader.Controls.Add(Me.lblFormTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(800, 50)
        Me.pnlHeader.TabIndex = 21
        '
        'lblFormTitle
        '
        Me.lblFormTitle.AutoSize = True
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormTitle.ForeColor = System.Drawing.Color.White
        Me.lblFormTitle.Location = New System.Drawing.Point(60, 12)
        Me.lblFormTitle.Name = "lblFormTitle"
        Me.lblFormTitle.Text = "Manage Elections"
        '
        '
        'dgvElections
        '
        Me.dgvElections.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvElections.Location = New System.Drawing.Point(12, 215)
        Me.dgvElections.Name = "dgvElections"
        Me.dgvElections.ReadOnly = True
        Me.dgvElections.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvElections.MultiSelect = False
        Me.dgvElections.Size = New System.Drawing.Size(560, 200)
        Me.dgvElections.TabIndex = 0
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(12, 160)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(120, 32)
        Me.btnAdd.TabIndex = 5
        Me.btnAdd.Text = "Add Election"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'txtTitle
        '
        Me.txtTitle.Location = New System.Drawing.Point(110, 20)
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(200, 20)
        Me.txtTitle.TabIndex = 1
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(110, 50)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(200, 50)
        Me.txtDescription.TabIndex = 2
        '
        'dtpStart
        '
        Me.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpStart.Location = New System.Drawing.Point(350, 20)
        Me.dtpStart.Name = "dtpStart"
        Me.dtpStart.Size = New System.Drawing.Size(120, 20)
        Me.dtpStart.TabIndex = 3
        '
        'dtpEnd
        '
        Me.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpEnd.Location = New System.Drawing.Point(350, 50)
        Me.dtpEnd.Name = "dtpEnd"
        Me.dtpEnd.Size = New System.Drawing.Size(120, 20)
        Me.dtpEnd.TabIndex = 4
        '
        'tmrElectionCheck
        '
        Me.tmrElectionCheck.Enabled = True
        Me.tmrElectionCheck.Interval = 60000
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(142, 160)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(120, 32)
        Me.btnDelete.TabIndex = 6
        Me.btnDelete.Text = "Archive Election"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnViewHistory
        '
        Me.btnViewHistory.Location = New System.Drawing.Point(272, 160)
        Me.btnViewHistory.Name = "btnViewHistory"
        Me.btnViewHistory.Size = New System.Drawing.Size(120, 32)
        Me.btnViewHistory.TabIndex = 7
        Me.btnViewHistory.Text = "View History"
        Me.btnViewHistory.UseVisualStyleBackColor = True
        '
        'btnClone
        '
        Me.btnClone.Location = New System.Drawing.Point(402, 160)
        Me.btnClone.Name = "btnClone"
        Me.btnClone.Size = New System.Drawing.Size(120, 32)
        Me.btnClone.TabIndex = 9
        Me.btnClone.Text = "Clone Election"
        Me.btnClone.UseVisualStyleBackColor = True
        '
        'btnTemplates
        '
        Me.btnTemplates.Location = New System.Drawing.Point(110, 110)
        Me.btnTemplates.Name = "btnTemplates"
        Me.btnTemplates.Size = New System.Drawing.Size(120, 32)
        Me.btnTemplates.TabIndex = 10
        Me.btnTemplates.Text = "Election Templates"
        Me.btnTemplates.UseVisualStyleBackColor = True
        '
        'btnBack
        '
        Me.btnBack.Location = New System.Drawing.Point(12, 12)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(80, 28)
        Me.btnBack.TabIndex = 8
        Me.btnBack.Text = "← Back"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'frmManageElections
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(584, 440)
        Me.Controls.Add(Me.dtpEnd)
        Me.Controls.Add(Me.dtpStart)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.txtTitle)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnViewHistory)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.btnTemplates)
        Me.Controls.Add(Me.btnClone)
        Me.Controls.Add(Me.dgvElections)
        Me.Name = "frmManageElections"
        Me.Text = "Manage Elections"
        CType(Me.dgvElections, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvElections As System.Windows.Forms.DataGridView
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents txtTitle As System.Windows.Forms.TextBox
    Friend WithEvents txtDescription As System.Windows.Forms.TextBox
    Friend WithEvents dtpStart As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpEnd As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnViewHistory As System.Windows.Forms.Button
    Friend WithEvents btnBack As System.Windows.Forms.Button
    Friend WithEvents tmrElectionCheck As System.Windows.Forms.Timer
    Friend WithEvents btnClone As System.Windows.Forms.Button
    Friend WithEvents btnTemplates As System.Windows.Forms.Button
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblFormTitle As System.Windows.Forms.Label
End Class
