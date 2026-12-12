Imports MySql.Data.MySqlClient

Public Class FormKategori
    Private Sub LoadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT kategori.id_kategori, kategori.nama_kategori, COUNT(kursus.id_kursus) AS jumlah_kursus " &
                                      "FROM kategori " &
                                      "LEFT JOIN kursus ON kategori.id_kategori = kursus.id_kategori " &
                                      "GROUP BY kategori.id_kategori, kategori.nama_kategori " &
                                      "ORDER BY kategori.id_kategori ASC"
                Dim dt As New DataTable()
                Using da As New MySqlDataAdapter(query, conn)
                    da.Fill(dt)
                End Using
                dgvKategori.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data kategori: " & ex.Message)
        End Try
    End Sub

    Private Sub GenerateID()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT id_kategori FROM kategori ORDER BY id_kategori DESC LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    Dim hasil As Object = cmd.ExecuteScalar()
                    If hasil Is Nothing OrElse hasil Is DBNull.Value Then
                        txtID.Text = "KAT001"
                    Else
                        Dim idTerakhir As String = hasil.ToString()
                        Dim nomor As Integer = Val(idTerakhir.Substring(3)) + 1
                        txtID.Text = "KAT" & nomor.ToString("000")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal membuat ID kategori: " & ex.Message)
            txtID.Clear()
        End Try
    End Sub

    Private Sub ResetForm()
        txtID.Clear()
        txtNama.Clear()

        txtID.ReadOnly = False
        GenerateID()
        txtNama.Focus()
    End Sub

    Private Sub FormKategori_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvKategori.AutoGenerateColumns = False
        dgvKategori.ReadOnly = True
        dgvKategori.AllowUserToAddRows = False
        dgvKategori.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvKategori.MultiSelect = False

        dgvKategori.Columns("id_kategori").DataPropertyName = "id_kategori"
        dgvKategori.Columns("nama_kategori").DataPropertyName = "nama_kategori"
        dgvKategori.Columns("jumlah_kursus").DataPropertyName = "jumlah_kursus"

        LoadData()
        GenerateID()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtID.Text.Trim() = "" OrElse txtNama.Text.Trim() = "" Then
            MessageBox.Show("ID dan Nama kategori wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "INSERT INTO kategori (id_kategori, nama_kategori) VALUES (@id_kategori, @nama_kategori)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_kategori", txtID.Text)
                    cmd.Parameters.AddWithValue("@nama_kategori", txtNama.Text)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Data kategori berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub dgvKategori_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKategori.CellClick
        If e.RowIndex < 0 Then Return
        If dgvKategori.Rows(e.RowIndex).Cells("id_kategori").Value Is Nothing Then Return

        txtID.Text = dgvKategori.Rows(e.RowIndex).Cells("id_kategori").Value.ToString()
        txtNama.Text = If(dgvKategori.Rows(e.RowIndex).Cells("nama_kategori").Value IsNot Nothing, dgvKategori.Rows(e.RowIndex).Cells("nama_kategori").Value.ToString(), "")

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
                Dim query As String = "UPDATE kategori SET nama_kategori=@nama_kategori WHERE id_kategori=@id_kategori"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_kategori", txtID.Text)
                    cmd.Parameters.AddWithValue("@nama_kategori", txtNama.Text)

                    baris = cmd.ExecuteNonQuery()
                End Using
                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID kategori benar", "Data tidak ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data kategori berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        If MessageBox.Show("Yakin ingin menghapus data kategori ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using conn As MySqlConnection = GetConnection()
                    conn.Open()
                    Dim query As String = "DELETE FROM kategori WHERE id_kategori=@id_kategori"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id_kategori", txtID.Text)
                        cmd.ExecuteNonQuery()
                    End Using
                    MessageBox.Show("Data kategori berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadData()
                    ResetForm()
                End Using
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadData()
        ResetForm()
    End Sub
End Class
