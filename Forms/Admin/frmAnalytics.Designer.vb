<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAnalytics
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
        Me.components = New System.ComponentModel.Container()
        Dim ChartArea1 As New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim ChartArea2 As New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series2 As New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.splitCharts = New System.Windows.Forms.SplitContainer()
        Me.pnlTurnout = New System.Windows.Forms.Panel()
        Me.lblTurnoutTitle = New System.Windows.Forms.Label()
        Me.chartTurnout = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlTrends = New System.Windows.Forms.Panel()
        Me.lblTrendsTitle = New System.Windows.Forms.Label()
        Me.chartTrends = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlStats = New System.Windows.Forms.Panel()
        Me.lblVotesCast = New System.Windows.Forms.Label()
        Me.lblTotalVoters = New System.Windows.Forms.Label()
        Me.lblLiveParticipation = New System.Windows.Forms.Label()
        Me.refreshTimer = New System.Windows.Forms.Timer(Me.components)
        Me.pnlHeader.SuspendLayout()
        Me.pnlContent.SuspendLayout()
        CType(Me.splitCharts, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitCharts.Panel1.SuspendLayout()
        Me.splitCharts.Panel2.SuspendLayout()
        Me.splitCharts.SuspendLayout()
        Me.pnlTurnout.SuspendLayout()
        CType(Me.chartTurnout, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTrends.SuspendLayout()
        CType(Me.chartTrends, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlStats.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.btnClose)
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1000, 60)
        Me.pnlHeader.TabIndex = 0
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(950, 10)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(40, 40)
        Me.btnClose.TabIndex = 1
        Me.btnClose.Text = "X"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(20, 13)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(325, 32)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Voting Analytics Dashboard"
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.pnlContent.Controls.Add(Me.splitCharts)
        Me.pnlContent.Controls.Add(Me.pnlStats)
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(0, 60)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Padding = New System.Windows.Forms.Padding(20)
        Me.pnlContent.Size = New System.Drawing.Size(1000, 640)
        Me.pnlContent.TabIndex = 1
        '
        'splitCharts
        '
        Me.splitCharts.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.splitCharts.Location = New System.Drawing.Point(20, 103)
        Me.splitCharts.Name = "splitCharts"
        '
        'splitCharts.Panel1
        '
        Me.splitCharts.Panel1.Controls.Add(Me.pnlTurnout)
        '
        'splitCharts.Panel2
        '
        Me.splitCharts.Panel2.Controls.Add(Me.pnlTrends)
        Me.splitCharts.Size = New System.Drawing.Size(960, 517)
        Me.splitCharts.SplitterDistance = 475
        Me.splitCharts.TabIndex = 3
        '
        'pnlTurnout
        '
        Me.pnlTurnout.BackColor = System.Drawing.Color.White
        Me.pnlTurnout.Controls.Add(Me.lblTurnoutTitle)
        Me.pnlTurnout.Controls.Add(Me.chartTurnout)
        Me.pnlTurnout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTurnout.Location = New System.Drawing.Point(0, 0)
        Me.pnlTurnout.Name = "pnlTurnout"
        Me.pnlTurnout.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlTurnout.Size = New System.Drawing.Size(475, 517)
        Me.pnlTurnout.TabIndex = 0
        '
        'lblTurnoutTitle
        '
        Me.lblTurnoutTitle.AutoSize = True
        Me.lblTurnoutTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTurnoutTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTurnoutTitle.Location = New System.Drawing.Point(10, 10)
        Me.lblTurnoutTitle.Name = "lblTurnoutTitle"
        Me.lblTurnoutTitle.Size = New System.Drawing.Size(176, 21)
        Me.lblTurnoutTitle.TabIndex = 1
        Me.lblTurnoutTitle.Text = "Voter Turnout by Grade"
        '
        'chartTurnout
        '
        ChartArea1.Name = "ChartArea1"
        Me.chartTurnout.ChartAreas.Add(ChartArea1)
        Me.chartTurnout.Dock = System.Windows.Forms.DockStyle.Fill
        Legend1.Name = "Legend1"
        Me.chartTurnout.Legends.Add(Legend1)
        Me.chartTurnout.Location = New System.Drawing.Point(10, 31)
        Me.chartTurnout.Name = "chartTurnout"
        Series1.ChartArea = "ChartArea1"
        Series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar
        Series1.Legend = "Legend1"
        Series1.Name = "Voters"
        Me.chartTurnout.Series.Add(Series1)
        Me.chartTurnout.Size = New System.Drawing.Size(455, 476)
        Me.chartTurnout.TabIndex = 0
        '
        'pnlTrends
        '
        Me.pnlTrends.BackColor = System.Drawing.Color.White
        Me.pnlTrends.Controls.Add(Me.lblTrendsTitle)
        Me.pnlTrends.Controls.Add(Me.chartTrends)
        Me.pnlTrends.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTrends.Location = New System.Drawing.Point(0, 0)
        Me.pnlTrends.Name = "pnlTrends"
        Me.pnlTrends.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlTrends.Size = New System.Drawing.Size(481, 517)
        Me.pnlTrends.TabIndex = 1
        '
        'lblTrendsTitle
        '
        Me.lblTrendsTitle.AutoSize = True
        Me.lblTrendsTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTrendsTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTrendsTitle.Location = New System.Drawing.Point(10, 10)
        Me.lblTrendsTitle.Name = "lblTrendsTitle"
        Me.lblTrendsTitle.Size = New System.Drawing.Size(157, 21)
        Me.lblTrendsTitle.TabIndex = 1
        Me.lblTrendsTitle.Text = "Voting Trends (Hourly)"
        '
        'chartTrends
        '
        ChartArea2.Name = "ChartArea1"
        Me.chartTrends.ChartAreas.Add(ChartArea2)
        Me.chartTrends.Dock = System.Windows.Forms.DockStyle.Fill
        Legend2.Name = "Legend1"
        Me.chartTrends.Legends.Add(Legend2)
        Me.chartTrends.Location = New System.Drawing.Point(10, 31)
        Me.chartTrends.Name = "chartTrends"
        Series2.ChartArea = "ChartArea1"
        Series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line
        Series2.Legend = "Legend1"
        Series2.Name = "Votes"
        Me.chartTrends.Series.Add(Series2)
        Me.chartTrends.Size = New System.Drawing.Size(461, 476)
        Me.chartTrends.TabIndex = 0
        '
        'pnlStats
        '
        Me.pnlStats.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.pnlStats.Controls.Add(Me.lblVotesCast)
        Me.pnlStats.Controls.Add(Me.lblTotalVoters)
        Me.pnlStats.Controls.Add(Me.lblLiveParticipation)
        Me.pnlStats.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlStats.Location = New System.Drawing.Point(20, 20)
        Me.pnlStats.Name = "pnlStats"
        Me.pnlStats.Size = New System.Drawing.Size(960, 74)
        Me.pnlStats.TabIndex = 2
        '
        'lblVotesCast
        '
        Me.lblVotesCast.AutoSize = True
        Me.lblVotesCast.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblVotesCast.ForeColor = System.Drawing.Color.White
        Me.lblVotesCast.Location = New System.Drawing.Point(250, 25)
        Me.lblVotesCast.Name = "lblVotesCast"
        Me.lblVotesCast.Size = New System.Drawing.Size(95, 21)
        Me.lblVotesCast.TabIndex = 2
        Me.lblVotesCast.Text = "Votes Cast: 0"
        '
        'lblTotalVoters
        '
        Me.lblTotalVoters.AutoSize = True
        Me.lblTotalVoters.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblTotalVoters.ForeColor = System.Drawing.Color.White
        Me.lblTotalVoters.Location = New System.Drawing.Point(20, 25)
        Me.lblTotalVoters.Name = "lblTotalVoters"
        Me.lblTotalVoters.Size = New System.Drawing.Size(107, 21)
        Me.lblTotalVoters.TabIndex = 1
        Me.lblTotalVoters.Text = "Total Voters: 0"
        '
        'lblLiveParticipation
        '
        Me.lblLiveParticipation.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.lblLiveParticipation.AutoSize = True
        Me.lblLiveParticipation.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblLiveParticipation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.lblLiveParticipation.Location = New System.Drawing.Point(684, 25)
        Me.lblLiveParticipation.Name = "lblLiveParticipation"
        Me.lblLiveParticipation.Size = New System.Drawing.Size(176, 25)
        Me.lblLiveParticipation.TabIndex = 0
        Me.lblLiveParticipation.Text = "Participation: 0.0%"
        '
        'refreshTimer
        '
        Me.refreshTimer.Interval = 5000
        '
        'frmAnalytics
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 700)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmAnalytics"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Analytics"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlContent.ResumeLayout(False)
        Me.splitCharts.Panel1.ResumeLayout(False)
        Me.splitCharts.Panel1.PerformLayout()
        Me.splitCharts.Panel2.ResumeLayout(False)
        Me.splitCharts.Panel2.PerformLayout()
        CType(Me.splitCharts, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitCharts.ResumeLayout(False)
        Me.pnlTurnout.ResumeLayout(False)
        Me.pnlTurnout.PerformLayout()
        CType(Me.chartTurnout, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTrends.ResumeLayout(False)
        Me.pnlTrends.PerformLayout()
        CType(Me.chartTrends, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlStats.ResumeLayout(False)
        Me.pnlStats.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents pnlContent As Panel
    Friend WithEvents splitCharts As SplitContainer
    Friend WithEvents pnlTurnout As Panel
    Friend WithEvents lblTurnoutTitle As Label
    Friend WithEvents chartTurnout As DataVisualization.Charting.Chart
    Friend WithEvents pnlTrends As Panel
    Friend WithEvents lblTrendsTitle As Label
    Friend WithEvents chartTrends As DataVisualization.Charting.Chart
    Friend WithEvents pnlStats As Panel
    Friend WithEvents lblLiveParticipation As Label
    Friend WithEvents lblTotalVoters As Label
    Friend WithEvents lblVotesCast As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents refreshTimer As Timer
End Class
