<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPengajar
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cmbBidang = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtTelepon = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.dgvPengajar = New System.Windows.Forms.DataGridView()
        Me.id_pengajar = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nama_pengajar = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.bidang = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.no_telepon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel1.SuspendLayout()
        CType(Me.dgvPengajar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(30, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(160, 28)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Data Pengajar"
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(165, 22)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(312, 26)
        Me.txtID.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(39, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(93, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "ID Pengajar"
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(165, 86)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(312, 26)
        Me.txtNama.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(39, 86)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(118, 20)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Nama Pengajar"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Panel1.Controls.Add(Me.cmbBidang)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.txtTelepon)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.txtNama)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.txtID)
        Me.Panel1.Location = New System.Drawing.Point(40, 60)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(742, 253)
        Me.Panel1.TabIndex = 1
        '
        'cmbBidang
        '
        Me.cmbBidang.FormattingEnabled = True
        Me.cmbBidang.Location = New System.Drawing.Point(165, 142)
        Me.cmbBidang.Name = "cmbBidang"
        Me.cmbBidang.Size = New System.Drawing.Size(312, 28)
        Me.cmbBidang.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(39, 199)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(90, 20)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "No Telepon"
        '
        'txtTelepon
        '
        Me.txtTelepon.Location = New System.Drawing.Point(165, 196)
        Me.txtTelepon.Name = "txtTelepon"
        Me.txtTelepon.Size = New System.Drawing.Size(312, 26)
        Me.txtTelepon.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(39, 145)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 20)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Bidang"
        '
        'btnSimpan
        '
        Me.btnSimpan.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSimpan.Image = Global.koneksi_database_sibel.My.Resources.Resources.diskette__1_
        Me.btnSimpan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSimpan.Location = New System.Drawing.Point(892, 56)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(218, 49)
        Me.btnSimpan.TabIndex = 2
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnDelete.Image = Global.koneksi_database_sibel.My.Resources.Resources.delete
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(892, 256)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(218, 57)
        Me.btnDelete.TabIndex = 6
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnReset.Image = Global.koneksi_database_sibel.My.Resources.Resources.circular
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.Location = New System.Drawing.Point(892, 187)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(218, 56)
        Me.btnReset.TabIndex = 7
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUpdate.Image = Global.koneksi_database_sibel.My.Resources.Resources.edit__1_
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(892, 119)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(218, 53)
        Me.btnUpdate.TabIndex = 8
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnRefresh.Image = Global.koneksi_database_sibel.My.Resources.Resources.circular
        Me.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(1070, 319)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(218, 52)
        Me.btnRefresh.TabIndex = 9
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(30, 342)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(254, 29)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Daftar Data Pengajar"
        '
        'dgvPengajar
        '
        Me.dgvPengajar.AllowUserToAddRows = False
        Me.dgvPengajar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPengajar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPengajar.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id_pengajar, Me.nama_pengajar, Me.bidang, Me.no_telepon})
        Me.dgvPengajar.Location = New System.Drawing.Point(40, 399)
        Me.dgvPengajar.MultiSelect = False
        Me.dgvPengajar.Name = "dgvPengajar"
        Me.dgvPengajar.ReadOnly = True
        Me.dgvPengajar.RowHeadersVisible = False
        Me.dgvPengajar.RowHeadersWidth = 62
        Me.dgvPengajar.RowTemplate.Height = 28
        Me.dgvPengajar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPengajar.Size = New System.Drawing.Size(1248, 284)
        Me.dgvPengajar.TabIndex = 11
        '
        'id_pengajar
        '
        Me.id_pengajar.DataPropertyName = "id_pengajar"
        Me.id_pengajar.HeaderText = "ID Pengajar"
        Me.id_pengajar.MinimumWidth = 8
        Me.id_pengajar.Name = "id_pengajar"
        Me.id_pengajar.ReadOnly = True
        '
        'nama_pengajar
        '
        Me.nama_pengajar.DataPropertyName = "nama_pengajar"
        Me.nama_pengajar.HeaderText = "Nama Pengajar"
        Me.nama_pengajar.MinimumWidth = 8
        Me.nama_pengajar.Name = "nama_pengajar"
        Me.nama_pengajar.ReadOnly = True
        '
        'bidang
        '
        Me.bidang.DataPropertyName = "bidang"
        Me.bidang.HeaderText = "Bidang"
        Me.bidang.MinimumWidth = 8
        Me.bidang.Name = "bidang"
        Me.bidang.ReadOnly = True
        '
        'no_telepon
        '
        Me.no_telepon.DataPropertyName = "no_telepon"
        Me.no_telepon.HeaderText = "No Telepon"
        Me.no_telepon.MinimumWidth = 8
        Me.no_telepon.Name = "no_telepon"
        Me.no_telepon.ReadOnly = True
        '
        'FormPengajar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1300, 695)
        Me.Controls.Add(Me.dgvPengajar)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormPengajar"
        Me.Text = "FormPengajar"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgvPengajar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents txtTelepon As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents dgvPengajar As DataGridView
    Friend WithEvents id_pengajar As DataGridViewTextBoxColumn
    Friend WithEvents nama_pengajar As DataGridViewTextBoxColumn
    Friend WithEvents bidang As DataGridViewTextBoxColumn
    Friend WithEvents no_telepon As DataGridViewTextBoxColumn
    Friend WithEvents cmbBidang As ComboBox
End Class
