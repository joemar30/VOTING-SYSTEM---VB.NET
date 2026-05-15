<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmResults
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
        Dim ChartArea1 As New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.cmbElection = New System.Windows.Forms.ComboBox()
        Me.btnTally = New System.Windows.Forms.Button()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.lblTotalVoters = New System.Windows.Forms.Label()
        Me.tabControl = New System.Windows.Forms.TabControl()
        Me.tpTable = New System.Windows.Forms.TabPage()
        Me.dgvResults = New System.Windows.Forms.DataGridView()
        Me.tpCharts = New System.Windows.Forms.TabPage()
        Me.chartResults = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.tabControl.SuspendLayout()
        Me.tpTable.SuspendLayout()
        CType(Me.dgvResults, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tpCharts.SuspendLayout()
        CType(Me.chartResults, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(900, 60)
        Me.pnlHeader.TabIndex = 5
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(20, 13)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(288, 32)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Election Results & Analytics"
        '
        'cmbElection
        '
        Me.cmbElection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbElection.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbElection.FormattingEnabled = True
        Me.cmbElection.Location = New System.Drawing.Point(20, 75)
        Me.cmbElection.Name = "cmbElection"
        Me.cmbElection.Size = New System.Drawing.Size(400, 25)
        Me.cmbElection.TabIndex = 0
        '
        'btnTally
        '
        Me.btnTally.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnTally.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTally.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTally.ForeColor = System.Drawing.Color.White
        Me.btnTally.Location = New System.Drawing.Point(430, 74)
        Me.btnTally.Name = "btnTally"
        Me.btnTally.Size = New System.Drawing.Size(100, 28)
        Me.btnTally.TabIndex = 1
        Me.btnTally.Text = "Show Tally"
        Me.btnTally.UseVisualStyleBackColor = False
        '
        'btnExport
        '
        Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExport.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExport.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnExport.ForeColor = System.Drawing.Color.White
        Me.btnExport.Location = New System.Drawing.Point(680, 74)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(100, 28)
        Me.btnExport.TabIndex = 2
        Me.btnExport.Text = "Export CSV"
        Me.btnExport.UseVisualStyleBackColor = False
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(155, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrint.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnPrint.ForeColor = System.Drawing.Color.White
        Me.btnPrint.Location = New System.Drawing.Point(786, 74)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(100, 28)
        Me.btnPrint.TabIndex = 6
        Me.btnPrint.Text = "Print Results"
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'lblTotalVoters
        '
        Me.lblTotalVoters.AutoSize = True
        Me.lblTotalVoters.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalVoters.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lblTotalVoters.Location = New System.Drawing.Point(20, 110)
        Me.lblTotalVoters.Name = "lblTotalVoters"
        Me.lblTotalVoters.Size = New System.Drawing.Size(200, 20)
        Me.lblTotalVoters.TabIndex = 3
        Me.lblTotalVoters.Text = "Total Participation: 0 Voters"
        '
        'tabControl
        '
        Me.tabControl.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tabControl.Controls.Add(Me.tpTable)
        Me.tabControl.Controls.Add(Me.tpCharts)
        Me.tabControl.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabControl.Location = New System.Drawing.Point(20, 140)
        Me.tabControl.Name = "tabControl"
        Me.tabControl.SelectedIndex = 0
        Me.tabControl.Size = New System.Drawing.Size(860, 440)
        Me.tabControl.TabIndex = 4
        '
        'tpTable
        '
        Me.tpTable.Controls.Add(Me.dgvResults)
        Me.tpTable.Location = New System.Drawing.Point(4, 24)
        Me.tpTable.Name = "tpTable"
        Me.tpTable.Padding = New System.Windows.Forms.Padding(3)
        Me.tpTable.Size = New System.Drawing.Size(852, 412)
        Me.tpTable.TabIndex = 0
        Me.tpTable.Text = "Tabular View"
        Me.tpTable.UseVisualStyleBackColor = True
        '
        'dgvResults
        '
        Me.dgvResults.AllowUserToAddRows = False
        Me.dgvResults.AllowUserToDeleteRows = False
        Me.dgvResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvResults.BackgroundColor = System.Drawing.Color.White
        Me.dgvResults.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvResults.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvResults.Location = New System.Drawing.Point(3, 3)
        Me.dgvResults.Name = "dgvResults"
        Me.dgvResults.ReadOnly = True
        Me.dgvResults.RowHeadersVisible = False
        Me.dgvResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvResults.Size = New System.Drawing.Size(846, 406)
        Me.dgvResults.TabIndex = 0
        '
        'tpCharts
        '
        Me.tpCharts.Controls.Add(Me.chartResults)
        Me.tpCharts.Location = New System.Drawing.Point(4, 24)
        Me.tpCharts.Name = "tpCharts"
        Me.tpCharts.Padding = New System.Windows.Forms.Padding(3)
        Me.tpCharts.Size = New System.Drawing.Size(852, 412)
        Me.tpCharts.TabIndex = 1
        Me.tpCharts.Text = "Visual Charts"
        Me.tpCharts.UseVisualStyleBackColor = True
        '
        'chartResults
        '
        ChartArea1.Name = "ChartArea1"
        Me.chartResults.ChartAreas.Add(ChartArea1)
        Me.chartResults.Dock = System.Windows.Forms.DockStyle.Fill
        Legend1.Name = "Legend1"
        Me.chartResults.Legends.Add(Legend1)
        Me.chartResults.Location = New System.Drawing.Point(3, 3)
        Me.chartResults.Name = "chartResults"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Votes"
        Me.chartResults.Series.Add(Series1)
        Me.chartResults.Size = New System.Drawing.Size(846, 406)
        Me.chartResults.TabIndex = 0
        Me.chartResults.Text = "Results Chart"
        '
        'frmResults
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(900, 600)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.tabControl)
        Me.Controls.Add(Me.lblTotalVoters)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.btnTally)
        Me.Controls.Add(Me.cmbElection)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MinimumSize = New System.Drawing.Size(900, 600)
        Me.Name = "frmResults"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Election Results & Analytics"
        Me.tabControl.ResumeLayout(False)
        Me.tpTable.ResumeLayout(False)
        CType(Me.dgvResults, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tpCharts.ResumeLayout(False)
        CType(Me.chartResults, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmbElection As System.Windows.Forms.ComboBox
    Friend WithEvents btnTally As System.Windows.Forms.Button
    Friend WithEvents btnExport As System.Windows.Forms.Button
    Friend WithEvents lblTotalVoters As System.Windows.Forms.Label
    Friend WithEvents tabControl As System.Windows.Forms.TabControl
    Friend WithEvents tpTable As System.Windows.Forms.TabPage
    Friend WithEvents dgvResults As System.Windows.Forms.DataGridView
    Friend WithEvents tpCharts As System.Windows.Forms.TabPage
    Friend WithEvents chartResults As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents btnPrint As Button
End Class
