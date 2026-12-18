<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDialogInfo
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
        Me.lblInfoDetail = New System.Windows.Forms.Label()
        Me.btnTutupDialog = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblInfoDetail
        '
        Me.lblInfoDetail.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInfoDetail.Location = New System.Drawing.Point(24, 24)
        Me.lblInfoDetail.Name = "lblInfoDetail"
        Me.lblInfoDetail.Size = New System.Drawing.Size(336, 100)
        Me.lblInfoDetail.TabIndex = 0
        Me.lblInfoDetail.Text = "Informasi Detail Network Specialist"
        '
        'btnTutupDialog
        '
        Me.btnTutupDialog.Location = New System.Drawing.Point(145, 138)
        Me.btnTutupDialog.Name = "btnTutupDialog"
        Me.btnTutupDialog.Size = New System.Drawing.Size(95, 32)
        Me.btnTutupDialog.TabIndex = 1
        Me.btnTutupDialog.Text = "Tutup"
        Me.btnTutupDialog.UseVisualStyleBackColor = True
        '
        'FormDialogInfo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(384, 191)
        Me.Controls.Add(Me.btnTutupDialog)
        Me.Controls.Add(Me.lblInfoDetail)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormDialogInfo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Detail Informasi Koneksi"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblInfoDetail As Label
    Friend WithEvents btnTutupDialog As Button
End Class
