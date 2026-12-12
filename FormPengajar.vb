Imports MySql.Data.MySqlClient

Public Class FormPengajar
    Private Sub LoadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_pengajar, nama_pengajar, bidang, no_telepon FROM pengajar ORDER BY id_pengajar ASC"
                Dim dt As New DataTable()
                Using da As New MySqlDataAdapter(query, conn)
                    da.Fill(dt)
                End Using
                dgvPengajar.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data pengajar: " & ex.Message)
        End Try
    End Sub

    Private Sub GenerateID()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT id_pengajar FROM pengajar ORDER BY id_pengajar DESC LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    Dim hasil As Object = cmd.ExecuteScalar()
                    If hasil Is Nothing OrElse hasil Is DBNull.Value Then
                        txtID.Text = "P001"
                    Else
                        Dim idTerakhir As String = hasil.ToString()
                        Dim nomor As Integer = Val(idTerakhir.Substring(1)) + 1
                        txtID.Text = "P" & nomor.ToString("000")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal membuat ID pengajar: " & ex.Message)
            txtID.Clear()
        End Try
    End Sub

    Private Sub ResetForm()
        txtID.Clear()
        txtNama.Clear()
        cmbBidang.SelectedIndex = -1
        txtTelepon.Clear()

        txtID.ReadOnly = False
        GenerateID()
        txtNama.Focus()
    End Sub

    Private Sub FormPengajar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbBidang.Items.Clear()
        cmbBidang.Items.Add("Pemrograman")
        cmbBidang.Items.Add("Desain Grafis")
        cmbBidang.Items.Add("Bahasa Inggris")
        cmbBidang.Items.Add("Jaringan Komputer")
        cmbBidang.Items.Add("Aplikasi Perkantoran")
        cmbBidang.DropDownStyle = ComboBoxStyle.DropDownList

        dgvPengajar.AutoGenerateColumns = False
        dgvPengajar.ReadOnly = True
        dgvPengajar.AllowUserToAddRows = False
        dgvPengajar.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPengajar.MultiSelect = False

        dgvPengajar.Columns("id_pengajar").DataPropertyName = "id_pengajar"
        dgvPengajar.Columns("nama_pengajar").DataPropertyName = "nama_pengajar"
        dgvPengajar.Columns("bidang").DataPropertyName = "bidang"
        dgvPengajar.Columns("no_telepon").DataPropertyName = "no_telepon"

        LoadData()
        GenerateID()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtID.Text.Trim() = "" OrElse txtNama.Text.Trim() = "" OrElse cmbBidang.SelectedIndex = -1 OrElse txtTelepon.Text.Trim() = "" Then
            MessageBox.Show("Semua data pengajar wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "INSERT INTO pengajar (id_pengajar, nama_pengajar, bidang, no_telepon) " &
                                      "VALUES (@id_pengajar, @nama_pengajar, @bidang, @no_telepon)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_pengajar", txtID.Text)
                    cmd.Parameters.AddWithValue("@nama_pengajar", txtNama.Text)
                    cmd.Parameters.AddWithValue("@bidang", cmbBidang.Text)
                    cmd.Parameters.AddWithValue("@no_telepon", txtTelepon.Text)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Data pengajar berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub dgvPengajar_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPengajar.CellClick
        If e.RowIndex < 0 Then Return
        If dgvPengajar.Rows(e.RowIndex).Cells("id_pengajar").Value Is Nothing Then Return

        txtID.Text = dgvPengajar.Rows(e.RowIndex).Cells("id_pengajar").Value.ToString()
        txtNama.Text = If(dgvPengajar.Rows(e.RowIndex).Cells("nama_pengajar").Value IsNot Nothing, dgvPengajar.Rows(e.RowIndex).Cells("nama_pengajar").Value.ToString(), "")
        cmbBidang.Text = If(dgvPengajar.Rows(e.RowIndex).Cells("bidang").Value IsNot Nothing, dgvPengajar.Rows(e.RowIndex).Cells("bidang").Value.ToString(), "")
        txtTelepon.Text = If(dgvPengajar.Rows(e.RowIndex).Cells("no_telepon").Value IsNot Nothing, dgvPengajar.Rows(e.RowIndex).Cells("no_telepon").Value.ToString(), "")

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
                Dim query As String = "UPDATE pengajar SET nama_pengajar=@nama_pengajar, bidang=@bidang, no_telepon=@no_telepon " &
                                      "WHERE id_pengajar=@id_pengajar"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_pengajar", txtID.Text)
                    cmd.Parameters.AddWithValue("@nama_pengajar", txtNama.Text)
                    cmd.Parameters.AddWithValue("@bidang", cmbBidang.Text)
                    cmd.Parameters.AddWithValue("@no_telepon", txtTelepon.Text)

                    baris = cmd.ExecuteNonQuery()
                End Using
                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID pengajar benar", "Data tidak ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data pengajar berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        If MessageBox.Show("Yakin ingin menghapus data pengajar ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using conn As MySqlConnection = GetConnection()
                    conn.Open()
                    Dim query As String = "DELETE FROM pengajar WHERE id_pengajar=@id_pengajar"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id_pengajar", txtID.Text)
                        cmd.ExecuteNonQuery()
                    End Using
                    MessageBox.Show("Data pengajar berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
