<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormJadwal
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.cmbKursus = New System.Windows.Forms.ComboBox()
        Me.cmbPengajar = New System.Windows.Forms.ComboBox()
        Me.txtJadwal = New System.Windows.Forms.TextBox()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.dgvJadwal = New System.Windows.Forms.DataGridView()
        Me.id_jadwal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nama_kursus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nama_pengajar = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.jadwal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.Panel2.SuspendLayout()
        CType(Me.dgvJadwal, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(40, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(271, 38)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Data Jadwal Kursus"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Panel2.Controls.Add(Me.cmbKursus)
        Me.Panel2.Controls.Add(Me.cmbPengajar)
        Me.Panel2.Controls.Add(Me.txtJadwal)
        Me.Panel2.Controls.Add(Me.txtID)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Location = New System.Drawing.Point(40, 65)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(720, 250)
        Me.Panel2.TabIndex = 17
        '
        'cmbKursus
        '
        Me.cmbKursus.FormattingEnabled = True
        Me.cmbKursus.Location = New System.Drawing.Point(125, 63)
        Me.cmbKursus.Name = "cmbKursus"
        Me.cmbKursus.Size = New System.Drawing.Size(160, 28)
        Me.cmbKursus.TabIndex = 26
        '
        'cmbPengajar
        '
        Me.cmbPengajar.FormattingEnabled = True
        Me.cmbPengajar.Location = New System.Drawing.Point(125, 109)
        Me.cmbPengajar.Name = "cmbPengajar"
        Me.cmbPengajar.Size = New System.Drawing.Size(160, 28)
        Me.cmbPengajar.TabIndex = 25
        '
        'txtJadwal
        '
        Me.txtJadwal.Location = New System.Drawing.Point(125, 149)
        Me.txtJadwal.Name = "txtJadwal"
        Me.txtJadwal.Size = New System.Drawing.Size(460, 26)
        Me.txtJadwal.TabIndex = 24
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(125, 26)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(460, 26)
        Me.txtID.TabIndex = 22
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(14, 143)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 20)
        Me.Label2.TabIndex = 21
        Me.Label2.Text = "Jadwal"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(14, 108)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 20)
        Me.Label3.TabIndex = 20
        Me.Label3.Text = "Pengajar"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(14, 71)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(58, 20)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "Kursus"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(14, 32)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 20)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "ID Jadwal"
        '
        'dgvJadwal
        '
        Me.dgvJadwal.AllowUserToAddRows = False
        Me.dgvJadwal.AllowUserToResizeColumns = False
        Me.dgvJadwal.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvJadwal.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvJadwal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvJadwal.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id_jadwal, Me.nama_kursus, Me.nama_pengajar, Me.jadwal})
        Me.dgvJadwal.Location = New System.Drawing.Point(40, 380)
        Me.dgvJadwal.MultiSelect = False
        Me.dgvJadwal.Name = "dgvJadwal"
        Me.dgvJadwal.ReadOnly = True
        Me.dgvJadwal.RowHeadersVisible = False
        Me.dgvJadwal.RowHeadersWidth = 62
        Me.dgvJadwal.RowTemplate.Height = 28
        Me.dgvJadwal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvJadwal.Size = New System.Drawing.Size(1270, 350)
        Me.dgvJadwal.TabIndex = 18
        '
        'id_jadwal
        '
        Me.id_jadwal.DataPropertyName = "id_jadwal"
        Me.id_jadwal.HeaderText = "ID Jadwal"
        Me.id_jadwal.MinimumWidth = 8
        Me.id_jadwal.Name = "id_jadwal"
        Me.id_jadwal.ReadOnly = True
        '
        'nama_kursus
        '
        Me.nama_kursus.DataPropertyName = "nama_kursus"
        Me.nama_kursus.HeaderText = "Nama Kursus"
        Me.nama_kursus.MinimumWidth = 8
        Me.nama_kursus.Name = "nama_kursus"
        Me.nama_kursus.ReadOnly = True
        '
        'nama_pengajar
        '
        Me.nama_pengajar.DataPropertyName = "nama_pengajar"
        Me.nama_pengajar.HeaderText = "Nama Pengajar"
        Me.nama_pengajar.MinimumWidth = 8
        Me.nama_pengajar.Name = "nama_pengajar"
        Me.nama_pengajar.ReadOnly = True
        '
        'jadwal
        '
        Me.jadwal.DataPropertyName = "jadwal"
        Me.jadwal.HeaderText = "Jadwal"
        Me.jadwal.MinimumWidth = 8
        Me.jadwal.Name = "jadwal"
        Me.jadwal.ReadOnly = True
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnRefresh.Image = Global.koneksi_database_sibel.My.Resources.Resources.circular
        Me.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(1077, 320)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(218, 52)
        Me.btnRefresh.TabIndex = 23
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnUpdate.Image = Global.koneksi_database_sibel.My.Resources.Resources.edit__1_
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(899, 120)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(218, 53)
        Me.btnUpdate.TabIndex = 22
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnReset.Image = Global.koneksi_database_sibel.My.Resources.Resources.circular
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.Location = New System.Drawing.Point(899, 188)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(218, 56)
        Me.btnReset.TabIndex = 21
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnDelete.Image = Global.koneksi_database_sibel.My.Resources.Resources.delete
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(899, 257)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(218, 57)
        Me.btnDelete.TabIndex = 20
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnSimpan
        '
        Me.btnSimpan.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnSimpan.Image = Global.koneksi_database_sibel.My.Resources.Resources.diskette__1_
        Me.btnSimpan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSimpan.Location = New System.Drawing.Point(899, 57)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(218, 49)
        Me.btnSimpan.TabIndex = 19
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'FormJadwal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ClientSize = New System.Drawing.Size(1344, 712)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.dgvJadwal)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormJadwal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormJadwal"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.dgvJadwal, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents cmbPengajar As ComboBox
    Friend WithEvents txtJadwal As TextBox
    Friend WithEvents txtID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbKursus As ComboBox
    Friend WithEvents dgvJadwal As DataGridView
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnSimpan As Button
    Friend WithEvents id_jadwal As DataGridViewTextBoxColumn
    Friend WithEvents nama_kursus As DataGridViewTextBoxColumn
    Friend WithEvents nama_pengajar As DataGridViewTextBoxColumn
    Friend WithEvents jadwal As DataGridViewTextBoxColumn
End Class
