Public Module SessionModule
    Public CurrentUserID As Integer
    Public CurrentUsername As String
    Public CurrentFullName As String
    Public CurrentRole As String  ' "Admin" or "Voter"
    Public CurrentElectionID As Integer
    
    Public Sub ClearSession()
        CurrentUserID = 0
        CurrentUsername = ""
        CurrentFullName = ""
        CurrentRole = ""
        CurrentElectionID = 0
    End Sub
End Module
