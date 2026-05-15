Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Security.Cryptography
Imports System.Text

Public Module DatabaseModule
    ' Connection string - uses master database first to create the main database if needed
    Public connStr As String = "Data Source=.\SQLEXPRESS;Initial Catalog=SchoolVotingDB;Integrated Security=True;Connection Timeout=10"
    Public masterConnStr As String = "Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;Connection Timeout=10"

    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(connStr)
    End Function

    Public Function GetMasterConnection() As SqlConnection
        Return New SqlConnection(masterConnStr)
    End Function

    Public Sub InitializeDatabase()
        Try
            ' First, create the database if it doesn't exist
            CreateDatabaseIfNotExists()

            ' Then create the Users table if it doesn't exist
            CreateUsersTableIfNotExists()

            ' Finally, create the admin user if it doesn't exist
            CreateAdminUserIfNotExists()

            ' Apply any pending schema migrations
            ApplyMigrations()
        Catch ex As Exception
            MsgBox("Database Initialization Error: " & ex.Message & vbCrLf & ex.StackTrace, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub CreateDatabaseIfNotExists()
        Try
            Using conn = GetMasterConnection()
                conn.Open()
                Dim dbCheckQuery As String = "SELECT COUNT(*) FROM sys.databases WHERE name='SchoolVotingDB'"
                Using cmd As New SqlCommand(dbCheckQuery, conn)
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Convert.ToInt32(result) = 0 Then
                        ' Database doesn't exist, create it
                        Dim createDbQuery As String = "CREATE DATABASE SchoolVotingDB"
                        Using createCmd As New SqlCommand(createDbQuery, conn)
                            createCmd.ExecuteNonQuery()
                        End Using
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Database Creation Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub CreateUsersTableIfNotExists()
        Try
            Dim tableCheckQuery As String = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users') " &
                                           "BEGIN " &
                                           "CREATE TABLE Users (" &
                                           "UserID INT PRIMARY KEY IDENTITY(1,1), " &
                                           "Username NVARCHAR(50) NOT NULL UNIQUE, " &
                                           "Password NVARCHAR(MAX) NOT NULL, " &
                                           "FullName NVARCHAR(100), " &
                                           "Role NVARCHAR(20) NOT NULL, " &
                                           "IsActive BIT DEFAULT 1) " &
                                           "END"
            ExecuteNonQuery(tableCheckQuery)
        Catch ex As Exception
            MsgBox("Table Creation Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub CreateAdminUserIfNotExists()
        Try
            ' Check if admin user exists
            Dim query As String = "SELECT COUNT(*) FROM Users WHERE Username='admin' AND Role='Admin'"
            Dim result As Object = ExecuteScalar(query)
            Dim count As Integer = If(result IsNot Nothing, Convert.ToInt32(result), 0)

            If count = 0 Then
                ' Hash the correct default password "admin123"
                ' SHA256("admin123") = 240be518fabd2724ddb6f0403f3d558f1ca8eac5061138392095f95015b6d768
                Dim hashedPassword As String = HashPasswordSHA256("admin123")

                ' Create the admin user
                Dim insertQuery As String = "INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES (@user, @pass, @name, @role, 1)"
                Dim params As New Dictionary(Of String, Object) From {
                    {"@user", "admin"},
                    {"@pass", hashedPassword},
                    {"@name", "System Administrator"},
                    {"@role", "Admin"}
                }
                ExecuteNonQuery(insertQuery, params)
            End If
        Catch ex As Exception
            MsgBox("Admin User Creation Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Public Sub InitializeAdminUser()
        ' Call the new comprehensive initialization
        InitializeDatabase()
    End Sub

    ' ─────────────────────────────────────────────
    '  SCHEMA MIGRATIONS
    '  Safely adds new columns/tables without breaking existing data
    ' ─────────────────────────────────────────────
    Private Sub ApplyMigrations()
        ' Migration 1: Add IsDeleted column to Users (soft-delete for voters)
        Dim addIsDeleted As String =
            "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS " &
            "WHERE TABLE_NAME='Users' AND COLUMN_NAME='IsDeleted') " &
            "BEGIN ALTER TABLE Users ADD IsDeleted BIT DEFAULT 0 END"
        ExecuteNonQuery(addIsDeleted)

        ' Migration 2: Create ElectionHistory table
        Dim createHistory As String =
            "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES " &
            "WHERE TABLE_NAME = 'ElectionHistory') " &
            "BEGIN " &
            "CREATE TABLE ElectionHistory (" &
            "HistoryID INT PRIMARY KEY IDENTITY(1,1), " &
            "ElectionID INT, " &
            "Title NVARCHAR(100), " &
            "Description NVARCHAR(500), " &
            "StartDate DATETIME, " &
            "EndDate DATETIME, " &
            "Status NVARCHAR(20), " &
            "DeletedAt DATETIME DEFAULT GETDATE(), " &
            "DeletedBy NVARCHAR(50)) " &
            "END"
        ExecuteNonQuery(createHistory)

        ' Migration 3: Create AuditLog table
        Dim createAuditLog As String =
            "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES " &
            "WHERE TABLE_NAME = 'AuditLog') " &
            "BEGIN " &
            "CREATE TABLE AuditLog (" &
            "LogID INT PRIMARY KEY IDENTITY(1,1), " &
            "UserID INT, " &
            "Action NVARCHAR(100), " &
            "Details NVARCHAR(MAX), " &
            "IPAddress NVARCHAR(45), " &
            "ComputerName NVARCHAR(100), " &
            "Timestamp DATETIME DEFAULT GETDATE()) " &
            "END"
        ExecuteNonQuery(createAuditLog)

        ' Migration 4: Create Feedback table
        Dim createFeedback As String =
            "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES " &
            "WHERE TABLE_NAME = 'Feedback') " &
            "BEGIN " &
            "CREATE TABLE Feedback (" &
            "FeedbackID INT PRIMARY KEY IDENTITY(1,1), " &
            "VoterID INT, " &
            "ElectionID INT, " &
            "Rating INT, " &
            "Comments NVARCHAR(MAX), " &
            "SubmittedAt DATETIME DEFAULT GETDATE()) " &
            "END"
        ExecuteNonQuery(createFeedback)

        ' Migration 5: Create Campaigns table
        Dim createCampaigns As String =
            "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES " &
            "WHERE TABLE_NAME = 'Campaigns') " &
            "BEGIN " &
            "CREATE TABLE Campaigns (" &
            "CampaignID INT PRIMARY KEY IDENTITY(1,1), " &
            "CandidateID INT, " &
            "Slogan NVARCHAR(200), " &
            "Biography NVARCHAR(MAX), " &
            "Website NVARCHAR(100), " &
            "VideoURL NVARCHAR(200), " &
            "ColorHex NVARCHAR(7) DEFAULT '#000000') " &
            "END"
        ExecuteNonQuery(createCampaigns)

        ' Migration 6: Create ElectionTemplates table
        Dim createTemplates As String =
            "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES " &
            "WHERE TABLE_NAME = 'ElectionTemplates') " &
            "BEGIN " &
            "CREATE TABLE ElectionTemplates (" &
            "TemplateID INT PRIMARY KEY IDENTITY(1,1), " &
            "TemplateName NVARCHAR(100), " &
            "Description NVARCHAR(MAX), " &
            "PositionsJSON NVARCHAR(MAX), " &
            "CreatedAt DATETIME DEFAULT GETDATE()) " &
            "END"
        ExecuteNonQuery(createTemplates)

        ' Migration 7: Create VoterSessions table
        Dim createVoterSessions As String =
            "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES " &
            "WHERE TABLE_NAME = 'VoterSessions') " &
            "BEGIN " &
            "CREATE TABLE VoterSessions (" &
            "SessionID INT PRIMARY KEY IDENTITY(1,1), " &
            "VoterID INT, " &
            "LoginTime DATETIME DEFAULT GETDATE(), " &
            "LogoutTime DATETIME, " &
            "UserAgent NVARCHAR(500)) " &
            "END"
        ExecuteNonQuery(createVoterSessions)

        ' Migration 8: Create SystemSettings table
        Dim createSettings As String =
            "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'SystemSettings') " &
            "BEGIN " &
            "CREATE TABLE SystemSettings (SettingKey NVARCHAR(50) PRIMARY KEY, SettingValue NVARCHAR(MAX)) " &
            "INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES ('SmtpHost', 'smtp.gmail.com') " &
            "INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES ('SmtpPort', '587') " &
            "INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES ('SmtpUser', 'your-email@gmail.com') " &
            "INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES ('SmtpPass', 'your-app-password') " &
            "END"
        ExecuteNonQuery(createSettings)

        ' Migration 9: Create Positions table
        Dim createPositions As String =
            "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Positions') " &
            "BEGIN " &
            "CREATE TABLE Positions (" &
            "PositionID INT PRIMARY KEY IDENTITY(1,1), " &
            "PositionName NVARCHAR(100) NOT NULL, " &
            "ElectionID INT NOT NULL, " &
            "MaxCandidates INT DEFAULT 1, " &
            "DisplayOrder INT DEFAULT 0) " &
            "END"
        ExecuteNonQuery(createPositions)

        ' Migration 10: Create Candidates table
        Dim createCandidates As String =
            "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Candidates') " &
            "BEGIN " &
            "CREATE TABLE Candidates (" &
            "CandidateID INT PRIMARY KEY IDENTITY(1,1), " &
            "FullName NVARCHAR(100) NOT NULL, " &
            "PositionID INT NOT NULL, " &
            "Grade NVARCHAR(20), " &
            "Section NVARCHAR(20), " &
            "Platform NVARCHAR(MAX), " &
            "PartyList NVARCHAR(100) DEFAULT 'Independent', " &
            "PhotoPath NVARCHAR(500), " &
            "IsActive BIT DEFAULT 1) " &
            "END"
        ExecuteNonQuery(createCandidates)
    End Sub

    Public Function GetSetting(key As String, defaultValue As String) As String
        Try
            Dim result = ExecuteScalar("SELECT SettingValue FROM SystemSettings WHERE SettingKey=@key", New Dictionary(Of String, Object) From {{"@key", key}})
            Return If(result IsNot Nothing, result.ToString(), defaultValue)
        Catch
            Return defaultValue
        End Try
    End Function

    Public Sub SaveSetting(key As String, value As String)
        Dim query = "IF EXISTS(SELECT 1 FROM SystemSettings WHERE SettingKey=@key) " &
                    "UPDATE SystemSettings SET SettingValue=@val WHERE SettingKey=@key " &
                    "ELSE INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES (@key, @val)"
        ExecuteNonQuery(query, New Dictionary(Of String, Object) From {{"@key", key}, {"@val", value}})
    End Sub

    Private Function HashPasswordSHA256(input As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input))
            Dim sb As New StringBuilder()
            For Each b As Byte In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Public Function ExecuteQuery(query As String, Optional params As Dictionary(Of String, Object) = Nothing) As DataTable
        Dim dt As New DataTable()
        Try
            Using conn = GetConnection()
                conn.Open()
                Using cmd As New SqlCommand(query, conn)
                    If params IsNot Nothing Then
                        For Each param As KeyValuePair(Of String, Object) In params
                            cmd.Parameters.AddWithValue(param.Key, If(param.Value, DBNull.Value))
                        Next
                    End If
                    Using adapter As New SqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Dim errorMsg As String = "Database Error: " & ex.Message
            If ex.InnerException IsNot Nothing Then
                errorMsg &= vbCrLf & "Inner Error: " & ex.InnerException.Message
            End If
            MsgBox(errorMsg, MsgBoxStyle.Critical)
        End Try
        Return dt
    End Function

    Public Function ExecuteNonQuery(query As String, Optional params As Dictionary(Of String, Object) = Nothing) As Integer
        Dim rowsAffected As Integer = 0
        Try
            Using conn = GetConnection()
                conn.Open()
                Using cmd As New SqlCommand(query, conn)
                    If params IsNot Nothing Then
                        For Each param As KeyValuePair(Of String, Object) In params
                            cmd.Parameters.AddWithValue(param.Key, If(param.Value, DBNull.Value))
                        Next
                    End If
                    rowsAffected = cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Database Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
        Return rowsAffected
    End Function

    Public Function ExecuteScalar(query As String, Optional params As Dictionary(Of String, Object) = Nothing) As Object
        Dim result As Object = Nothing
        Try
            Using conn = GetConnection()
                conn.Open()
                Using cmd As New SqlCommand(query, conn)
                    If params IsNot Nothing Then
                        For Each param As KeyValuePair(Of String, Object) In params
                            cmd.Parameters.AddWithValue(param.Key, If(param.Value, DBNull.Value))
                        Next
                    End If
                    result = cmd.ExecuteScalar()
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Database Error: " & ex.Message, MsgBoxStyle.Critical)
        End Try
        Return result
    End Function

    Public Sub LogAudit(action As String, details As String)
        Try
            Dim query As String = "INSERT INTO AuditLog (UserID, Action, Details, IPAddress, ComputerName) VALUES (@uid, @act, @det, @ip, @comp)"
            Dim params As New Dictionary(Of String, Object) From {
                {"@uid", SessionModule.CurrentUserID},
                {"@act", action},
                {"@det", details},
                {"@ip", GetLocalIPAddress()},
                {"@comp", Environment.MachineName}
            }
            ExecuteNonQuery(query, params)
        Catch ex As Exception
            ' Silent fail for audit logging to not interrupt main flow
            Debug.WriteLine("Audit Log Error: " & ex.Message)
        End Try
    End Sub

    Private Function GetLocalIPAddress() As String
        Try
            Dim host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName())
            For Each ip As System.Net.IPAddress In host.AddressList
                If ip.AddressFamily = System.Net.Sockets.AddressFamily.InterNetwork Then
                    Return ip.ToString()
                End If
            Next
        Catch
            ' Silent catch — return loopback if anything fails
        End Try
        Return "127.0.0.1"
    End Function
End Module
