<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrivacy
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPrivacy))
        Me.lblTitle = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.lblSubTitle = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.sepHeader = New Guna.UI2.WinForms.Guna2Separator()
        Me.rtbPrivacy = New System.Windows.Forms.RichTextBox()
        Me.lblBack = New Guna.UI2.WinForms.Guna2Button()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.SystemColors.Window
        Me.lblTitle.Location = New System.Drawing.Point(40, 30)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(210, 47)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Privacy Policy"
        '
        'lblSubTitle
        '
        Me.lblSubTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblSubTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(165, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.lblSubTitle.Location = New System.Drawing.Point(42, 76)
        Me.lblSubTitle.Name = "lblSubTitle"
        Me.lblSubTitle.Size = New System.Drawing.Size(329, 17)
        Me.lblSubTitle.TabIndex = 1
        Me.lblSubTitle.Text = "Learn how JINX collects, uses, and manages your information."
        '
        'sepHeader
        '
        Me.sepHeader.Location = New System.Drawing.Point(40, 112)
        Me.sepHeader.Name = "sepHeader"
        Me.sepHeader.Size = New System.Drawing.Size(820, 2)
        Me.sepHeader.TabIndex = 2
        '
        'rtbPrivacy
        '
        Me.rtbPrivacy.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rtbPrivacy.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.rtbPrivacy.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rtbPrivacy.ForeColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(206, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.rtbPrivacy.Location = New System.Drawing.Point(40, 132)
        Me.rtbPrivacy.Name = "rtbPrivacy"
        Me.rtbPrivacy.ReadOnly = True
        Me.rtbPrivacy.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.rtbPrivacy.Size = New System.Drawing.Size(820, 495)
        Me.rtbPrivacy.TabIndex = 3
        Me.rtbPrivacy.Text = resources.GetString("rtbPrivacy.Text")
        '
        'lblBack
        '
        Me.lblBack.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.lblBack.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.lblBack.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.lblBack.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.lblBack.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBack.ForeColor = System.Drawing.Color.White
        Me.lblBack.Location = New System.Drawing.Point(374, 633)
        Me.lblBack.Name = "lblBack"
        Me.lblBack.Size = New System.Drawing.Size(242, 45)
        Me.lblBack.TabIndex = 4
        Me.lblBack.Text = "back"
        '
        'frmPrivacy
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(884, 681)
        Me.Controls.Add(Me.lblBack)
        Me.Controls.Add(Me.rtbPrivacy)
        Me.Controls.Add(Me.sepHeader)
        Me.Controls.Add(Me.lblSubTitle)
        Me.Controls.Add(Me.lblTitle)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPrivacy"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "" & Global.Microsoft.VisualBasic.ChrW(9) & "JINX - Privacy Policy"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents lblSubTitle As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents sepHeader As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents rtbPrivacy As RichTextBox
    Friend WithEvents lblBack As Guna.UI2.WinForms.Guna2Button
End Class
