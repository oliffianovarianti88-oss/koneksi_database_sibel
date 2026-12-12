Imports MySql.Data.MySqlClient

Public Class FormKursus
    Private Sub LoadKategori()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_kategori, nama_kategori FROM kategori ORDER BY nama_kategori ASC"
                Dim dt As New DataTable()
                Using da As New MySqlDataAdapter(query, conn)
                    da.Fill(dt)
                End Using
                cmbKategori.DataSource = dt
                cmbKategori.DisplayMember = "nama_kategori"
                cmbKategori.ValueMember = "id_kategori"
                cmbKategori.SelectedIndex = -1
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar kategori: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT kursus.id_kursus, kursus.nama_kursus, kategori.nama_kategori, kursus.biaya " &
                                      "FROM kursus " &
                                      "LEFT JOIN kategori ON kursus.id_kategori = kategori.id_kategori " &
                                      "ORDER BY kursus.id_kursus ASC"
                Dim dt As New DataTable()
                Using da As New MySqlDataAdapter(query, conn)
                    da.Fill(dt)
                End Using

                ' TAMBAHAN UNTUK MENGECEK JUMLAH DATA
                MessageBox.Show("Jumlah data kursus: " & dt.Rows.Count)

                dgvKursus.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data kursus: " & ex.Message)
        End Try
    End Sub

    Private Sub GenerateID()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT id_kursus FROM kursus ORDER BY id_kursus DESC LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    Dim hasil As Object = cmd.ExecuteScalar()
                    If hasil Is Nothing OrElse hasil Is DBNull.Value Then
                        txtID.Text = "K001"
                    Else
                        Dim idTerakhir As String = hasil.ToString()
                        Dim nomor As Integer = Val(idTerakhir.Substring(1)) + 1
                        txtID.Text = "K" & nomor.ToString("000")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal membuat ID kursus: " & ex.Message)
            txtID.Clear()
        End Try
    End Sub

    Private Sub ResetForm()
        txtID.Clear()
        txtNama.Clear()
        cmbKategori.SelectedIndex = -1
        txtBiaya.Clear()

        txtID.ReadOnly = False
        GenerateID()
        txtNama.Focus()
    End Sub
    Private Sub FormKursus_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList

        dgvKursus.AutoGenerateColumns = False
        dgvKursus.ReadOnly = True
        dgvKursus.AllowUserToAddRows = False
        dgvKursus.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvKursus.MultiSelect = False

        dgvKursus.Columns("id_kursus").DataPropertyName = "id_kursus"
        dgvKursus.Columns("nama_kursus").DataPropertyName = "nama_kursus"
        dgvKursus.Columns("nama_kategori").DataPropertyName = "nama_kategori"
        dgvKursus.Columns("biaya").DataPropertyName = "biaya"

        LoadKategori()
        LoadData()
        GenerateID()
    End Sub


    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtID.Text.Trim() = "" OrElse txtNama.Text.Trim() = "" OrElse cmbKategori.SelectedIndex = -1 OrElse txtBiaya.Text.Trim() = "" Then
            MessageBox.Show("Semua data kursus wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "INSERT INTO kursus (id_kursus, nama_kursus, id_kategori, biaya) " &
                                      "VALUES (@id_kursus, @nama_kursus, @id_kategori, @biaya)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_kursus", txtID.Text)
                    cmd.Parameters.AddWithValue("@nama_kursus", txtNama.Text)
                    cmd.Parameters.AddWithValue("@id_kategori", cmbKategori.SelectedValue)
                    cmd.Parameters.AddWithValue("@biaya", Val(txtBiaya.Text))
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Data kursus berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub dgvKursus_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKursus.CellClick
        If e.RowIndex < 0 Then Return
        If dgvKursus.Rows(e.RowIndex).Cells("id_kursus").Value Is Nothing Then Return

        txtID.Text = dgvKursus.Rows(e.RowIndex).Cells("id_kursus").Value.ToString()
        txtNama.Text = If(dgvKursus.Rows(e.RowIndex).Cells("nama_kursus").Value IsNot Nothing, dgvKursus.Rows(e.RowIndex).Cells("nama_kursus").Value.ToString(), "")
        cmbKategori.Text = If(dgvKursus.Rows(e.RowIndex).Cells("nama_kategori").Value IsNot Nothing, dgvKursus.Rows(e.RowIndex).Cells("nama_kategori").Value.ToString(), "")
        txtBiaya.Text = If(dgvKursus.Rows(e.RowIndex).Cells("biaya").Value IsNot Nothing, dgvKursus.Rows(e.RowIndex).Cells("biaya").Value.ToString(), "")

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
                Dim query As String = "UPDATE kursus SET nama_kursus=@nama_kursus, nama_kategori=@nama_kategori, biaya=@biaya " &
                                      "WHERE id_kursus=@id_kursus"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_kursus", txtID.Text)
                    cmd.Parameters.AddWithValue("@nama_kursus", txtNama.Text)
                    cmd.Parameters.AddWithValue("@nama_kategori", cmbKategori.SelectedValue)
                    cmd.Parameters.AddWithValue("@biaya", Val(txtBiaya.Text))

                    baris = cmd.ExecuteNonQuery()
                End Using
                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID kursus benar", "Data tidak ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data kursus berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        If MessageBox.Show("Yakin ingin menghapus data kursus ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using conn As MySqlConnection = GetConnection()
                    conn.Open()
                    Dim query As String = "DELETE FROM kursus WHERE id_kursus=@id_kursus"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id_kursus", txtID.Text)
                        cmd.ExecuteNonQuery()
                    End Using
                    MessageBox.Show("Data kursus berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadData()
                    ResetForm()
                End Using
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadKategori()
        LoadData()
        ResetForm()
    End Sub
End Class