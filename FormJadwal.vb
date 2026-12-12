Imports MySql.Data.MySqlClient
Public Class FormJadwal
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

    Private Sub LoadPengajar()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_pengajar, nama_pengajar FROM pengajar ORDER BY nama_pengajar ASC"
                Dim dt As New DataTable()

                Using da As New MySqlDataAdapter(query, conn)
                    da.Fill(dt)
                End Using

                cmbPengajar.DataSource = dt
                cmbPengajar.DisplayMember = "nama_pengajar"
                cmbPengajar.ValueMember = "id_pengajar"
                cmbPengajar.SelectedIndex = -1
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar pengajar: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String =
                    "SELECT jadwal.id_jadwal, kursus.nama_kursus, pengajar.nama_pengajar, jadwal.jadwal " &
                    "FROM jadwal " &
                    "LEFT JOIN kursus ON jadwal.id_kursus = kursus.id_kursus " &
                    "LEFT JOIN pengajar ON jadwal.id_pengajar = pengajar.id_pengajar " &
                    "ORDER BY jadwal.id_jadwal ASC"

                Dim dt As New DataTable()
                Using da As New MySqlDataAdapter(query, conn)
                    da.Fill(dt)
                End Using

                MessageBox.Show("Jumlah data jadwal: " & dt.Rows.Count.ToString())

                dgvJadwal.DataSource = dt
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal menampilkan data jadwal: " & ex.Message)
        End Try
    End Sub
    Private Sub GenerateID()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT id_jadwal FROM jadwal ORDER BY id_jadwal DESC LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    Dim hasil As Object = cmd.ExecuteScalar()
                    If hasil Is Nothing OrElse hasil Is DBNull.Value Then
                        txtID.Text = "J001"
                    Else
                        Dim idTerakhir As String = hasil.ToString()
                        Dim nomor As Integer = Val(idTerakhir.Substring(1)) + 1

                        txtID.Text = "J" & nomor.ToString("000")
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal membuat ID jadwal: " & ex.Message)
            txtID.Clear()
        End Try
    End Sub

    Private Sub ResetForm()
        txtID.Clear()
        cmbKursus.SelectedIndex = -1
        cmbPengajar.SelectedIndex = -1
        txtJadwal.Clear()

        txtID.ReadOnly = False

        GenerateID()
        cmbKursus.Focus()
    End Sub

    Private Sub FormJadwal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbKursus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPengajar.DropDownStyle = ComboBoxStyle.DropDownList

        dgvJadwal.AutoGenerateColumns = True
        dgvJadwal.ReadOnly = True
        dgvJadwal.AllowUserToAddRows = False
        dgvJadwal.AllowUserToDeleteRows = False
        dgvJadwal.AllowUserToResizeRows = False
        dgvJadwal.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvJadwal.MultiSelect = False
        dgvJadwal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvJadwal.RowHeadersVisible = False

        LoadKursus()
        LoadPengajar()
        LoadData()
        GenerateID()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If cmbKursus.SelectedIndex = -1 OrElse
           cmbPengajar.SelectedIndex = -1 OrElse
           txtJadwal.Text.Trim() = "" Then

            MessageBox.Show("Harap lengkapi semua data terlebih dahulu.")
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "INSERT INTO jadwal (id_jadwal, id_kursus, id_pengajar, jadwal) " &
                    "VALUES (@id_jadwal, @id_kursus, @id_pengajar, @jadwal)"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id_jadwal", txtID.Text)
                    cmd.Parameters.AddWithValue("@id_kursus", cmbKursus.SelectedValue)
                    cmd.Parameters.AddWithValue("@id_pengajar", cmbPengajar.SelectedValue)
                    cmd.Parameters.AddWithValue("@jadwal", txtJadwal.Text)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data jadwal berhasil disimpan.")

            LoadData()
            ResetForm()

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message)
        End Try

    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    Private Sub dgvJadwal_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvJadwal.CellClick
        If e.RowIndex < 0 Then Return
        If dgvJadwal.Rows(e.RowIndex).Cells("id_jadwal").Value Is Nothing Then Return

        txtID.Text = dgvJadwal.Rows(e.RowIndex).Cells("id_jadwal").Value.ToString()
        cmbKursus.Text = If(dgvJadwal.Rows(e.RowIndex).Cells("nama_kursus").Value IsNot Nothing,
                            dgvJadwal.Rows(e.RowIndex).Cells("nama_kursus").Value.ToString(), "")
        cmbPengajar.Text = If(dgvJadwal.Rows(e.RowIndex).Cells("nama_pengajar").Value IsNot Nothing,
                              dgvJadwal.Rows(e.RowIndex).Cells("nama_pengajar").Value.ToString(), "")
        txtJadwal.Text = If(dgvJadwal.Rows(e.RowIndex).Cells("jadwal").Value IsNot Nothing,
                            dgvJadwal.Rows(e.RowIndex).Cells("jadwal").Value.ToString(), "")

        txtID.ReadOnly = True

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If txtID.ReadOnly = False Then
            MessageBox.Show("Belum ada data yang dipilih.")
            Return
        End If

        If cmbKursus.SelectedIndex = -1 OrElse
           cmbPengajar.SelectedIndex = -1 OrElse
           txtJadwal.Text.Trim() = "" Then

            MessageBox.Show("Harap lengkapi semua data terlebih dahulu.")
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Dim query As String =
                    "UPDATE jadwal SET id_kursus=@id_kursus, id_pengajar=@id_pengajar, jadwal=@jadwal " &
                    "WHERE id_jadwal=@id_jadwal"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id_jadwal", txtID.Text)
                    cmd.Parameters.AddWithValue("@id_kursus", cmbKursus.SelectedValue)
                    cmd.Parameters.AddWithValue("@id_pengajar", cmbPengajar.SelectedValue)
                    cmd.Parameters.AddWithValue("@jadwal", txtJadwal.Text)

                    Dim baris As Integer = cmd.ExecuteNonQuery()

                    If baris = 0 Then
                        MessageBox.Show("Tidak ada data yang diubah.")
                    Else
                        MessageBox.Show("Data jadwal berhasil diubah.")
                    End If

                End Using
            End Using

            LoadData()
            ResetForm()

        Catch ex As Exception
            MessageBox.Show("Gagal mengubah data: " & ex.Message)
        End Try
    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If txtID.ReadOnly = False Then
            MessageBox.Show("Belum ada data yang dipilih.")
            Return
        End If

        If MessageBox.Show("Yakin ingin menghapus data jadwal ini?",
                           "Konfirmasi",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Question) = DialogResult.Yes Then

            Try
                Using conn As MySqlConnection = GetConnection()
                    conn.Open()

                    Dim query As String = "DELETE FROM jadwal WHERE id_jadwal=@id_jadwal"

                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id_jadwal", txtID.Text)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Data jadwal berhasil dihapus.")

                LoadData()
                ResetForm()

            Catch ex As Exception
                MessageBox.Show("Gagal menghapus data: " & ex.Message)
            End Try
        End If
    End Sub
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadKursus()
        LoadPengajar()
        LoadData()
        ResetForm()
    End Sub
End Class
