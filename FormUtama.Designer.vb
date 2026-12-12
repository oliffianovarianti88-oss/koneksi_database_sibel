<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormUtama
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
        Me.PanelSidebar = New System.Windows.Forms.Panel()
        Me.btnJadwal = New System.Windows.Forms.Button()
        Me.btnKategori = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnSiswa = New System.Windows.Forms.Button()
        Me.btnPengajar = New System.Windows.Forms.Button()
        Me.btnKursus = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PanelTopBar = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PanelContent = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblTotalJadwal = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.PanelKursus = New System.Windows.Forms.Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.lblTotalKursus = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.lblTotalPengajar = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.PanelSiswa = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblAngkaSiswa = New System.Windows.Forms.Label()
        Me.lblTotalSiswa = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblDashboard = New System.Windows.Forms.Label()
        Me.PanelSidebar.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.PanelTopBar.SuspendLayout()
        Me.PanelContent.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.PanelKursus.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.PanelSiswa.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelSidebar
        '
        Me.PanelSidebar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.PanelSidebar.Controls.Add(Me.btnJadwal)
        Me.PanelSidebar.Controls.Add(Me.btnKategori)
        Me.PanelSidebar.Controls.Add(Me.Label4)
        Me.PanelSidebar.Controls.Add(Me.btnSiswa)
        Me.PanelSidebar.Controls.Add(Me.btnPengajar)
        Me.PanelSidebar.Controls.Add(Me.btnKursus)
        Me.PanelSidebar.Controls.Add(Me.btnLogout)
        Me.PanelSidebar.Controls.Add(Me.btnDashboard)
        Me.PanelSidebar.Controls.Add(Me.Panel1)
        Me.PanelSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelSidebar.Location = New System.Drawing.Point(0, 0)
        Me.PanelSidebar.Name = "PanelSidebar"
        Me.PanelSidebar.Size = New System.Drawing.Size(300, 1024)
        Me.PanelSidebar.TabIndex = 0
        '
        'btnJadwal
        '
        Me.btnJadwal.FlatAppearance.BorderSize = 0
        Me.btnJadwal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnJadwal.Image = Global.koneksi_database_sibel.My.Resources.Resources.book__1_
        Me.btnJadwal.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnJadwal.Location = New System.Drawing.Point(33, 548)
        Me.btnJadwal.Name = "btnJadwal"
        Me.btnJadwal.Size = New System.Drawing.Size(235, 59)
        Me.btnJadwal.TabIndex = 8
        Me.btnJadwal.Text = "Jadwal"
        Me.btnJadwal.UseVisualStyleBackColor = True
        '
        'btnKategori
        '
        Me.btnKategori.FlatAppearance.BorderSize = 0
        Me.btnKategori.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKategori.Image = Global.koneksi_database_sibel.My.Resources.Resources.book__1_
        Me.btnKategori.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnKategori.Location = New System.Drawing.Point(33, 483)
        Me.btnKategori.Name = "btnKategori"
        Me.btnKategori.Size = New System.Drawing.Size(235, 59)
        Me.btnKategori.TabIndex = 7
        Me.btnKategori.Text = "Kategori"
        Me.btnKategori.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(37, 96)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 29)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "MENU"
        '
        'btnSiswa
        '
        Me.btnSiswa.FlatAppearance.BorderSize = 0
        Me.btnSiswa.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSiswa.Image = Global.koneksi_database_sibel.My.Resources.Resources.people
        Me.btnSiswa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSiswa.Location = New System.Drawing.Point(33, 237)
        Me.btnSiswa.Name = "btnSiswa"
        Me.btnSiswa.Size = New System.Drawing.Size(235, 51)
        Me.btnSiswa.TabIndex = 5
        Me.btnSiswa.Text = "Siswa"
        Me.btnSiswa.UseVisualStyleBackColor = True
        '
        'btnPengajar
        '
        Me.btnPengajar.FlatAppearance.BorderSize = 0
        Me.btnPengajar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPengajar.Image = Global.koneksi_database_sibel.My.Resources.Resources.education
        Me.btnPengajar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPengajar.Location = New System.Drawing.Point(33, 321)
        Me.btnPengajar.Name = "btnPengajar"
        Me.btnPengajar.Size = New System.Drawing.Size(235, 55)
        Me.btnPengajar.TabIndex = 4
        Me.btnPengajar.Text = "Pengajar"
        Me.btnPengajar.UseVisualStyleBackColor = True
        '
        'btnKursus
        '
        Me.btnKursus.FlatAppearance.BorderSize = 0
        Me.btnKursus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKursus.Image = Global.koneksi_database_sibel.My.Resources.Resources.book__1_
        Me.btnKursus.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnKursus.Location = New System.Drawing.Point(33, 400)
        Me.btnKursus.Name = "btnKursus"
        Me.btnKursus.Size = New System.Drawing.Size(235, 59)
        Me.btnKursus.TabIndex = 3
        Me.btnKursus.Text = "Kursus"
        Me.btnKursus.UseVisualStyleBackColor = True
        '
        'btnLogout
        '
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Image = Global.koneksi_database_sibel.My.Resources.Resources.logout1
        Me.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogout.Location = New System.Drawing.Point(33, 629)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(235, 60)
        Me.btnLogout.TabIndex = 2
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = True
        '
        'btnDashboard
        '
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.Image = Global.koneksi_database_sibel.My.Resources.Resources.dashboard
        Me.btnDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDashboard.Location = New System.Drawing.Point(33, 159)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Size = New System.Drawing.Size(235, 52)
        Me.btnDashboard.TabIndex = 1
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(300, 75)
        Me.Panel1.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(123, 41)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 20)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Library Bimbel"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(132, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(99, 32)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "SIBEL"
        '
        'PanelTopBar
        '
        Me.PanelTopBar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.PanelTopBar.Controls.Add(Me.Label1)
        Me.PanelTopBar.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelTopBar.Location = New System.Drawing.Point(300, 0)
        Me.PanelTopBar.Name = "PanelTopBar"
        Me.PanelTopBar.Size = New System.Drawing.Size(1598, 75)
        Me.PanelTopBar.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(439, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(498, 32)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Sistem Informasi Bimbingan Belajar"
        '
        'PanelContent
        '
        Me.PanelContent.BackColor = System.Drawing.Color.White
        Me.PanelContent.Controls.Add(Me.Panel4)
        Me.PanelContent.Controls.Add(Me.Panel3)
        Me.PanelContent.Controls.Add(Me.PanelKursus)
        Me.PanelContent.Controls.Add(Me.Panel2)
        Me.PanelContent.Controls.Add(Me.PanelSiswa)
        Me.PanelContent.Controls.Add(Me.Label5)
        Me.PanelContent.Controls.Add(Me.lblDashboard)
        Me.PanelContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelContent.Location = New System.Drawing.Point(300, 75)
        Me.PanelContent.Name = "PanelContent"
        Me.PanelContent.Size = New System.Drawing.Size(1598, 949)
        Me.PanelContent.TabIndex = 2
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.Label7)
        Me.Panel4.Controls.Add(Me.Label9)
        Me.Panel4.Controls.Add(Me.Label13)
        Me.Panel4.Location = New System.Drawing.Point(458, 554)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(617, 139)
        Me.Panel4.TabIndex = 4
        '
        'Label7
        '
        Me.Label7.Location = New System.Drawing.Point(16, 49)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(493, 69)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "SIBEL merupakan aplikasi pengelolaan data bimbingan belajar yang digunakan untuk " &
    "mengelola data siswa, pengajar, kursus, kategori dan jadwal"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(93, 40)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(0, 29)
        Me.Label9.TabIndex = 1
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(31, 9)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(182, 25)
        Me.Label13.TabIndex = 0
        Me.Label13.Text = "Informasi Aplikasi"
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.lblTotalJadwal)
        Me.Panel3.Controls.Add(Me.Label21)
        Me.Panel3.Controls.Add(Me.Label22)
        Me.Panel3.Controls.Add(Me.Label23)
        Me.Panel3.Location = New System.Drawing.Point(894, 325)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(241, 120)
        Me.Panel3.TabIndex = 3
        '
        'lblTotalJadwal
        '
        Me.lblTotalJadwal.AutoSize = True
        Me.lblTotalJadwal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalJadwal.Location = New System.Drawing.Point(96, 45)
        Me.lblTotalJadwal.Name = "lblTotalJadwal"
        Me.lblTotalJadwal.Size = New System.Drawing.Size(27, 29)
        Me.lblTotalJadwal.TabIndex = 3
        Me.lblTotalJadwal.Text = "0"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(48, 84)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(160, 20)
        Me.Label21.TabIndex = 2
        Me.Label21.Text = "Database Terkoneksi"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(93, 40)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(0, 29)
        Me.Label22.TabIndex = 1
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(28, 9)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(180, 25)
        Me.Label23.TabIndex = 0
        Me.Label23.Text = "TOTAL JADWAL"
        '
        'PanelKursus
        '
        Me.PanelKursus.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.PanelKursus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelKursus.Controls.Add(Me.Label10)
        Me.PanelKursus.Controls.Add(Me.lblTotalKursus)
        Me.PanelKursus.Controls.Add(Me.Label12)
        Me.PanelKursus.Location = New System.Drawing.Point(359, 325)
        Me.PanelKursus.Name = "PanelKursus"
        Me.PanelKursus.Size = New System.Drawing.Size(237, 127)
        Me.PanelKursus.TabIndex = 3
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(35, 84)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(162, 20)
        Me.Label10.TabIndex = 2
        Me.Label10.Text = "Data KursusTerdaftar"
        '
        'lblTotalKursus
        '
        Me.lblTotalKursus.AutoSize = True
        Me.lblTotalKursus.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalKursus.Location = New System.Drawing.Point(93, 40)
        Me.lblTotalKursus.Name = "lblTotalKursus"
        Me.lblTotalKursus.Size = New System.Drawing.Size(27, 29)
        Me.lblTotalKursus.TabIndex = 1
        Me.lblTotalKursus.Text = "0"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(31, 9)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(179, 25)
        Me.Label12.TabIndex = 0
        Me.Label12.Text = "TOTAL KURSUS"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.PaleGreen
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Label8)
        Me.Panel2.Controls.Add(Me.lblTotalPengajar)
        Me.Panel2.Controls.Add(Me.Label19)
        Me.Panel2.Location = New System.Drawing.Point(894, 143)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(241, 131)
        Me.Panel2.TabIndex = 3
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(28, 84)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(180, 20)
        Me.Label8.TabIndex = 2
        Me.Label8.Text = "Data Pengajar Terdaftar"
        '
        'lblTotalPengajar
        '
        Me.lblTotalPengajar.AutoSize = True
        Me.lblTotalPengajar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPengajar.Location = New System.Drawing.Point(93, 40)
        Me.lblTotalPengajar.Name = "lblTotalPengajar"
        Me.lblTotalPengajar.Size = New System.Drawing.Size(27, 29)
        Me.lblTotalPengajar.TabIndex = 1
        Me.lblTotalPengajar.Text = "0"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(14, 9)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(205, 25)
        Me.Label19.TabIndex = 0
        Me.Label19.Text = "TOTAL PENGAJAR"
        '
        'PanelSiswa
        '
        Me.PanelSiswa.BackColor = System.Drawing.Color.SkyBlue
        Me.PanelSiswa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelSiswa.Controls.Add(Me.Label6)
        Me.PanelSiswa.Controls.Add(Me.lblAngkaSiswa)
        Me.PanelSiswa.Controls.Add(Me.lblTotalSiswa)
        Me.PanelSiswa.Location = New System.Drawing.Point(359, 143)
        Me.PanelSiswa.Name = "PanelSiswa"
        Me.PanelSiswa.Size = New System.Drawing.Size(237, 131)
        Me.PanelSiswa.TabIndex = 2
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(34, 84)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(159, 20)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Data Siswa Terdaftar"
        '
        'lblAngkaSiswa
        '
        Me.lblAngkaSiswa.AutoSize = True
        Me.lblAngkaSiswa.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAngkaSiswa.Location = New System.Drawing.Point(93, 40)
        Me.lblAngkaSiswa.Name = "lblAngkaSiswa"
        Me.lblAngkaSiswa.Size = New System.Drawing.Size(27, 29)
        Me.lblAngkaSiswa.TabIndex = 1
        Me.lblAngkaSiswa.Text = "0"
        '
        'lblTotalSiswa
        '
        Me.lblTotalSiswa.AutoSize = True
        Me.lblTotalSiswa.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalSiswa.Location = New System.Drawing.Point(34, 9)
        Me.lblTotalSiswa.Name = "lblTotalSiswa"
        Me.lblTotalSiswa.Size = New System.Drawing.Size(162, 25)
        Me.lblTotalSiswa.TabIndex = 0
        Me.lblTotalSiswa.Text = "TOTAL SISWA"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Gray
        Me.Label5.Location = New System.Drawing.Point(267, 63)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(555, 25)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Selamat datang di Sistem Informasi Bimbingan Belajar (SIBEL)"
        '
        'lblDashboard
        '
        Me.lblDashboard.AutoSize = True
        Me.lblDashboard.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDashboard.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblDashboard.Location = New System.Drawing.Point(265, 15)
        Me.lblDashboard.Name = "lblDashboard"
        Me.lblDashboard.Size = New System.Drawing.Size(184, 37)
        Me.lblDashboard.TabIndex = 0
        Me.lblDashboard.Text = "Dashboard"
        '
        'FormUtama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1898, 1024)
        Me.Controls.Add(Me.PanelContent)
        Me.Controls.Add(Me.PanelTopBar)
        Me.Controls.Add(Me.PanelSidebar)
        Me.Name = "FormUtama"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormUtama"
        Me.PanelSidebar.ResumeLayout(False)
        Me.PanelSidebar.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.PanelTopBar.ResumeLayout(False)
        Me.PanelTopBar.PerformLayout()
        Me.PanelContent.ResumeLayout(False)
        Me.PanelContent.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.PanelKursus.ResumeLayout(False)
        Me.PanelKursus.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.PanelSiswa.ResumeLayout(False)
        Me.PanelSiswa.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents PanelTopBar As Panel
    Friend WithEvents PanelContent As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnSiswa As Button
    Friend WithEvents btnPengajar As Button
    Friend WithEvents btnKursus As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents PanelSiswa As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents lblDashboard As Label
    Friend WithEvents PanelKursus As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents lblTotalKursus As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblAngkaSiswa As Label
    Friend WithEvents lblTotalSiswa As Label
    Friend WithEvents btnJadwal As Button
    Friend WithEvents btnKategori As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblTotalJadwal As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents lblTotalPengajar As Label
    Friend WithEvents Label19 As Label
End Class
