Imports System.IO

Public Class frmAuditLog
    Private Sub frmAuditLog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAuditLogs()
    End Sub

    Private Sub LoadAuditLogs()
        Try
            Dim query As String = "SELECT a.LogID, u.Username, a.Action, a.Details, a.IPAddress, a.ComputerName, a.Timestamp " &
                                 "FROM AuditLog a " &
                                 "LEFT JOIN Users u ON a.UserID = u.UserID " &
                                 "ORDER BY a.Timestamp DESC"
            Dim dt As DataTable = DatabaseModule.ExecuteQuery(query)
            dgvAuditLogs.DataSource = dt
            
            ' Format columns
            If dgvAuditLogs.Columns.Count > 0 Then
                dgvAuditLogs.Columns("LogID").Width = 60
                dgvAuditLogs.Columns("Username").Width = 100
                dgvAuditLogs.Columns("Action").Width = 120
                dgvAuditLogs.Columns("Details").Width = 250
                dgvAuditLogs.Columns("IPAddress").Width = 100
                dgvAuditLogs.Columns("ComputerName").Width = 120
                dgvAuditLogs.Columns("Timestamp").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
            End If
        Catch ex As Exception
            MsgBox("Error loading audit logs: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadAuditLogs()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            If dgvAuditLogs.Rows.Count = 0 Then
                MsgBox("No data to export.", MsgBoxStyle.Information)
                Return
            End If

            Dim sfd As New SaveFileDialog()
            sfd.Filter = "CSV files (*.csv)|*.csv"
            sfd.FileName = "AuditLogs_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".csv"

            If sfd.ShowDialog() = DialogResult.OK Then
                Using sw As New StreamWriter(sfd.FileName)
                    ' Header
                    Dim headers = dgvAuditLogs.Columns.Cast(Of DataGridViewColumn)().Select(Function(c) """" & c.HeaderText & """")
                    sw.WriteLine(String.Join(",", headers))

                    ' Rows
                    For Each row As DataGridViewRow In dgvAuditLogs.Rows
                        If Not row.IsNewRow Then
                            Dim cells = row.Cells.Cast(Of DataGridViewCell)().Select(Function(c) """" & c.Value.ToString().Replace("""", """""") & """")
                            sw.WriteLine(String.Join(",", cells))
                        End If
                    Next
                End Using
                MsgBox("Audit logs exported successfully!", MsgBoxStyle.Information)
                DatabaseModule.LogAudit("Export Audit Logs", "Exported logs to " & Path.GetFileName(sfd.FileName))
            End If
        Catch ex As Exception
            MsgBox("Error exporting logs: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub
End Class
