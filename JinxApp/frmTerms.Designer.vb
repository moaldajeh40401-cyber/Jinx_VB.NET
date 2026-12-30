<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmTerms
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTerms))
        Me.lblTitleTerms = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.lblSubTitle = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Separator1 = New Guna.UI2.WinForms.Guna2Separator()
        Me.sepHeader = New Guna.UI2.WinForms.Guna2Separator()
        Me.rtbTerms = New System.Windows.Forms.RichTextBox()
        Me.btnClose = New Guna.UI2.WinForms.Guna2Button()
        Me.SuspendLayout()
        '
        'lblTitleTerms
        '
        Me.lblTitleTerms.BackColor = System.Drawing.Color.Transparent
        Me.lblTitleTerms.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitleTerms.ForeColor = System.Drawing.SystemColors.Window
        Me.lblTitleTerms.Location = New System.Drawing.Point(40, 30)
        Me.lblTitleTerms.Name = "lblTitleTerms"
        Me.lblTitleTerms.Size = New System.Drawing.Size(199, 47)
        Me.lblTitleTerms.TabIndex = 0
        Me.lblTitleTerms.Text = "Terms of Use"
        '
        'lblSubTitle
        '
        Me.lblSubTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblSubTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(165, Byte), Integer), CType(CType(177, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.lblSubTitle.Location = New System.Drawing.Point(42, 76)
        Me.lblSubTitle.Name = "lblSubTitle"
        Me.lblSubTitle.Size = New System.Drawing.Size(287, 17)
        Me.lblSubTitle.TabIndex = 1
        Me.lblSubTitle.Text = "Please review the terms and conditions for using JINX."
        '
        'Guna2Separator1
        '
        Me.Guna2Separator1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2Separator1.Name = "Guna2Separator1"
        Me.Guna2Separator1.Size = New System.Drawing.Size(200, 10)
        Me.Guna2Separator1.TabIndex = 10
        '
        'sepHeader
        '
        Me.sepHeader.Location = New System.Drawing.Point(40, 112)
        Me.sepHeader.Name = "sepHeader"
        Me.sepHeader.Size = New System.Drawing.Size(820, 2)
        Me.sepHeader.TabIndex = 11
        '
        'rtbTerms
        '
        Me.rtbTerms.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.rtbTerms.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rtbTerms.ForeColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(206, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.rtbTerms.Location = New System.Drawing.Point(40, 132)
        Me.rtbTerms.Name = "rtbTerms"
        Me.rtbTerms.ReadOnly = True
        Me.rtbTerms.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.rtbTerms.Size = New System.Drawing.Size(820, 445)
        Me.rtbTerms.TabIndex = 12
        Me.rtbTerms.Text = resources.GetString("rtbTerms.Text")
        '
        'btnClose
        '
        Me.btnClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(299, 628)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(280, 40)
        Me.btnClose.TabIndex = 14
        Me.btnClose.Text = "Back to Register"
        '
        'FrmTerms
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(900, 720)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.rtbTerms)
        Me.Controls.Add(Me.sepHeader)
        Me.Controls.Add(Me.Guna2Separator1)
        Me.Controls.Add(Me.lblSubTitle)
        Me.Controls.Add(Me.lblTitleTerms)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Location = New System.Drawing.Point(40, 30)
        Me.Name = "FrmTerms"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Terms"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitleTerms As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents lblSubTitle As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2Separator1 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents sepHeader As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents rtbTerms As RichTextBox
    Friend WithEvents btnClose As Guna.UI2.WinForms.Guna2Button
End Class
