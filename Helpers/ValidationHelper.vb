Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions

Public Class ValidationHelper
    Public Shared Function HashPassword(input As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input))
            Dim sb As New StringBuilder()
            For Each b As Byte In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Public Shared Function IsEmailValid(email As String) As Boolean
        Return Regex.IsMatch(email, "^[^@\s]+@[^@\s]+\.[^@\s]+$")
    End Function

    Public Shared Function IsRequired(text As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(text)
    End Function
End Class
