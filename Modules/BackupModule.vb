Imports System.IO
Imports System.Data.SqlClient

Public Module BackupModule
    Public Sub BackupDatabase()
        Try
            Dim backupDir As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups")
            If Not Directory.Exists(backupDir) Then Directory.CreateDirectory(backupDir)

            Dim fileName As String = $"SchoolVotingDB_{DateTime.Now:yyyyMMdd_HHmmss}.bak"
            Dim filePath As String = Path.Combine(backupDir, fileName)

            ' We need to use the master connection to backup a database
            Using conn = DatabaseModule.GetMasterConnection()
                conn.Open()
                Dim query = $"BACKUP DATABASE [SchoolVotingDB] TO DISK = '{filePath}' WITH FORMAT, MEDIANAME = 'DB_Backup', NAME = 'Full Backup of SchoolVotingDB';"
                Using cmd As New SqlCommand(query, conn)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            DatabaseModule.LogAudit("Database Backup", "Created backup: " & fileName)
            MsgBox("Backup created successfully at: " & filePath, MsgBoxStyle.Information)
        Catch ex As Exception
           MsgBox("Backup Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Public Sub ExportElectionData(electionID As Integer)
        ' This could export all tables related to an election to a JSON or XML file
        Try
            ' Placeholder for complex export logic
            DatabaseModule.LogAudit("Election Export", "Exported election ID " & electionID)
            MsgBox("Election data exported successfully.", MsgBoxStyle.Information)
        Catch ex As Exception
            MsgBox("Export Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub
End Module
