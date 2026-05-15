Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Linq

Public Class frmAnalytics
    Private Sub frmAnalytics_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        refreshTimer.Start()
    End Sub

    Private Sub refreshTimer_Tick(sender As Object, e As EventArgs) Handles refreshTimer.Tick
        LoadData()
    End Sub

    Private Sub LoadData()
        If Me.IsDisposed OrElse chartTurnout Is Nothing OrElse chartTrends Is Nothing Then Return

        Try
            ' 1. Global Stats
            Dim totalVoters = Convert.ToInt32(DatabaseModule.ExecuteScalar("SELECT COUNT(*) FROM Users WHERE Role='Voter' AND IsActive=1 AND (IsDeleted=0 OR IsDeleted IS NULL)"))
            Dim votesCast = Convert.ToInt32(DatabaseModule.ExecuteScalar("SELECT COUNT(DISTINCT VoterID) FROM VoterLog WHERE HasVoted=1"))

            lblTotalVoters.Text = "Total Eligible Voters: " & totalVoters
            lblVotesCast.Text = "Total Votes Cast: " & votesCast

            If totalVoters > 0 Then
                ' Force floating point division with CDbl
                Dim percent As Double = (CDbl(votesCast) / CDbl(totalVoters)) * 100.0
                lblLiveParticipation.Text = "Participation: " & percent.ToString("F1") & "%"
            Else
                lblLiveParticipation.Text = "Participation: 0.0%"
            End If

            ' 2. Turnout by Grade
            Dim turnoutQuery As String =
                "SELECT Grade, COUNT(DISTINCT CASE WHEN HasVoted=1 THEN VoterID END) as VotedCount " &
                "FROM Users u LEFT JOIN VoterLog vl ON u.UserID = vl.VoterID " &
                "WHERE u.Role='Voter' AND (u.IsDeleted=0 OR u.IsDeleted IS NULL) " &
                "GROUP BY Grade"

            Dim dtTurnout As DataTable = DatabaseModule.ExecuteQuery(turnoutQuery)

            Dim sTurnout = GetSafeSeries(chartTurnout, "Voters", SeriesChartType.Bar)
            If sTurnout IsNot Nothing Then
                sTurnout.Points.Clear()
                For Each row As DataRow In dtTurnout.Rows
                    Dim grade = If(row("Grade") Is DBNull.Value, "Unknown", row("Grade").ToString())
                    Dim voted = Convert.ToInt32(row("VotedCount"))

                    Dim pointIndex = sTurnout.Points.AddXY(grade, voted)
                    sTurnout.Points(pointIndex).ToolTip = grade & ": " & voted & " votes"
                Next
            End If

            ' 3. Voting Trends (Hourly)
            Dim trendsQuery As String = "SELECT DATEPART(HOUR, ISNULL(VotedAt, GETDATE())) as VoteHour, COUNT(*) as VoteCount " &
                                       "FROM VoterLog " &
                                       "WHERE HasVoted=1 " &
                                       "GROUP BY DATEPART(HOUR, ISNULL(VotedAt, GETDATE())) " &
                                       "ORDER BY VoteHour"
            Dim dtTrends As DataTable = DatabaseModule.ExecuteQuery(trendsQuery)

            Dim sTrends = GetSafeSeries(chartTrends, "Votes", SeriesChartType.Line)
            If sTrends IsNot Nothing Then
                sTrends.Points.Clear()
                For Each row As DataRow In dtTrends.Rows
                    Dim hr = Convert.ToInt32(row("VoteHour"))
                    Dim count = Convert.ToInt32(row("VoteCount"))
                    Dim label = hr.ToString("00") & ":00"
                    sTrends.Points.AddXY(label, count)
                Next
            End If

        Catch ex As Exception
            Debug.WriteLine("Analytics Error: " & ex.Message)
            lblLiveParticipation.Text = "Data Error"
        End Try
    End Sub

    ''' <summary>Safely gets a series from a chart, creating it if it doesn't exist.</summary>
    Private Function GetSafeSeries(ByVal chart As Chart, ByVal seriesName As String, ByVal type As SeriesChartType) As Series
        Try
            ' Basic null and disposal checks
            If chart Is Nothing Then Return Nothing
            If chart.IsDisposed Then Return Nothing

            ' Try to find existing series by name (case-insensitive)
            For Each s As Series In chart.Series
                If String.Equals(s.Name, seriesName, StringComparison.OrdinalIgnoreCase) Then
                    Return s
                End If
            Next

            ' Create new if not found
            Dim newSeries As New Series(seriesName) With {.ChartType = type}
            chart.Series.Add(newSeries)
            Return newSeries
        Catch ex As Exception
            Debug.WriteLine("GetSafeSeries Error: " & ex.Message)
            Return Nothing
        End Try
    End Function

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class
