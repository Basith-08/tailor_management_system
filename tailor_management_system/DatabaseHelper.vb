Imports System.Data.SQLite

Public Class DatabaseHelper

    Private Shared ReadOnly connectionString As String = "Data Source=Tailor.db; Version=3;"

    Public Shared Function GetConnection() As SQLiteConnection
        Return New SQLiteConnection(connectionString)
    End Function

End Class
