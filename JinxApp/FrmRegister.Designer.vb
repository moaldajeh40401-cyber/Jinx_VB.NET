<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRegister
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
        Me.pnlTitle = New System.Windows.Forms.Panel()
        Me.cbMin = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.cbClose = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.lblBar = New System.Windows.Forms.Label()
        Me.pnlDot = New System.Windows.Forms.Panel()
        Me.pnlRight = New System.Windows.Forms.Panel()
        Me.pnlRegister = New System.Windows.Forms.Panel()
        Me.linkLblPrivacy = New System.Windows.Forms.LinkLabel()
        Me.lblAnd = New System.Windows.Forms.Label()
        Me.linkLblTerms = New System.Windows.Forms.LinkLabel()
        Me.lblAgree = New System.Windows.Forms.Label()
        Me.cbRole = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.txtRegName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblName = New System.Windows.Forms.Label()
        Me.lblLinkToLogin = New System.Windows.Forms.LinkLabel()
        Me.btnCreateAcc = New Guna.UI2.WinForms.Guna2Button()
        Me.checkTerms = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.txtRegEmail = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblPwd = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.lblRegMsg = New System.Windows.Forms.Label()
        Me.lblRegTitle = New System.Windows.Forms.Label()
        Me.pnlLeft = New System.Windows.Forms.Panel()
        Me.pnlCard3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblStat3 = New System.Windows.Forms.Label()
        Me.pnlDot3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblTitle3 = New System.Windows.Forms.Label()
        Me.lblId3 = New System.Windows.Forms.Label()
        Me.pnlCard2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblStat2 = New System.Windows.Forms.Label()
        Me.pnlDot2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblTitle2 = New System.Windows.Forms.Label()
        Me.lblId2 = New System.Windows.Forms.Label()
        Me.pnlCard1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblStat1 = New System.Windows.Forms.Label()
        Me.pnlDot1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblTitle1 = New System.Windows.Forms.Label()
        Me.lblId1 = New System.Windows.Forms.Label()
        Me.lblTag = New System.Windows.Forms.Label()
        Me.lblMotto = New System.Windows.Forms.Label()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.pnlLogo = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblLogo = New System.Windows.Forms.Label()
        Me.crclOuter = New Guna.UI2.WinForms.Guna2Panel()
        Me.crclInner = New Guna.UI2.WinForms.Guna2Panel()
        Me.dcMoveReg = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.txtRegPwd = New Guna.UI2.WinForms.Guna2TextBox()
        Me.pnlTitle.SuspendLayout()
        Me.pnlRight.SuspendLayout()
        Me.pnlRegister.SuspendLayout()
        Me.pnlLeft.SuspendLayout()
        Me.pnlCard3.SuspendLayout()
        Me.pnlCard2.SuspendLayout()
        Me.pnlCard1.SuspendLayout()
        Me.pnlLogo.SuspendLayout()
        Me.crclOuter.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTitle
        '
        Me.pnlTitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.pnlTitle.Controls.Add(Me.cbMin)
        Me.pnlTitle.Controls.Add(Me.cbClose)
        Me.pnlTitle.Controls.Add(Me.lblBar)
        Me.pnlTitle.Controls.Add(Me.pnlDot)
        Me.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTitle.Location = New System.Drawing.Point(0, 0)
        Me.pnlTitle.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlTitle.Name = "pnlTitle"
        Me.pnlTitle.Size = New System.Drawing.Size(1000, 42)
        Me.pnlTitle.TabIndex = 1
        '
        'cbMin
        '
        Me.cbMin.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbMin.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox
        Me.cbMin.FillColor = System.Drawing.Color.Transparent
        Me.cbMin.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.cbMin.IconColor = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.cbMin.Location = New System.Drawing.Point(905, 0)
        Me.cbMin.Margin = New System.Windows.Forms.Padding(4)
        Me.cbMin.Name = "cbMin"
        Me.cbMin.Size = New System.Drawing.Size(49, 42)
        Me.cbMin.TabIndex = 0
        '
        'cbClose
        '
        Me.cbClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbClose.FillColor = System.Drawing.Color.Transparent
        Me.cbClose.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.cbClose.IconColor = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.cbClose.Location = New System.Drawing.Point(951, 0)
        Me.cbClose.Margin = New System.Windows.Forms.Padding(4)
        Me.cbClose.Name = "cbClose"
        Me.cbClose.Size = New System.Drawing.Size(49, 42)
        Me.cbClose.TabIndex = 1
        '
        'lblBar
        '
        Me.lblBar.AutoSize = True
        Me.lblBar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.lblBar.Location = New System.Drawing.Point(35, 9)
        Me.lblBar.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblBar.Name = "lblBar"
        Me.lblBar.Size = New System.Drawing.Size(29, 15)
        Me.lblBar.TabIndex = 0
        Me.lblBar.Text = "Jinx"
        '
        'pnlDot
        '
        Me.pnlDot.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.pnlDot.Location = New System.Drawing.Point(13, 9)
        Me.pnlDot.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlDot.Name = "pnlDot"
        Me.pnlDot.Size = New System.Drawing.Size(14, 16)
        Me.pnlDot.TabIndex = 0
        '
        'pnlRight
        '
        Me.pnlRight.Controls.Add(Me.pnlRegister)
        Me.pnlRight.Location = New System.Drawing.Point(420, 32)
        Me.pnlRight.Name = "pnlRight"
        Me.pnlRight.Size = New System.Drawing.Size(580, 598)
        Me.pnlRight.TabIndex = 2
        '
        'pnlRegister
        '
        Me.pnlRegister.BackColor = System.Drawing.Color.Transparent
        Me.pnlRegister.Controls.Add(Me.linkLblPrivacy)
        Me.pnlRegister.Controls.Add(Me.lblAnd)
        Me.pnlRegister.Controls.Add(Me.linkLblTerms)
        Me.pnlRegister.Controls.Add(Me.lblAgree)
        Me.pnlRegister.Controls.Add(Me.cbRole)
        Me.pnlRegister.Controls.Add(Me.lblRole)
        Me.pnlRegister.Controls.Add(Me.txtRegName)
        Me.pnlRegister.Controls.Add(Me.lblName)
        Me.pnlRegister.Controls.Add(Me.lblLinkToLogin)
        Me.pnlRegister.Controls.Add(Me.btnCreateAcc)
        Me.pnlRegister.Controls.Add(Me.checkTerms)
        Me.pnlRegister.Controls.Add(Me.txtRegPwd)
        Me.pnlRegister.Controls.Add(Me.txtRegEmail)
        Me.pnlRegister.Controls.Add(Me.lblPwd)
        Me.pnlRegister.Controls.Add(Me.lblEmail)
        Me.pnlRegister.Controls.Add(Me.lblRegMsg)
        Me.pnlRegister.Controls.Add(Me.lblRegTitle)
        Me.pnlRegister.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRegister.Location = New System.Drawing.Point(0, 0)
        Me.pnlRegister.Name = "pnlRegister"
        Me.pnlRegister.Size = New System.Drawing.Size(580, 598)
        Me.pnlRegister.TabIndex = 1
        '
        'linkLblPrivacy
        '
        Me.linkLblPrivacy.AutoSize = True
        Me.linkLblPrivacy.Location = New System.Drawing.Point(291, 439)
        Me.linkLblPrivacy.Name = "linkLblPrivacy"
        Me.linkLblPrivacy.Size = New System.Drawing.Size(111, 17)
        Me.linkLblPrivacy.TabIndex = 12
        Me.linkLblPrivacy.TabStop = True
        Me.linkLblPrivacy.Text = "Privacy and Policy"
        '
        'lblAnd
        '
        Me.lblAnd.AutoSize = True
        Me.lblAnd.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.lblAnd.Location = New System.Drawing.Point(263, 439)
        Me.lblAnd.Name = "lblAnd"
        Me.lblAnd.Size = New System.Drawing.Size(31, 17)
        Me.lblAnd.TabIndex = 11
        Me.lblAnd.Text = "And"
        '
        'linkLblTerms
        '
        Me.linkLblTerms.AutoSize = True
        Me.linkLblTerms.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.linkLblTerms.Location = New System.Drawing.Point(226, 439)
        Me.linkLblTerms.Name = "linkLblTerms"
        Me.linkLblTerms.Size = New System.Drawing.Size(43, 17)
        Me.linkLblTerms.TabIndex = 10
        Me.linkLblTerms.TabStop = True
        Me.linkLblTerms.Text = "Terms"
        '
        'lblAgree
        '
        Me.lblAgree.AutoSize = True
        Me.lblAgree.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.lblAgree.Location = New System.Drawing.Point(141, 439)
        Me.lblAgree.Name = "lblAgree"
        Me.lblAgree.Size = New System.Drawing.Size(91, 17)
        Me.lblAgree.TabIndex = 9
        Me.lblAgree.Text = "i agree to the "
        '
        'cbRole
        '
        Me.cbRole.BackColor = System.Drawing.Color.Transparent
        Me.cbRole.BorderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.cbRole.BorderRadius = 8
        Me.cbRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbRole.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.cbRole.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbRole.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbRole.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cbRole.ForeColor = System.Drawing.Color.White
        Me.cbRole.ItemHeight = 30
        Me.cbRole.Items.AddRange(New Object() {"QA Engineer", "Developer", "Project Manager"})
        Me.cbRole.Location = New System.Drawing.Point(120, 310)
        Me.cbRole.Name = "cbRole"
        Me.cbRole.Size = New System.Drawing.Size(340, 36)
        Me.cbRole.TabIndex = 2
        '
        'lblRole
        '
        Me.lblRole.AutoSize = True
        Me.lblRole.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRole.ForeColor = System.Drawing.Color.White
        Me.lblRole.Location = New System.Drawing.Point(120, 292)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(30, 15)
        Me.lblRole.TabIndex = 8
        Me.lblRole.Text = "Role"
        '
        'txtRegName
        '
        Me.txtRegName.BorderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtRegName.BorderRadius = 8
        Me.txtRegName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRegName.DefaultText = ""
        Me.txtRegName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtRegName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtRegName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRegName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRegName.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtRegName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRegName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRegName.ForeColor = System.Drawing.Color.White
        Me.txtRegName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRegName.Location = New System.Drawing.Point(120, 162)
        Me.txtRegName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtRegName.Name = "txtRegName"
        Me.txtRegName.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(133, Byte), Integer), CType(CType(144, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtRegName.PlaceholderText = "Your name"
        Me.txtRegName.SelectedText = ""
        Me.txtRegName.Size = New System.Drawing.Size(340, 48)
        Me.txtRegName.TabIndex = 0
        Me.txtRegName.TextOffset = New System.Drawing.Point(6, 0)
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblName.ForeColor = System.Drawing.Color.White
        Me.lblName.Location = New System.Drawing.Point(120, 144)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(59, 15)
        Me.lblName.TabIndex = 6
        Me.lblName.Text = "Full name"
        '
        'lblLinkToLogin
        '
        Me.lblLinkToLogin.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLinkToLogin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.lblLinkToLogin.LinkArea = New System.Windows.Forms.LinkArea(25, 7)
        Me.lblLinkToLogin.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.lblLinkToLogin.LinkColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblLinkToLogin.Location = New System.Drawing.Point(120, 536)
        Me.lblLinkToLogin.Name = "lblLinkToLogin"
        Me.lblLinkToLogin.Size = New System.Drawing.Size(340, 20)
        Me.lblLinkToLogin.TabIndex = 6
        Me.lblLinkToLogin.TabStop = True
        Me.lblLinkToLogin.Text = "Already have an account? Sign in"
        Me.lblLinkToLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblLinkToLogin.UseCompatibleTextRendering = True
        '
        'btnCreateAcc
        '
        Me.btnCreateAcc.BorderRadius = 8
        Me.btnCreateAcc.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCreateAcc.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCreateAcc.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCreateAcc.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCreateAcc.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCreateAcc.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.btnCreateAcc.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreateAcc.ForeColor = System.Drawing.Color.White
        Me.btnCreateAcc.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.btnCreateAcc.Location = New System.Drawing.Point(120, 476)
        Me.btnCreateAcc.Name = "btnCreateAcc"
        Me.btnCreateAcc.Size = New System.Drawing.Size(340, 44)
        Me.btnCreateAcc.TabIndex = 5
        Me.btnCreateAcc.Text = "Create Account"
        '
        'checkTerms
        '
        Me.checkTerms.AutoSize = True
        Me.checkTerms.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.checkTerms.CheckedState.BorderRadius = 0
        Me.checkTerms.CheckedState.BorderThickness = 0
        Me.checkTerms.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.checkTerms.CheckMarkColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.checkTerms.Cursor = System.Windows.Forms.Cursors.Hand
        Me.checkTerms.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.checkTerms.ForeColor = System.Drawing.Color.White
        Me.checkTerms.Location = New System.Drawing.Point(120, 442)
        Me.checkTerms.Name = "checkTerms"
        Me.checkTerms.Size = New System.Drawing.Size(15, 14)
        Me.checkTerms.TabIndex = 4
        Me.checkTerms.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(133, Byte), Integer), CType(CType(144, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.checkTerms.UncheckedState.BorderRadius = 0
        Me.checkTerms.UncheckedState.BorderThickness = 0
        Me.checkTerms.UncheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        '
        'txtRegEmail
        '
        Me.txtRegEmail.BorderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtRegEmail.BorderRadius = 8
        Me.txtRegEmail.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRegEmail.DefaultText = ""
        Me.txtRegEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtRegEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtRegEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRegEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRegEmail.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtRegEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRegEmail.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRegEmail.ForeColor = System.Drawing.Color.White
        Me.txtRegEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRegEmail.Location = New System.Drawing.Point(120, 232)
        Me.txtRegEmail.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtRegEmail.Name = "txtRegEmail"
        Me.txtRegEmail.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(133, Byte), Integer), CType(CType(144, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtRegEmail.PlaceholderText = "John23@company.com"
        Me.txtRegEmail.SelectedText = ""
        Me.txtRegEmail.Size = New System.Drawing.Size(340, 48)
        Me.txtRegEmail.TabIndex = 1
        Me.txtRegEmail.TextOffset = New System.Drawing.Point(6, 0)
        '
        'lblPwd
        '
        Me.lblPwd.AutoSize = True
        Me.lblPwd.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPwd.ForeColor = System.Drawing.Color.White
        Me.lblPwd.Location = New System.Drawing.Point(120, 366)
        Me.lblPwd.Name = "lblPwd"
        Me.lblPwd.Size = New System.Drawing.Size(57, 15)
        Me.lblPwd.TabIndex = 4
        Me.lblPwd.Text = "Password"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmail.ForeColor = System.Drawing.Color.White
        Me.lblEmail.Location = New System.Drawing.Point(120, 214)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(36, 15)
        Me.lblEmail.TabIndex = 3
        Me.lblEmail.Text = "Email"
        '
        'lblRegMsg
        '
        Me.lblRegMsg.AutoSize = True
        Me.lblRegMsg.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRegMsg.ForeColor = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.lblRegMsg.Location = New System.Drawing.Point(124, 96)
        Me.lblRegMsg.Name = "lblRegMsg"
        Me.lblRegMsg.Size = New System.Drawing.Size(179, 17)
        Me.lblRegMsg.TabIndex = 2
        Me.lblRegMsg.Text = "Set up Jinx in under a minute."
        '
        'lblRegTitle
        '
        Me.lblRegTitle.AutoSize = True
        Me.lblRegTitle.Font = New System.Drawing.Font("Segoe UI", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRegTitle.ForeColor = System.Drawing.Color.White
        Me.lblRegTitle.Location = New System.Drawing.Point(120, 56)
        Me.lblRegTitle.Name = "lblRegTitle"
        Me.lblRegTitle.Size = New System.Drawing.Size(295, 40)
        Me.lblRegTitle.TabIndex = 1
        Me.lblRegTitle.Text = "Create your account"
        '
        'pnlLeft
        '
        Me.pnlLeft.BackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.pnlLeft.Controls.Add(Me.pnlCard3)
        Me.pnlLeft.Controls.Add(Me.pnlCard2)
        Me.pnlLeft.Controls.Add(Me.pnlCard1)
        Me.pnlLeft.Controls.Add(Me.lblTag)
        Me.pnlLeft.Controls.Add(Me.lblMotto)
        Me.pnlLeft.Controls.Add(Me.lblBrand)
        Me.pnlLeft.Controls.Add(Me.pnlLogo)
        Me.pnlLeft.Controls.Add(Me.crclOuter)
        Me.pnlLeft.Location = New System.Drawing.Point(0, 32)
        Me.pnlLeft.Name = "pnlLeft"
        Me.pnlLeft.Size = New System.Drawing.Size(420, 598)
        Me.pnlLeft.TabIndex = 3
        '
        'pnlCard3
        '
        Me.pnlCard3.BorderRadius = 10
        Me.pnlCard3.Controls.Add(Me.lblStat3)
        Me.pnlCard3.Controls.Add(Me.pnlDot3)
        Me.pnlCard3.Controls.Add(Me.lblTitle3)
        Me.pnlCard3.Controls.Add(Me.lblId3)
        Me.pnlCard3.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlCard3.Location = New System.Drawing.Point(38, 423)
        Me.pnlCard3.Name = "pnlCard3"
        Me.pnlCard3.Size = New System.Drawing.Size(323, 40)
        Me.pnlCard3.TabIndex = 7
        '
        'lblStat3
        '
        Me.lblStat3.AutoSize = True
        Me.lblStat3.BackColor = System.Drawing.Color.Transparent
        Me.lblStat3.Font = New System.Drawing.Font("Segoe UI Semibold", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStat3.ForeColor = System.Drawing.Color.White
        Me.lblStat3.Location = New System.Drawing.Point(258, 12)
        Me.lblStat3.Name = "lblStat3"
        Me.lblStat3.Size = New System.Drawing.Size(34, 13)
        Me.lblStat3.TabIndex = 3
        Me.lblStat3.Text = "Done"
        '
        'pnlDot3
        '
        Me.pnlDot3.BackColor = System.Drawing.Color.Transparent
        Me.pnlDot3.BorderRadius = 4
        Me.pnlDot3.FillColor = System.Drawing.Color.FromArgb(CType(CType(123, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(164, Byte), Integer))
        Me.pnlDot3.Location = New System.Drawing.Point(246, 16)
        Me.pnlDot3.Name = "pnlDot3"
        Me.pnlDot3.Size = New System.Drawing.Size(8, 8)
        Me.pnlDot3.TabIndex = 2
        '
        'lblTitle3
        '
        Me.lblTitle3.AutoEllipsis = True
        Me.lblTitle3.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle3.ForeColor = System.Drawing.Color.White
        Me.lblTitle3.Location = New System.Drawing.Point(64, 12)
        Me.lblTitle3.Name = "lblTitle3"
        Me.lblTitle3.Size = New System.Drawing.Size(190, 18)
        Me.lblTitle3.TabIndex = 1
        Me.lblTitle3.Text = "CSV export drops header row"
        '
        'lblId3
        '
        Me.lblId3.AutoSize = True
        Me.lblId3.BackColor = System.Drawing.Color.Transparent
        Me.lblId3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblId3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.lblId3.Location = New System.Drawing.Point(12, 13)
        Me.lblId3.Name = "lblId3"
        Me.lblId3.Size = New System.Drawing.Size(50, 13)
        Me.lblId3.TabIndex = 0
        Me.lblId3.Text = "JNX-131"
        '
        'pnlCard2
        '
        Me.pnlCard2.BorderRadius = 10
        Me.pnlCard2.Controls.Add(Me.lblStat2)
        Me.pnlCard2.Controls.Add(Me.pnlDot2)
        Me.pnlCard2.Controls.Add(Me.lblTitle2)
        Me.pnlCard2.Controls.Add(Me.lblId2)
        Me.pnlCard2.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlCard2.Location = New System.Drawing.Point(38, 366)
        Me.pnlCard2.Name = "pnlCard2"
        Me.pnlCard2.Size = New System.Drawing.Size(323, 40)
        Me.pnlCard2.TabIndex = 6
        '
        'lblStat2
        '
        Me.lblStat2.AutoSize = True
        Me.lblStat2.BackColor = System.Drawing.Color.Transparent
        Me.lblStat2.Font = New System.Drawing.Font("Segoe UI Semibold", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStat2.ForeColor = System.Drawing.Color.White
        Me.lblStat2.Location = New System.Drawing.Point(258, 13)
        Me.lblStat2.Name = "lblStat2"
        Me.lblStat2.Size = New System.Drawing.Size(34, 13)
        Me.lblStat2.TabIndex = 3
        Me.lblStat2.Text = "In QA"
        '
        'pnlDot2
        '
        Me.pnlDot2.BackColor = System.Drawing.Color.Transparent
        Me.pnlDot2.BorderRadius = 4
        Me.pnlDot2.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.pnlDot2.Location = New System.Drawing.Point(246, 16)
        Me.pnlDot2.Name = "pnlDot2"
        Me.pnlDot2.Size = New System.Drawing.Size(8, 8)
        Me.pnlDot2.TabIndex = 2
        '
        'lblTitle2
        '
        Me.lblTitle2.AutoEllipsis = True
        Me.lblTitle2.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle2.ForeColor = System.Drawing.Color.White
        Me.lblTitle2.Location = New System.Drawing.Point(64, 12)
        Me.lblTitle2.Name = "lblTitle2"
        Me.lblTitle2.Size = New System.Drawing.Size(190, 18)
        Me.lblTitle2.TabIndex = 1
        Me.lblTitle2.Text = "Date picker off by one day"
        '
        'lblId2
        '
        Me.lblId2.AutoSize = True
        Me.lblId2.BackColor = System.Drawing.Color.Transparent
        Me.lblId2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblId2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.lblId2.Location = New System.Drawing.Point(12, 13)
        Me.lblId2.Name = "lblId2"
        Me.lblId2.Size = New System.Drawing.Size(50, 13)
        Me.lblId2.TabIndex = 0
        Me.lblId2.Text = "JNX-139"
        '
        'pnlCard1
        '
        Me.pnlCard1.BorderRadius = 10
        Me.pnlCard1.Controls.Add(Me.lblStat1)
        Me.pnlCard1.Controls.Add(Me.pnlDot1)
        Me.pnlCard1.Controls.Add(Me.lblTitle1)
        Me.pnlCard1.Controls.Add(Me.lblId1)
        Me.pnlCard1.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlCard1.Location = New System.Drawing.Point(38, 306)
        Me.pnlCard1.Name = "pnlCard1"
        Me.pnlCard1.Size = New System.Drawing.Size(323, 40)
        Me.pnlCard1.TabIndex = 5
        '
        'lblStat1
        '
        Me.lblStat1.AutoSize = True
        Me.lblStat1.BackColor = System.Drawing.Color.Transparent
        Me.lblStat1.Font = New System.Drawing.Font("Segoe UI Semibold", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStat1.ForeColor = System.Drawing.Color.White
        Me.lblStat1.Location = New System.Drawing.Point(258, 12)
        Me.lblStat1.Name = "lblStat1"
        Me.lblStat1.Size = New System.Drawing.Size(42, 13)
        Me.lblStat1.TabIndex = 3
        Me.lblStat1.Text = "Critical"
        '
        'pnlDot1
        '
        Me.pnlDot1.BackColor = System.Drawing.Color.Transparent
        Me.pnlDot1.BorderRadius = 4
        Me.pnlDot1.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.pnlDot1.Location = New System.Drawing.Point(246, 16)
        Me.pnlDot1.Name = "pnlDot1"
        Me.pnlDot1.Size = New System.Drawing.Size(8, 8)
        Me.pnlDot1.TabIndex = 2
        '
        'lblTitle1
        '
        Me.lblTitle1.AutoEllipsis = True
        Me.lblTitle1.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle1.ForeColor = System.Drawing.Color.White
        Me.lblTitle1.Location = New System.Drawing.Point(64, 12)
        Me.lblTitle1.Name = "lblTitle1"
        Me.lblTitle1.Size = New System.Drawing.Size(190, 18)
        Me.lblTitle1.TabIndex = 1
        Me.lblTitle1.Text = "Checkout crashes on empty cart"
        '
        'lblId1
        '
        Me.lblId1.AutoSize = True
        Me.lblId1.BackColor = System.Drawing.Color.Transparent
        Me.lblId1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblId1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(167, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.lblId1.Location = New System.Drawing.Point(12, 13)
        Me.lblId1.Name = "lblId1"
        Me.lblId1.Size = New System.Drawing.Size(50, 13)
        Me.lblId1.TabIndex = 0
        Me.lblId1.Text = "JNX-142"
        '
        'lblTag
        '
        Me.lblTag.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTag.ForeColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTag.Location = New System.Drawing.Point(38, 250)
        Me.lblTag.Name = "lblTag"
        Me.lblTag.Size = New System.Drawing.Size(300, 42)
        Me.lblTag.TabIndex = 4
        Me.lblTag.Text = "Issue and QA management that keeps testers and developers in sync."
        '
        'lblMotto
        '
        Me.lblMotto.Font = New System.Drawing.Font("Segoe UI", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMotto.ForeColor = System.Drawing.Color.White
        Me.lblMotto.Location = New System.Drawing.Point(38, 136)
        Me.lblMotto.Name = "lblMotto"
        Me.lblMotto.Size = New System.Drawing.Size(360, 104)
        Me.lblMotto.TabIndex = 3
        Me.lblMotto.Text = "Track Bugs." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Ship Faster." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & " "
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = True
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBrand.ForeColor = System.Drawing.Color.White
        Me.lblBrand.Location = New System.Drawing.Point(76, 42)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(48, 25)
        Me.lblBrand.TabIndex = 2
        Me.lblBrand.Text = "Jinx"
        '
        'pnlLogo
        '
        Me.pnlLogo.BorderRadius = 8
        Me.pnlLogo.Controls.Add(Me.lblLogo)
        Me.pnlLogo.FillColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.pnlLogo.Location = New System.Drawing.Point(38, 38)
        Me.pnlLogo.Name = "pnlLogo"
        Me.pnlLogo.Size = New System.Drawing.Size(30, 30)
        Me.pnlLogo.TabIndex = 1
        '
        'lblLogo
        '
        Me.lblLogo.BackColor = System.Drawing.Color.Transparent
        Me.lblLogo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLogo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblLogo.Location = New System.Drawing.Point(0, 0)
        Me.lblLogo.Name = "lblLogo"
        Me.lblLogo.Size = New System.Drawing.Size(30, 30)
        Me.lblLogo.TabIndex = 2
        Me.lblLogo.Text = "J"
        Me.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'crclOuter
        '
        Me.crclOuter.BorderRadius = 100
        Me.crclOuter.Controls.Add(Me.crclInner)
        Me.crclOuter.FillColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.crclOuter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.crclOuter.Location = New System.Drawing.Point(303, -75)
        Me.crclOuter.Name = "crclOuter"
        Me.crclOuter.Size = New System.Drawing.Size(200, 200)
        Me.crclOuter.TabIndex = 0
        '
        'crclInner
        '
        Me.crclInner.BackColor = System.Drawing.Color.Transparent
        Me.crclInner.BorderRadius = 58
        Me.crclInner.FillColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.crclInner.ForeColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(232, Byte), Integer))
        Me.crclInner.Location = New System.Drawing.Point(42, 42)
        Me.crclInner.Name = "crclInner"
        Me.crclInner.Size = New System.Drawing.Size(116, 116)
        Me.crclInner.TabIndex = 2
        '
        'dcMoveReg
        '
        Me.dcMoveReg.DockIndicatorTransparencyValue = 0.6R
        Me.dcMoveReg.TargetControl = Me.pnlTitle
        Me.dcMoveReg.TransparentWhileDrag = False
        '
        'txtRegPwd
        '
        Me.txtRegPwd.BorderColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.txtRegPwd.BorderRadius = 8
        Me.txtRegPwd.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRegPwd.DefaultText = ""
        Me.txtRegPwd.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtRegPwd.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtRegPwd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRegPwd.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRegPwd.FillColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.txtRegPwd.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(92, Byte), Integer), CType(CType(225, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRegPwd.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtRegPwd.ForeColor = System.Drawing.Color.White
        Me.txtRegPwd.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRegPwd.IconRight = Global.JinxApp.My.Resources.Resources.eye
        Me.txtRegPwd.IconRightCursor = System.Windows.Forms.Cursors.Hand
        Me.txtRegPwd.IconRightOffset = New System.Drawing.Point(8, 0)
        Me.txtRegPwd.IconRightSize = New System.Drawing.Size(18, 18)
        Me.txtRegPwd.Location = New System.Drawing.Point(120, 384)
        Me.txtRegPwd.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtRegPwd.Name = "txtRegPwd"
        Me.txtRegPwd.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(133, Byte), Integer), CType(CType(144, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.txtRegPwd.PlaceholderText = "At least 8 characters"
        Me.txtRegPwd.SelectedText = ""
        Me.txtRegPwd.Size = New System.Drawing.Size(340, 48)
        Me.txtRegPwd.TabIndex = 3
        Me.txtRegPwd.TextOffset = New System.Drawing.Point(6, 0)
        Me.txtRegPwd.UseSystemPasswordChar = True
        '
        'FrmRegister
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer), CType(CType(36, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1000, 630)
        Me.Controls.Add(Me.pnlLeft)
        Me.Controls.Add(Me.pnlRight)
        Me.Controls.Add(Me.pnlTitle)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.Name = "FrmRegister"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Jinx - Register"
        Me.pnlTitle.ResumeLayout(False)
        Me.pnlTitle.PerformLayout()
        Me.pnlRight.ResumeLayout(False)
        Me.pnlRegister.ResumeLayout(False)
        Me.pnlRegister.PerformLayout()
        Me.pnlLeft.ResumeLayout(False)
        Me.pnlLeft.PerformLayout()
        Me.pnlCard3.ResumeLayout(False)
        Me.pnlCard3.PerformLayout()
        Me.pnlCard2.ResumeLayout(False)
        Me.pnlCard2.PerformLayout()
        Me.pnlCard1.ResumeLayout(False)
        Me.pnlCard1.PerformLayout()
        Me.pnlLogo.ResumeLayout(False)
        Me.crclOuter.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTitle As Panel
    Friend WithEvents cbMin As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents cbClose As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents lblBar As Label
    Friend WithEvents pnlDot As Panel
    Friend WithEvents pnlRight As Panel
    Friend WithEvents pnlRegister As Panel
    Friend WithEvents lblLinkToLogin As LinkLabel
    Friend WithEvents btnCreateAcc As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents checkTerms As Guna.UI2.WinForms.Guna2CheckBox
    Friend WithEvents txtRegPwd As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtRegEmail As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblPwd As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblRegMsg As Label
    Friend WithEvents lblRegTitle As Label
    Friend WithEvents pnlLeft As Panel
    Friend WithEvents pnlCard3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblStat3 As Label
    Friend WithEvents pnlDot3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblTitle3 As Label
    Friend WithEvents lblId3 As Label
    Friend WithEvents pnlCard2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblStat2 As Label
    Friend WithEvents pnlDot2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblTitle2 As Label
    Friend WithEvents lblId2 As Label
    Friend WithEvents pnlCard1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblStat1 As Label
    Friend WithEvents pnlDot1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblTitle1 As Label
    Friend WithEvents lblId1 As Label
    Friend WithEvents lblTag As Label
    Friend WithEvents lblMotto As Label
    Friend WithEvents lblBrand As Label
    Friend WithEvents pnlLogo As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblLogo As Label
    Friend WithEvents crclOuter As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents crclInner As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblRole As Label
    Friend WithEvents txtRegName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblName As Label
    Friend WithEvents cbRole As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents dcMoveReg As Guna.UI2.WinForms.Guna2DragControl
    Friend WithEvents lblAnd As Label
    Friend WithEvents linkLblTerms As LinkLabel
    Friend WithEvents lblAgree As Label
    Friend WithEvents linkLblPrivacy As LinkLabel
End Class
