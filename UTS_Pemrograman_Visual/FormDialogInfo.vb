Public Class FormDialogInfo

    Public Sub SetInfo(ByVal pesan As String)
        lblInfoDetail.Text = "Studi Kasus: Network Specialist" & vbCrLf & vbCrLf & pesan
    End Sub

    Private Sub btnTutupDialog_Click(sender As Object, e As EventArgs) Handles btnTutupDialog.Click
        Me.Close()
    End Sub

End Class
