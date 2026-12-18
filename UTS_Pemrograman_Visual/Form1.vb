Imports System.Net.NetworkInformation
Imports System.Diagnostics

Public Class Form1

    ' 1. TIPE ENUMERATION (Syarat Soal UTS)
    Public Enum KualitasJaringan
        TidakTerkoneksi = 0
        Lambat = 1
        Normal = 2
        Cepat = 3
    End Enum

    ' 2. KONSTANTA (Syarat Soal UTS)
    Private Const UKURAN_FILE_TEST_BYTES As Double = 1048576 ' Simulasi 1 MB (1024 * 1024 bytes)
    Private Const KONVERSI_BIT As Integer = 8
    Private Const KONVERSI_MEGA As Integer = 1000000

    ' 3. VARIABEL (Syarat Soal UTS)
    Private detikTerkoneksi As Integer = 0
    Private progressTest As Integer = 0
    Private sw As New Stopwatch()
    Private statusSaatIni As KualitasJaringan = KualitasJaringan.TidakTerkoneksi

    ' Event saat Form pertama kali dimuat
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "UTS Pemrograman Visual - Network Specialist"
        tmrUptime.Start() ' Mulai timer pengecekan durasi internet
    End Sub

    ' =========================================================================
    ' SKENARIO 2: TAB TEST KECEPATAN
    ' =========================================================================
    Private Sub btnTest_Click(sender As Object, e As EventArgs) Handles btnTest.Click
        ' Munculkan MessageBox konfirmasi Yes/No
        Dim hasilDialog As DialogResult = MessageBox.Show(
            "Apakah anda yakin akan mengecheck?",
            "Konfirmasi Test Kecepatan",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        ' Jika Yes, proses dimulai. Jika No, MessageBox tertutup saja.
        If hasilDialog = DialogResult.Yes Then
            progressTest = 0
            pbSpeed.Value = 0
            lblHasilSpeed.Text = "Kecepatan: Mengukur..."
            lblStatusKualitas.Text = "Status: Sedang menguji koneksi..."
            btnTest.Enabled = False

            sw.Reset()
            sw.Start()
            tmrSpeedTest.Start()
        End If
    End Sub

    Private Sub tmrSpeedTest_Tick(sender As Object, e As EventArgs) Handles tmrSpeedTest.Tick
        progressTest += 10
        If progressTest <= 100 Then
            pbSpeed.Value = progressTest
        End If

        If progressTest >= 100 Then
            tmrSpeedTest.Stop()
            sw.Stop()
            HitungKecepatanInternet()
            btnTest.Enabled = True
        End If
    End Sub

    Private Sub HitungKecepatanInternet()
        ' Cek apakah komputer terkoneksi ke jaringan
        If Not NetworkInterface.GetIsNetworkAvailable() Then
            statusSaatIni = KualitasJaringan.TidakTerkoneksi
            lblHasilSpeed.Text = "Kecepatan: 0.00 Mbps"
            lblStatusKualitas.Text = "Status: " & statusSaatIni.ToString()
            Return
        End If

        ' Melakukan Ping nyata ke DNS Google (8.8.8.8) untuk mendapatkan latency asli
        Dim pingSender As New Ping()
        Dim waktuPingMs As Long = 50
        Try
            Dim reply As PingReply = pingSender.Send("8.8.8.8", 1000)
            If reply.Status = IPStatus.Success Then
                waktuPingMs = If(reply.RoundtripTime > 0, reply.RoundtripTime, 10)
            End If
        Catch ex As Exception
            waktuPingMs = 100
        End Try

        ' 4. OPERATOR ARITMATIKA (Syarat Soal UTS)
        ' Menghitung simulasi waktu unduh berdasarkan latency nyata & menghitung Mbps
        Dim waktuDetik As Double = (waktuPingMs / 1000.0) * 5.0
        Dim totalBit As Double = UKURAN_FILE_TEST_BYTES * KONVERSI_BIT
        Dim kecepatanMbps As Double = (totalBit / waktuDetik) / KONVERSI_MEGA

        ' Penentuan kategori berdasarkan Enumeration
        If kecepatanMbps < 5 Then
            statusSaatIni = KualitasJaringan.Lambat
        ElseIf kecepatanMbps >= 5 And kecepatanMbps <= 20 Then
            statusSaatIni = KualitasJaringan.Normal
        Else
            statusSaatIni = KualitasJaringan.Cepat
        End If

        lblHasilSpeed.Text = "Kecepatan: " & kecepatanMbps.ToString("F2") & " Mbps"
        lblStatusKualitas.Text = "Status Jaringan: " & statusSaatIni.ToString() & " (Ping: " & waktuPingMs & " ms)"
    End Sub

    ' =========================================================================
    ' SKENARIO 3: TAB DURASI KONEKSI INTERNET & RESET PERHITUNGAN
    ' =========================================================================
    Private Sub tmrUptime_Tick(sender As Object, e As EventArgs) Handles tmrUptime.Tick
        ' Cek status koneksi internet secara berkala tiap 1 detik
        If NetworkInterface.GetIsNetworkAvailable() Then
            lblStatusInternet.Text = "Status Koneksi: Terkoneksi ke Internet"
            lblStatusInternet.ForeColor = Color.Green

            ' Operator Aritmatika penambahan detik
            detikTerkoneksi += 1

            ' Konversi detik menjadi format Jam : Menit : Detik
            Dim jam As Integer = detikTerkoneksi \ 3600
            Dim sisaDetik As Integer = detikTerkoneksi Mod 3600
            Dim menit As Integer = sisaDetik \ 60
            Dim detik As Integer = sisaDetik Mod 60

            lblDurasi.Text = String.Format("{0:00}:{1:00}:{2:00}", jam, menit, detik)
        Else
            lblStatusInternet.Text = "Status Koneksi: Terputus"
            lblStatusInternet.ForeColor = Color.Red
        End If
    End Sub

    ' Event saat tulisan "Reset Perhitungan" diklik
    Private Sub lblReset_Click(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblReset.Click
        detikTerkoneksi = 0
        lblDurasi.Text = "00:00:00"
    End Sub

    ' =========================================================================
    ' MENU EVENTS & CUSTOM DIALOG (Syarat Soal UTS)
    ' =========================================================================
    Private Sub mnuDetail_Click(sender As Object, e As EventArgs) Handles mnuDetail.Click
        ' Memanggil Custom Dialog
        Dim frmDialog As New FormDialogInfo()
        frmDialog.SetInfo("Status Terakhir: " & statusSaatIni.ToString() & vbCrLf &
                          "Total Detik Terkoneksi: " & detikTerkoneksi & " detik")
        frmDialog.ShowDialog()
    End Sub

    Private Sub mnuKeluar_Click(sender As Object, e As EventArgs) Handles mnuKeluar.Click
        Application.Exit()
    End Sub

End Class
