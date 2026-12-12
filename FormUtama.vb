Imports MySql.Data.MySqlClient

Public Class FormUtama
    ' Fungsi untuk menghitung jumlah data dari database ke 4 kartu Dashboard
    Private Sub LoadStatistik()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Using cmdSiswa As New MySqlCommand("SELECT COUNT(*) FROM siswa", conn)
                    lblAngkaSiswa.Text = cmdSiswa.ExecuteScalar().ToString()
                End Using

                Using cmdPengajar As New MySqlCommand("SELECT COUNT(*) FROM pengajar", conn)
                    lblTotalPengajar.Text = cmdPengajar.ExecuteScalar().ToString()
                End Using

                Using cmdKursus As New MySqlCommand("SELECT COUNT(*) FROM kursus", conn)
                    lblTotalKursus.Text = cmdKursus.ExecuteScalar().ToString()
                End Using

                Using cmdJadwal As New MySqlCommand("SELECT COUNT(*) FROM jadwal", conn)
                    lblTotalJadwal.Text = cmdJadwal.ExecuteScalar().ToString()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat statistik dashboard: " & ex.Message)
        End Try
    End Sub

    ' Fungsi untuk membuka form menu di dalam area kanan (PanelContent)
    Private Sub BukaForm(frm As Form)
        For Each ctrl As Control In PanelContent.Controls
            If TypeOf ctrl Is Form Then
                ctrl.Dispose()
            Else
                ctrl.Visible = False
            End If
        Next

        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill
        PanelContent.Controls.Add(frm)
        frm.Show()
    End Sub

    Private Sub FormUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        LoadStatistik()
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        For i As Integer = PanelContent.Controls.Count - 1 To 0 Step -1
            Dim ctrl As Control = PanelContent.Controls(i)
            If TypeOf ctrl Is Form Then
                PanelContent.Controls.RemoveAt(i)
                ctrl.Dispose()
            Else
                ctrl.Visible = True
            End If
        Next
        LoadStatistik()
    End Sub

    Private Sub btnSiswa_Click(sender As Object, e As EventArgs) Handles btnSiswa.Click
        BukaForm(New FormSiswa())
    End Sub

    Private Sub btnPengajar_Click(sender As Object, e As EventArgs) Handles btnPengajar.Click
        BukaForm(New FormPengajar())
    End Sub

    Private Sub btnKursus_Click(sender As Object, e As EventArgs) Handles btnKursus.Click
        BukaForm(New FormKursus())
    End Sub

    Private Sub btnKategori_Click(sender As Object, e As EventArgs) Handles btnKategori.Click
        BukaForm(New FormKategori())
    End Sub

    Private Sub btnJadwal_Click(sender As Object, e As EventArgs) Handles btnJadwal.Click
        BukaForm(New FormJadwal())
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Yakin ingin keluar dari aplikasi?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            FormLogin.Show()
            Me.Close()
        End If
    End Sub

    Private Sub PanelPengajar_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub
End Class
