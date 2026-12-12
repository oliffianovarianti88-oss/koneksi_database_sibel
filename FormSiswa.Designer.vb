<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormSiswa
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.gbDataSiswa = New System.Windows.Forms.GroupBox()
        Me.cmbKursus = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtTelepon = New System.Windows.Forms.TextBox()
        Me.txtAlamat = New System.Windows.Forms.TextBox()
        Me.cmbJK = New System.Windows.Forms.ComboBox()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblNama = New System.Windows.Forms.Label()
        Me.lblID = New System.Windows.Forms.Label()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.dgvSiswa = New System.Windows.Forms.DataGridView()
        Me.colID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nama_kursus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nama_kategori = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.jadwal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.biaya = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colJK = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colAlamat = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTelepon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.gbDataSiswa.SuspendLayout()
        CType(Me.dgvSiswa, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gbDataSiswa
        '
        Me.gbDataSiswa.BackColor = System.Drawing.Color.LightBlue
        Me.gbDataSiswa.Controls.Add(Me.cmbKursus)
        Me.gbDataSiswa.Controls.Add(Me.Label2)
        Me.gbDataSiswa.Controls.Add(Me.txtTelepon)
        Me.gbDataSiswa.Controls.Add(Me.txtAlamat)
        Me.gbDataSiswa.Controls.Add(Me.cmbJK)
        Me.gbDataSiswa.Controls.Add(Me.txtNama)
        Me.gbDataSiswa.Controls.Add(Me.txtID)
        Me.gbDataSiswa.Controls.Add(Me.Label5)
        Me.gbDataSiswa.Controls.Add(Me.Label4)
        Me.gbDataSiswa.Controls.Add(Me.Label3)
        Me.gbDataSiswa.Controls.Add(Me.lblNama)
        Me.gbDataSiswa.Controls.Add(Me.lblID)
        Me.gbDataSiswa.Location = New System.Drawing.Point(1, 3)
        Me.gbDataSiswa.Name = "gbDataSiswa"
        Me.gbDataSiswa.Size = New System.Drawing.Size(795, 381)
        Me.gbDataSiswa.TabIndex = 0
        Me.gbDataSiswa.TabStop = False
        Me.gbDataSiswa.Text = "Data Siswa"
        '
        'cmbKursus
        '
        Me.cmbKursus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKursus.FormattingEnabled = True
        Me.cmbKursus.Location = New System.Drawing.Point(213, 317)
        Me.cmbKursus.Name = "cmbKursus"
        Me.cmbKursus.Size = New System.Drawing.Size(373, 28)
        Me.cmbKursus.TabIndex = 11
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(23, 320)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 25)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Kursus"
        '
        'txtTelepon
        '
        Me.txtTelepon.Location = New System.Drawing.Point(213, 262)
        Me.txtTelepon.Name = "txtTelepon"
        Me.txtTelepon.Size = New System.Drawing.Size(373, 26)
        Me.txtTelepon.TabIndex = 9
        '
        'txtAlamat
        '
        Me.txtAlamat.Location = New System.Drawing.Point(213, 213)
        Me.txtAlamat.Multiline = True
        Me.txtAlamat.Name = "txtAlamat"
        Me.txtAlamat.Size = New System.Drawing.Size(373, 26)
        Me.txtAlamat.TabIndex = 8
        '
        'cmbJK
        '
        Me.cmbJK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbJK.FormattingEnabled = True
        Me.cmbJK.Location = New System.Drawing.Point(213, 159)
        Me.cmbJK.Name = "cmbJK"
        Me.cmbJK.Size = New System.Drawing.Size(373, 28)
        Me.cmbJK.TabIndex = 7
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(213, 107)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(373, 26)
        Me.txtNama.TabIndex = 6
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(213, 51)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(373, 26)
        Me.txtID.TabIndex = 5
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(24, 263)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(91, 25)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Telepon"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(24, 214)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 25)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Alamat"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(24, 162)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(148, 25)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Jenis Kelamin"
        '
        'lblNama
        '
        Me.lblNama.AutoSize = True
        Me.lblNama.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNama.Location = New System.Drawing.Point(24, 106)
        Me.lblNama.Name = "lblNama"
        Me.lblNama.Size = New System.Drawing.Size(68, 25)
        Me.lblNama.TabIndex = 1
        Me.lblNama.Text = "Nama"
        '
        'lblID
        '
        Me.lblID.AutoSize = True
        Me.lblID.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblID.Location = New System.Drawing.Point(24, 52)
        Me.lblID.Name = "lblID"
        Me.lblID.Size = New System.Drawing.Size(103, 25)
        Me.lblID.TabIndex = 0
        Me.lblID.Text = "ID_Siswa"
        '
        'btnDelete
        '
        Me.btnDelete.Image = Global.koneksi_database_sibel.My.Resources.Resources.delete
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(941, 234)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(218, 57)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnReset
        '
        Me.btnReset.Image = Global.koneksi_database_sibel.My.Resources.Resources.circular
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.Location = New System.Drawing.Point(941, 165)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(218, 56)
        Me.btnReset.TabIndex = 3
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = True
        '
        'btnRefresh
        '
        Me.btnRefresh.Image = Global.koneksi_database_sibel.My.Resources.Resources.circular
        Me.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(941, 311)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(218, 52)
        Me.btnRefresh.TabIndex = 5
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'dgvSiswa
        '
        Me.dgvSiswa.AllowUserToAddRows = False
        Me.dgvSiswa.AllowUserToDeleteRows = False
        Me.dgvSiswa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvSiswa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSiswa.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colID, Me.colNama, Me.nama_kursus, Me.nama_kategori, Me.jadwal, Me.biaya, Me.colJK, Me.colAlamat, Me.colTelepon})
        Me.dgvSiswa.Location = New System.Drawing.Point(1, 441)
        Me.dgvSiswa.MultiSelect = False
        Me.dgvSiswa.Name = "dgvSiswa"
        Me.dgvSiswa.RowHeadersVisible = False
        Me.dgvSiswa.RowHeadersWidth = 62
        Me.dgvSiswa.RowTemplate.Height = 28
        Me.dgvSiswa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvSiswa.Size = New System.Drawing.Size(1178, 300)
        Me.dgvSiswa.TabIndex = 6
        '
        'colID
        '
        Me.colID.DataPropertyName = "id_siswa"
        Me.colID.HeaderText = "ID Siswa"
        Me.colID.MinimumWidth = 8
        Me.colID.Name = "colID"
        '
        'colNama
        '
        Me.colNama.DataPropertyName = "nama_siswa"
        Me.colNama.HeaderText = "Nama Siswa"
        Me.colNama.MinimumWidth = 8
        Me.colNama.Name = "colNama"
        '
        'nama_kursus
        '
        Me.nama_kursus.DataPropertyName = "nama_kursus"
        Me.nama_kursus.HeaderText = "Kursus"
        Me.nama_kursus.MinimumWidth = 8
        Me.nama_kursus.Name = "nama_kursus"
        '
        'nama_kategori
        '
        Me.nama_kategori.DataPropertyName = "nama_kategori"
        Me.nama_kategori.HeaderText = "Kategori"
        Me.nama_kategori.MinimumWidth = 8
        Me.nama_kategori.Name = "nama_kategori"
        '
        'jadwal
        '
        Me.jadwal.DataPropertyName = "jadwal"
        Me.jadwal.HeaderText = "Jadwal"
        Me.jadwal.MinimumWidth = 8
        Me.jadwal.Name = "jadwal"
        '
        'biaya
        '
        Me.biaya.DataPropertyName = "biaya"
        Me.biaya.HeaderText = "Biaya"
        Me.biaya.MinimumWidth = 8
        Me.biaya.Name = "biaya"
        '
        'colJK
        '
        Me.colJK.DataPropertyName = "jenis_kelamin"
        Me.colJK.HeaderText = "Jenis Kelamin"
        Me.colJK.MinimumWidth = 8
        Me.colJK.Name = "colJK"
        '
        'colAlamat
        '
        Me.colAlamat.DataPropertyName = "alamat"
        Me.colAlamat.HeaderText = "Alamat"
        Me.colAlamat.MinimumWidth = 8
        Me.colAlamat.Name = "colAlamat"
        '
        'colTelepon
        '
        Me.colTelepon.DataPropertyName = "no_telepon"
        Me.colTelepon.HeaderText = "No Telepon"
        Me.colTelepon.MinimumWidth = 8
        Me.colTelepon.Name = "colTelepon"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(25, 397)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(219, 29)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Daftar Data Siswa"
        '
        'btnUpdate
        '
        Me.btnUpdate.Image = Global.koneksi_database_sibel.My.Resources.Resources.edit__1_
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(941, 97)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(218, 53)
        Me.btnUpdate.TabIndex = 4
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnSimpan
        '
        Me.btnSimpan.Image = Global.koneksi_database_sibel.My.Resources.Resources.diskette__1_
        Me.btnSimpan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSimpan.Location = New System.Drawing.Point(941, 31)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(218, 49)
        Me.btnSimpan.TabIndex = 1
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.UseVisualStyleBackColor = True
        '
        'FormSiswa
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1323, 770)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvSiswa)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.gbDataSiswa)
        Me.Name = "FormSiswa"
        Me.Text = "FormSiswa"
        Me.gbDataSiswa.ResumeLayout(False)
        Me.gbDataSiswa.PerformLayout()
        CType(Me.dgvSiswa, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gbDataSiswa As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents lblID As Label
    Friend WithEvents txtID As TextBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtTelepon As TextBox
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents cmbJK As ComboBox
    Friend WithEvents dgvSiswa As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbKursus As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents colID As DataGridViewTextBoxColumn
    Friend WithEvents colNama As DataGridViewTextBoxColumn
    Friend WithEvents nama_kursus As DataGridViewTextBoxColumn
    Friend WithEvents nama_kategori As DataGridViewTextBoxColumn
    Friend WithEvents jadwal As DataGridViewTextBoxColumn
    Friend WithEvents biaya As DataGridViewTextBoxColumn
    Friend WithEvents colJK As DataGridViewTextBoxColumn
    Friend WithEvents colAlamat As DataGridViewTextBoxColumn
    Friend WithEvents colTelepon As DataGridViewTextBoxColumn
End Class
