Imports System.Configuration
Imports MySql.Data.MySqlClient

Module ConfigDB
    Private ReadOnly Koneksi As String = ConfigurationManager.AppSettings("koneksiDB")

    Public Function GetConnection()
        Return New MySqlConnection(Koneksi)
    End Function

    Public Sub UjiKoneksi()
        Try
            Using db As MySqlConnection = GetConnection()
                db.Open()
                MsgBox("Koneksi MySQL Berhasil..")
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

End Module
