<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.mnuFile = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuKeluar = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuInfo = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDetail = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.tabSpeedTest = New System.Windows.Forms.TabPage()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblStatusKualitas = New System.Windows.Forms.Label()
        Me.lblHasilSpeed = New System.Windows.Forms.Label()
        Me.pbSpeed = New System.Windows.Forms.ProgressBar()
        Me.btnTest = New System.Windows.Forms.Button()
        Me.tabUptime = New System.Windows.Forms.TabPage()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblReset = New System.Windows.Forms.LinkLabel()
        Me.lblDurasi = New System.Windows.Forms.Label()
        Me.lblStatusInternet = New System.Windows.Forms.Label()
        Me.tmrSpeedTest = New System.Windows.Forms.Timer(Me.components)
        Me.tmrUptime = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.tabSpeedTest.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.tabUptime.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFile, Me.mnuInfo})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(520, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'mnuFile
        '
        Me.mnuFile.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuKeluar})
        Me.mnuFile.Name = "mnuFile"
        Me.mnuFile.Size = New System.Drawing.Size(37, 20)
        Me.mnuFile.Text = "File"
        '
        'mnuKeluar
        '
        Me.mnuKeluar.Name = "mnuKeluar"
        Me.mnuKeluar.Size = New System.Drawing.Size(180, 22)
        Me.mnuKeluar.Text = "Keluar"
        '
        'mnuInfo
        '
        Me.mnuInfo.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuDetail})
        Me.mnuInfo.Name = "mnuInfo"
        Me.mnuInfo.Size = New System.Drawing.Size(40, 20)
        Me.mnuInfo.Text = "Info"
        '
        'mnuDetail
        '
        Me.mnuDetail.Name = "mnuDetail"
        Me.mnuDetail.Size = New System.Drawing.Size(235, 22)
        Me.mnuDetail.Text = "Detail Koneksi (Custom Dialog)"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.tabSpeedTest)
        Me.TabControl1.Controls.Add(Me.tabUptime)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(0, 24)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(520, 316)
        Me.TabControl1.TabIndex = 1
        '
        'tabSpeedTest
        '
        Me.tabSpeedTest.Controls.Add(Me.GroupBox1)
        Me.tabSpeedTest.Location = New System.Drawing.Point(4, 26)
        Me.tabSpeedTest.Name = "tabSpeedTest"
        Me.tabSpeedTest.Padding = New System.Windows.Forms.Padding(12)
        Me.tabSpeedTest.Size = New System.Drawing.Size(512, 286)
        Me.tabSpeedTest.TabIndex = 0
        Me.tabSpeedTest.Text = "Test Kecepatan"
        Me.tabSpeedTest.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblStatusKualitas)
        Me.GroupBox1.Controls.Add(Me.lblHasilSpeed)
        Me.GroupBox1.Controls.Add(Me.pbSpeed)
        Me.GroupBox1.Controls.Add(Me.btnTest)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(488, 262)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Pengujian Kecepatan Internet"
        '
        'lblStatusKualitas
        '
        Me.lblStatusKualitas.AutoSize = True
        Me.lblStatusKualitas.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatusKualitas.Location = New System.Drawing.Point(24, 195)
        Me.lblStatusKualitas.Name = "lblStatusKualitas"
        Me.lblStatusKualitas.Size = New System.Drawing.Size(175, 19)
        Me.lblStatusKualitas.TabIndex = 3
        Me.lblStatusKualitas.Text = "Status: Menunggu Pengujian"
        '
        'lblHasilSpeed
        '
        Me.lblHasilSpeed.AutoSize = True
        Me.lblHasilSpeed.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHasilSpeed.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.lblHasilSpeed.Location = New System.Drawing.Point(24, 150)
        Me.lblHasilSpeed.Name = "lblHasilSpeed"
        Me.lblHasilSpeed.Size = New System.Drawing.Size(203, 25)
        Me.lblHasilSpeed.TabIndex = 2
        Me.lblHasilSpeed.Text = "Kecepatan: 0.00 Mbps"
        '
        'pbSpeed
        '
        Me.pbSpeed.Location = New System.Drawing.Point(24, 102)
        Me.pbSpeed.Name = "pbSpeed"
        Me.pbSpeed.Size = New System.Drawing.Size(436, 28)
        Me.pbSpeed.TabIndex = 1
        '
        'btnTest
        '
        Me.btnTest.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.btnTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTest.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTest.ForeColor = System.Drawing.Color.White
        Me.btnTest.Location = New System.Drawing.Point(150, 38)
        Me.btnTest.Name = "btnTest"
        Me.btnTest.Size = New System.Drawing.Size(185, 45)
        Me.btnTest.TabIndex = 0
        Me.btnTest.Text = "Test"
        Me.btnTest.UseVisualStyleBackColor = False
        '
        'tabUptime
        '
        Me.tabUptime.Controls.Add(Me.GroupBox2)
        Me.tabUptime.Location = New System.Drawing.Point(4, 26)
        Me.tabUptime.Name = "tabUptime"
        Me.tabUptime.Padding = New System.Windows.Forms.Padding(12)
        Me.tabUptime.Size = New System.Drawing.Size(512, 286)
        Me.tabUptime.TabIndex = 1
        Me.tabUptime.Text = "Berapa Lama Komputer Terkoneksi ke Internet"
        Me.tabUptime.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lblReset)
        Me.GroupBox2.Controls.Add(Me.lblDurasi)
        Me.GroupBox2.Controls.Add(Me.lblStatusInternet)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox2.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(488, 262)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Monitor Durasi Koneksi Internet"
        '
        'lblReset
        '
        Me.lblReset.AutoSize = True
        Me.lblReset.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReset.LinkColor = System.Drawing.Color.RoyalBlue
        Me.lblReset.Location = New System.Drawing.Point(175, 195)
        Me.lblReset.Name = "lblReset"
        Me.lblReset.Size = New System.Drawing.Size(134, 19)
        Me.lblReset.TabIndex = 2
        Me.lblReset.TabStop = True
        Me.lblReset.Text = "Reset Perhitungan"
        '
        'lblDurasi
        '
        Me.lblDurasi.Font = New System.Drawing.Font("Consolas", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDurasi.Location = New System.Drawing.Point(24, 100)
        Me.lblDurasi.Name = "lblDurasi"
        Me.lblDurasi.Size = New System.Drawing.Size(440, 65)
        Me.lblDurasi.TabIndex = 1
        Me.lblDurasi.Text = "00:00:00"
        Me.lblDurasi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblStatusInternet
        '
        Me.lblStatusInternet.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatusInternet.Location = New System.Drawing.Point(24, 48)
        Me.lblStatusInternet.Name = "lblStatusInternet"
        Me.lblStatusInternet.Size = New System.Drawing.Size(440, 28)
        Me.lblStatusInternet.TabIndex = 0
        Me.lblStatusInternet.Text = "Status Koneksi: Memeriksa..."
        Me.lblStatusInternet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'tmrSpeedTest
        '
        '
        'tmrUptime
        '
        Me.tmrUptime.Interval = 1000
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(520, 340)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "UTS Pemrograman Visual - Network Specialist"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.tabSpeedTest.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.tabUptime.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents mnuFile As ToolStripMenuItem
    Friend WithEvents mnuKeluar As ToolStripMenuItem
    Friend WithEvents mnuInfo As ToolStripMenuItem
    Friend WithEvents mnuDetail As ToolStripMenuItem
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents tabSpeedTest As TabPage
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblStatusKualitas As Label
    Friend WithEvents lblHasilSpeed As Label
    Friend WithEvents pbSpeed As ProgressBar
    Friend WithEvents btnTest As Button
    Friend WithEvents tabUptime As TabPage
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblReset As LinkLabel
    Friend WithEvents lblDurasi As Label
    Friend WithEvents lblStatusInternet As Label
    Friend WithEvents tmrSpeedTest As Timer
    Friend WithEvents tmrUptime As Timer
End Class
