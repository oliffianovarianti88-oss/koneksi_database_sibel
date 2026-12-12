Imports MySql.Data.MySqlClient

Public Class FormLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            If txtUsername.Text = "" Or txtPassword.Text = "" Then
                MessageBox.Show("Username dan Password harus diisi!")
                Exit Sub
            End If

            Using conn As MySqlConnection = GetConnection()

                conn.Open()

                Dim query As String = "SELECT COUNT(*) FROM login WHERE username = @username AND password = @password"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@username", txtUsername.Text)
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text)

                    Dim hasil As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If hasil > 0 Then
                        MessageBox.Show("Login berhasil!")
                        FormUtama.Show()
                        Me.Hide()
                    Else
                        MessageBox.Show("Username atau Password salah!")
                        txtPassword.Clear()
                        txtPassword.Focus()
                    End If

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        End Try
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class