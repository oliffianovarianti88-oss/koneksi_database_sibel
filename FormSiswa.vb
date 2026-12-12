Imports MySql.Data.MySqlClient

Public Class FormSiswa
    Private Sub LoadKursus()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_kursus, nama_kursus FROM kursus ORDER BY nama_kursus ASC"
                Dim dt As New DataTable()
                Using da As New MySqlDataAdapter(query, conn)
                    da.Fill(dt)
                End Using
                cmbKursus.DataSource = dt
                cmbKursus.DisplayMember = "nama_kursus"
                cmbKursus.ValueMember = "id_kursus"
                cmbKursus.SelectedIndex = -1
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar kursus: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT siswa.id_siswa, siswa.nama_siswa, kursus.nama_kursus, kategori.nama_kategori, jadwal.jadwal, kursus.biaya, siswa.jenis_kelamin, siswa.alamat, siswa.no_telepon " &
                      "FROM siswa " &
                      "LEFT JOIN kursus ON siswa.id_kursus = kursus.id_kursus " &
                      "LEFT JOIN kategori ON kursus.id_kategori = kategori.id_kategori " &
                      "LEFT JOIN jadwal ON kursus.id_kursus = jadwal.id_kursus " &
                      "ORDER BY siswa.id_siswa ASC"

                Dim dt As New DataTable()
                Using da As New MySqlDataAdapter(query, conn)
                    da.Fill(dt)
                End Using
                dgvSiswa.DataSource = dt
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data siswa: " & ex.Message)
        End Try
    End Sub

    Private Sub GenerateID()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT id_siswa FROM siswa ORDER BY id_siswa DESC LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    Dim hasil As Object = cmd.ExecuteScalar()
                    If hasil Is Nothing OrElse hasil Is DBNull.Value Then
                        txtID.Text = "S001"
                    Else
                        Dim idTerakhir As String = hasil.ToString()
                        Dim nomor As Integer = Val(idTerakhir.Substring(1)) + 1
                        txtID.Text = "S" & nomor.ToString("000")
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal membuat ID siswa: " & ex.Message)
            txtID.Clear()
        End Try
    End Sub

    Private Sub ResetForm()
        txtID.Clear()
        txtNama.Clear()
        cmbKursus.SelectedIndex = -1
        cmbJK.SelectedIndex = -1
        txtAlamat.Clear()
        txtTelepon.Clear()

        txtID.ReadOnly = False
        GenerateID()
        txtNama.Focus()
    End Sub

    Private Sub FormSiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbJK.Items.Clear()
        cmbJK.Items.Add("Laki-laki")
        cmbJK.Items.Add("Perempuan")
        cmbJK.DropDownStyle = ComboBoxStyle.DropDownList

        cmbKursus.DropDownStyle = ComboBoxStyle.DropDownList

        dgvSiswa.AutoGenerateColumns = False
        dgvSiswa.ReadOnly = True
        dgvSiswa.AllowUserToAddRows = False
        dgvSiswa.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSiswa.MultiSelect = False

        LoadKursus()
        LoadData()
        GenerateID()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtID.Text.Trim() = "" OrElse txtNama.Text.Trim() = "" Then
            MessageBox.Show("ID dan Nama siswa wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If cmbKursus.SelectedIndex = -1 OrElse cmbJK.SelectedIndex = -1 OrElse txtAlamat.Text.Trim() = "" OrElse txtTelepon.Text.Trim() = "" Then
            MessageBox.Show("Semua data siswa termasuk kursus wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "INSERT INTO siswa (id_siswa, nama_siswa, id_kursus, jenis_kelamin, alamat, no_telepon) " &
                                      "VALUES (@id_siswa, @nama_siswa, @id_kursus, @jenis_kelamin, @alamat, @no_telepon)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_siswa", txtID.Text)
                    cmd.Parameters.AddWithValue("@nama_siswa", txtNama.Text)
                    cmd.Parameters.AddWithValue("@id_kursus", cmbKursus.SelectedValue)
                    cmd.Parameters.AddWithValue("@jenis_kelamin", cmbJK.Text)
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text)
                    cmd.Parameters.AddWithValue("@no_telepon", txtTelepon.Text)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Data siswa berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ResetForm()
                LoadData()
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    Private Sub dgvSiswa_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSiswa.CellClick
        If e.RowIndex < 0 Then Return

        txtID.Text = dgvSiswa.Rows(e.RowIndex).Cells(0).Value.ToString()
        txtNama.Text = dgvSiswa.Rows(e.RowIndex).Cells(1).Value.ToString()
        cmbKursus.Text = If(dgvSiswa.Rows(e.RowIndex).Cells(2).Value IsNot Nothing, dgvSiswa.Rows(e.RowIndex).Cells(2).Value.ToString(), "")
        cmbJK.Text = dgvSiswa.Rows(e.RowIndex).Cells(6).Value.ToString()
        txtAlamat.Text = dgvSiswa.Rows(e.RowIndex).Cells(7).Value.ToString()
        txtTelepon.Text = dgvSiswa.Rows(e.RowIndex).Cells(8).Value.ToString()

        txtID.ReadOnly = True
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtID.ReadOnly = False Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "UPDATE siswa SET nama_siswa=@nama_siswa, id_kursus=@id_kursus, jenis_kelamin=@jenis_kelamin, alamat=@alamat, no_telepon=@no_telepon " &
                                      "WHERE id_siswa=@id_siswa"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_siswa", txtID.Text)
                    cmd.Parameters.AddWithValue("@nama_siswa", txtNama.Text)
                    cmd.Parameters.AddWithValue("@id_kursus", cmbKursus.SelectedValue)
                    cmd.Parameters.AddWithValue("@jenis_kelamin", cmbJK.Text)
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text)
                    cmd.Parameters.AddWithValue("@no_telepon", txtTelepon.Text)

                    baris = cmd.ExecuteNonQuery()
                End Using
                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID siswa benar", "Data tidak ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data siswa berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                LoadData()
                ResetForm()
            End Using
        Catch ex As Exception
            MsgBox(ex.ToString())
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If txtID.ReadOnly = False Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus siswa " & txtID.Text & ": " & txtNama.Text & "?" & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
        If jawab <> DialogResult.Yes Then Return
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim baris As Integer
                Dim query As String = "DELETE FROM siswa WHERE id_siswa=@id_siswa"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_siswa", txtID.Text)
                    baris = cmd.ExecuteNonQuery()
                End Using
                If baris > 0 Then
                    MessageBox.Show("Data siswa berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data tidak ditemukan atau sudah dihapus.", "Tidak ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                LoadData()
                ResetForm()
            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
