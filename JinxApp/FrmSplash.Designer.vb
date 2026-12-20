<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSplash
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
        Me.components = New System.ComponentModel.Container()
        Me.pnlLogo = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblLogo = New System.Windows.Forms.Label()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.lblTag = New System.Windows.Forms.Label()
        Me.pbLoading = New Guna.UI2.WinForms.Guna2ProgressBar()
        Me.lblLoading = New System.Windows.Forms.Label()
        Me.tmrSplash = New System.Windows.Forms.Timer(Me.components)
        Me.pnlLogo.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlLogo
        '
        Me.pnlLogo.BackColor = System.Drawing.Color.Transparent
        Me.pnlLogo.BorderRadius = 16
        Me.pnlLogo.Controls.Add(Me.lblLogo)
        Me.pnlLogo.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.pnlLogo.Location = New System.Drawing.Point(353, 74)
        Me.pnlLogo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlLogo.Name = "pnlLogo"
        Me.pnlLogo.Size = New System.Drawing.Size(93, 86)
        Me.pnlLogo.TabIndex = 0
        '
        'lblLogo
        '
        Me.lblLogo.BackColor = System.Drawing.Color.Transparent
        Me.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLogo.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLogo.ForeColor = System.Drawing.Color.White
        Me.lblLogo.Location = New System.Drawing.Point(0, 0)
        Me.lblLogo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLogo.Name = "lblLogo"
        Me.lblLogo.Size = New System.Drawing.Size(93, 86)
        Me.lblLogo.TabIndex = 0
        Me.lblLogo.Text = "J"
        Me.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblBrand
        '
        Me.lblBrand.BackColor = System.Drawing.Color.Transparent
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBrand.ForeColor = System.Drawing.Color.White
        Me.lblBrand.Location = New System.Drawing.Point(0, 172)
        Me.lblBrand.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(800, 62)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "Jinx"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTag
        '
        Me.lblTag.BackColor = System.Drawing.Color.Transparent
        Me.lblTag.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTag.ForeColor = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.lblTag.Location = New System.Drawing.Point(0, 236)
        Me.lblTag.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTag.Name = "lblTag"
        Me.lblTag.Size = New System.Drawing.Size(800, 27)
        Me.lblTag.TabIndex = 2
        Me.lblTag.Text = "Track bugs. Ship faster."
        Me.lblTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pbLoading
        '
        Me.pbLoading.BorderRadius = 3
        Me.pbLoading.FillColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.pbLoading.Location = New System.Drawing.Point(133, 322)
        Me.pbLoading.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pbLoading.Name = "pbLoading"
        Me.pbLoading.ProgressColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pbLoading.ProgressColor2 = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.pbLoading.Size = New System.Drawing.Size(533, 7)
        Me.pbLoading.TabIndex = 3
        Me.pbLoading.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        '
        'lblLoading
        '
        Me.lblLoading.BackColor = System.Drawing.Color.Transparent
        Me.lblLoading.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLoading.ForeColor = System.Drawing.Color.FromArgb(CType(CType(133, Byte), Integer), CType(CType(144, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.lblLoading.Location = New System.Drawing.Point(0, 342)
        Me.lblLoading.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLoading.Name = "lblLoading"
        Me.lblLoading.Size = New System.Drawing.Size(800, 25)
        Me.lblLoading.TabIndex = 4
        Me.lblLoading.Text = "Loading..."
        Me.lblLoading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'tmrSplash
        '
        Me.tmrSplash.Interval = 30
        '
        'FrmSplash
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(794, 431)
        Me.Controls.Add(Me.lblLoading)
        Me.Controls.Add(Me.pbLoading)
        Me.Controls.Add(Me.lblTag)
        Me.Controls.Add(Me.lblBrand)
        Me.Controls.Add(Me.pnlLogo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "FrmSplash"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Jinx"
        Me.pnlLogo.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlLogo As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblLogo As System.Windows.Forms.Label
    Friend WithEvents lblBrand As System.Windows.Forms.Label
    Friend WithEvents lblTag As System.Windows.Forms.Label
    Friend WithEvents pbLoading As Guna.UI2.WinForms.Guna2ProgressBar
    Friend WithEvents lblLoading As System.Windows.Forms.Label
    Friend WithEvents tmrSplash As System.Windows.Forms.Timer
End Class
