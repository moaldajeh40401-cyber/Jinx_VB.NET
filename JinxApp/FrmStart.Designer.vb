<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmStart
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
        Me.dcMoveStart = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.pnlLogo = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblLogo = New System.Windows.Forms.Label()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSub = New System.Windows.Forms.Label()
        Me.pnlCard = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlArt = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.pnlBoard = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblCol1 = New System.Windows.Forms.Label()
        Me.lblCol2 = New System.Windows.Forms.Label()
        Me.lblCol3 = New System.Windows.Forms.Label()
        Me.pnlTask1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlBar1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlLine1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlTask2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlBar2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlLine2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlTask3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlBar3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlLine3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlTask4 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlBar4 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlLine4 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlTask5 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlBar5 = New Guna.UI2.WinForms.Guna2Panel()
        Me.pnlLine5 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblSprint = New System.Windows.Forms.Label()
        Me.pbSprint = New Guna.UI2.WinForms.Guna2ProgressBar()
        Me.lblSprintPct = New System.Windows.Forms.Label()
        Me.lblCycle = New System.Windows.Forms.Label()
        Me.lblScrum = New System.Windows.Forms.Label()
        Me.lblScrumDesc = New System.Windows.Forms.Label()
        Me.pnlDotB1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblB1Title = New System.Windows.Forms.Label()
        Me.lblB1Desc = New System.Windows.Forms.Label()
        Me.pnlDotB2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblB2Title = New System.Windows.Forms.Label()
        Me.lblB2Desc = New System.Windows.Forms.Label()
        Me.pnlDotB3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblB3Title = New System.Windows.Forms.Label()
        Me.lblB3Desc = New System.Windows.Forms.Label()
        Me.pnlDotB4 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblB4Title = New System.Windows.Forms.Label()
        Me.lblB4Desc = New System.Windows.Forms.Label()
        Me.lblRoles = New System.Windows.Forms.Label()
        Me.btnBack = New Guna.UI2.WinForms.Guna2Button()
        Me.btnStart = New Guna.UI2.WinForms.Guna2Button()
        Me.pnlTitle.SuspendLayout()
        Me.pnlLogo.SuspendLayout()
        Me.pnlCard.SuspendLayout()
        Me.pnlArt.SuspendLayout()
        Me.pnlBoard.SuspendLayout()
        Me.pnlTask1.SuspendLayout()
        Me.pnlTask2.SuspendLayout()
        Me.pnlTask3.SuspendLayout()
        Me.pnlTask4.SuspendLayout()
        Me.pnlTask5.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTitle
        '
        Me.pnlTitle.BackColor = System.Drawing.Color.FromArgb(6, 10, 28)
        Me.pnlTitle.Controls.Add(Me.cbMin)
        Me.pnlTitle.Controls.Add(Me.cbClose)
        Me.pnlTitle.Controls.Add(Me.lblBar)
        Me.pnlTitle.Controls.Add(Me.pnlDot)
        Me.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTitle.Location = New System.Drawing.Point(0, 0)
        Me.pnlTitle.Name = "pnlTitle"
        Me.pnlTitle.Size = New System.Drawing.Size(1000, 32)
        Me.pnlTitle.TabIndex = 0
        '
        'cbMin
        '
        Me.cbMin.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbMin.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox
        Me.cbMin.FillColor = System.Drawing.Color.Transparent
        Me.cbMin.HoverState.FillColor = System.Drawing.Color.FromArgb(17, 24, 51)
        Me.cbMin.IconColor = System.Drawing.Color.FromArgb(167, 176, 208)
        Me.cbMin.Location = New System.Drawing.Point(919, 0)
        Me.cbMin.Name = "cbMin"
        Me.cbMin.Size = New System.Drawing.Size(42, 32)
        Me.cbMin.TabIndex = 0
        '
        'cbClose
        '
        Me.cbClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbClose.FillColor = System.Drawing.Color.Transparent
        Me.cbClose.HoverState.FillColor = System.Drawing.Color.FromArgb(232, 17, 35)
        Me.cbClose.IconColor = System.Drawing.Color.FromArgb(167, 176, 208)
        Me.cbClose.Location = New System.Drawing.Point(958, 0)
        Me.cbClose.Name = "cbClose"
        Me.cbClose.Size = New System.Drawing.Size(42, 32)
        Me.cbClose.TabIndex = 1
        '
        'lblBar
        '
        Me.lblBar.AutoSize = True
        Me.lblBar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBar.ForeColor = System.Drawing.Color.FromArgb(167, 176, 208)
        Me.lblBar.Location = New System.Drawing.Point(30, 11)
        Me.lblBar.Name = "lblBar"
        Me.lblBar.Size = New System.Drawing.Size(37, 20)
        Me.lblBar.TabIndex = 0
        Me.lblBar.Text = "Jinx"
        '
        'pnlDot
        '
        Me.pnlDot.BackColor = System.Drawing.Color.FromArgb(34, 80, 232)
        Me.pnlDot.Location = New System.Drawing.Point(12, 12)
        Me.pnlDot.Name = "pnlDot"
        Me.pnlDot.Size = New System.Drawing.Size(12, 12)
        Me.pnlDot.TabIndex = 0
        '
        'dcMoveStart
        '
        Me.dcMoveStart.DockIndicatorTransparencyValue = 0.6R
        Me.dcMoveStart.TargetControl = Me.pnlTitle
        Me.dcMoveStart.TransparentWhileDrag = False
        '
        'pnlLogo
        '
        Me.pnlLogo.BackColor = System.Drawing.Color.Transparent
        Me.pnlLogo.BorderRadius = 8
        Me.pnlLogo.Controls.Add(Me.lblLogo)
        Me.pnlLogo.FillColor = System.Drawing.Color.FromArgb(34, 80, 232)
        Me.pnlLogo.Location = New System.Drawing.Point(446, 50)
        Me.pnlLogo.Name = "pnlLogo"
        Me.pnlLogo.Size = New System.Drawing.Size(36, 36)
        Me.pnlLogo.TabIndex = 1
        '
        'lblLogo
        '
        Me.lblLogo.BackColor = System.Drawing.Color.Transparent
        Me.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLogo.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblLogo.ForeColor = System.Drawing.Color.White
        Me.lblLogo.Location = New System.Drawing.Point(0, 0)
        Me.lblLogo.Name = "lblLogo"
        Me.lblLogo.Size = New System.Drawing.Size(36, 36)
        Me.lblLogo.TabIndex = 0
        Me.lblLogo.Text = "J"
        Me.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblBrand
        '
        Me.lblBrand.BackColor = System.Drawing.Color.Transparent
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.White
        Me.lblBrand.Location = New System.Drawing.Point(488, 48)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(90, 40)
        Me.lblBrand.TabIndex = 2
        Me.lblBrand.Text = "Jinx"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTitle
        '
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(0, 96)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(1000, 42)
        Me.lblTitle.TabIndex = 3
        Me.lblTitle.Text = "Let's start with Scrum"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblSub
        '
        Me.lblSub.BackColor = System.Drawing.Color.Transparent
        Me.lblSub.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.lblSub.ForeColor = System.Drawing.Color.FromArgb(167, 176, 208)
        Me.lblSub.Location = New System.Drawing.Point(0, 138)
        Me.lblSub.Name = "lblSub"
        Me.lblSub.Size = New System.Drawing.Size(1000, 24)
        Me.lblSub.TabIndex = 4
        Me.lblSub.Text = "Jinx uses Scrum to help your team plan, prioritize and ship work in short cycles."
        Me.lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlCard
        '
        Me.pnlCard.BackColor = System.Drawing.Color.Transparent
        Me.pnlCard.BorderColor = System.Drawing.Color.FromArgb(92, 225, 255)
        Me.pnlCard.BorderRadius = 12
        Me.pnlCard.BorderThickness = 2
        Me.pnlCard.Controls.Add(Me.pnlArt)
        Me.pnlCard.Controls.Add(Me.lblScrum)
        Me.pnlCard.Controls.Add(Me.lblScrumDesc)
        Me.pnlCard.Controls.Add(Me.pnlDotB1)
        Me.pnlCard.Controls.Add(Me.lblB1Title)
        Me.pnlCard.Controls.Add(Me.lblB1Desc)
        Me.pnlCard.Controls.Add(Me.pnlDotB2)
        Me.pnlCard.Controls.Add(Me.lblB2Title)
        Me.pnlCard.Controls.Add(Me.lblB2Desc)
        Me.pnlCard.Controls.Add(Me.pnlDotB3)
        Me.pnlCard.Controls.Add(Me.lblB3Title)
        Me.pnlCard.Controls.Add(Me.lblB3Desc)
        Me.pnlCard.Controls.Add(Me.pnlDotB4)
        Me.pnlCard.Controls.Add(Me.lblB4Title)
        Me.pnlCard.Controls.Add(Me.lblB4Desc)
        Me.pnlCard.Controls.Add(Me.lblRoles)
        Me.pnlCard.FillColor = System.Drawing.Color.FromArgb(17, 24, 51)
        Me.pnlCard.Location = New System.Drawing.Point(100, 178)
        Me.pnlCard.Name = "pnlCard"
        Me.pnlCard.Size = New System.Drawing.Size(800, 340)
        Me.pnlCard.TabIndex = 5
        '
        'pnlArt
        '
        Me.pnlArt.BackColor = System.Drawing.Color.Transparent
        Me.pnlArt.BorderRadius = 10
        Me.pnlArt.Controls.Add(Me.pnlBoard)
        Me.pnlArt.Controls.Add(Me.lblCycle)
        Me.pnlArt.FillColor = System.Drawing.Color.FromArgb(124, 58, 237)
        Me.pnlArt.FillColor2 = System.Drawing.Color.FromArgb(34, 80, 232)
        Me.pnlArt.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.pnlArt.Location = New System.Drawing.Point(14, 14)
        Me.pnlArt.Name = "pnlArt"
        Me.pnlArt.Size = New System.Drawing.Size(300, 312)
        Me.pnlArt.TabIndex = 0
        '
        'pnlBoard
        '
        Me.pnlBoard.BackColor = System.Drawing.Color.Transparent
        Me.pnlBoard.BorderRadius = 8
        Me.pnlBoard.Controls.Add(Me.lblCol1)
        Me.pnlBoard.Controls.Add(Me.lblCol2)
        Me.pnlBoard.Controls.Add(Me.lblCol3)
        Me.pnlBoard.Controls.Add(Me.pnlTask1)
        Me.pnlBoard.Controls.Add(Me.pnlTask2)
        Me.pnlBoard.Controls.Add(Me.pnlTask3)
        Me.pnlBoard.Controls.Add(Me.pnlTask4)
        Me.pnlBoard.Controls.Add(Me.pnlTask5)
        Me.pnlBoard.Controls.Add(Me.lblSprint)
        Me.pnlBoard.Controls.Add(Me.pbSprint)
        Me.pnlBoard.Controls.Add(Me.lblSprintPct)
        Me.pnlBoard.FillColor = System.Drawing.Color.FromArgb(10, 15, 36)
        Me.pnlBoard.Location = New System.Drawing.Point(18, 34)
        Me.pnlBoard.Name = "pnlBoard"
        Me.pnlBoard.Size = New System.Drawing.Size(264, 206)
        Me.pnlBoard.TabIndex = 0
        '
        'lblCol1
        '
        Me.lblCol1.BackColor = System.Drawing.Color.Transparent
        Me.lblCol1.Font = New System.Drawing.Font("Segoe UI", 6.75!, System.Drawing.FontStyle.Bold)
        Me.lblCol1.ForeColor = System.Drawing.Color.FromArgb(133, 144, 184)
        Me.lblCol1.Location = New System.Drawing.Point(10, 10)
        Me.lblCol1.Name = "lblCol1"
        Me.lblCol1.Size = New System.Drawing.Size(76, 16)
        Me.lblCol1.TabIndex = 0
        Me.lblCol1.Text = "TO DO"
        '
        'lblCol2
        '
        Me.lblCol2.BackColor = System.Drawing.Color.Transparent
        Me.lblCol2.Font = New System.Drawing.Font("Segoe UI", 6.75!, System.Drawing.FontStyle.Bold)
        Me.lblCol2.ForeColor = System.Drawing.Color.FromArgb(133, 144, 184)
        Me.lblCol2.Location = New System.Drawing.Point(94, 10)
        Me.lblCol2.Name = "lblCol2"
        Me.lblCol2.Size = New System.Drawing.Size(76, 16)
        Me.lblCol2.TabIndex = 1
        Me.lblCol2.Text = "IN PROGRESS"
        '
        'lblCol3
        '
        Me.lblCol3.BackColor = System.Drawing.Color.Transparent
        Me.lblCol3.Font = New System.Drawing.Font("Segoe UI", 6.75!, System.Drawing.FontStyle.Bold)
        Me.lblCol3.ForeColor = System.Drawing.Color.FromArgb(133, 144, 184)
        Me.lblCol3.Location = New System.Drawing.Point(178, 10)
        Me.lblCol3.Name = "lblCol3"
        Me.lblCol3.Size = New System.Drawing.Size(76, 16)
        Me.lblCol3.TabIndex = 2
        Me.lblCol3.Text = "DONE"
        '
        'pnlTask1
        '
        Me.pnlTask1.BackColor = System.Drawing.Color.Transparent
        Me.pnlTask1.BorderColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pnlTask1.BorderRadius = 6
        Me.pnlTask1.BorderThickness = 1
        Me.pnlTask1.Controls.Add(Me.pnlBar1)
        Me.pnlTask1.Controls.Add(Me.pnlLine1)
        Me.pnlTask1.FillColor = System.Drawing.Color.FromArgb(17, 24, 51)
        Me.pnlTask1.Location = New System.Drawing.Point(10, 32)
        Me.pnlTask1.Name = "pnlTask1"
        Me.pnlTask1.Size = New System.Drawing.Size(76, 40)
        Me.pnlTask1.TabIndex = 3
        '
        'pnlBar1
        '
        Me.pnlBar1.BackColor = System.Drawing.Color.Transparent
        Me.pnlBar1.BorderRadius = 3
        Me.pnlBar1.FillColor = System.Drawing.Color.FromArgb(255, 92, 92)
        Me.pnlBar1.Location = New System.Drawing.Point(8, 10)
        Me.pnlBar1.Name = "pnlBar1"
        Me.pnlBar1.Size = New System.Drawing.Size(44, 6)
        Me.pnlBar1.TabIndex = 0
        '
        'pnlLine1
        '
        Me.pnlLine1.BackColor = System.Drawing.Color.Transparent
        Me.pnlLine1.BorderRadius = 2
        Me.pnlLine1.FillColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pnlLine1.Location = New System.Drawing.Point(8, 23)
        Me.pnlLine1.Name = "pnlLine1"
        Me.pnlLine1.Size = New System.Drawing.Size(60, 5)
        Me.pnlLine1.TabIndex = 1
        '
        'pnlTask2
        '
        Me.pnlTask2.BackColor = System.Drawing.Color.Transparent
        Me.pnlTask2.BorderColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pnlTask2.BorderRadius = 6
        Me.pnlTask2.BorderThickness = 1
        Me.pnlTask2.Controls.Add(Me.pnlBar2)
        Me.pnlTask2.Controls.Add(Me.pnlLine2)
        Me.pnlTask2.FillColor = System.Drawing.Color.FromArgb(17, 24, 51)
        Me.pnlTask2.Location = New System.Drawing.Point(10, 80)
        Me.pnlTask2.Name = "pnlTask2"
        Me.pnlTask2.Size = New System.Drawing.Size(76, 40)
        Me.pnlTask2.TabIndex = 4
        '
        'pnlBar2
        '
        Me.pnlBar2.BackColor = System.Drawing.Color.Transparent
        Me.pnlBar2.BorderRadius = 3
        Me.pnlBar2.FillColor = System.Drawing.Color.FromArgb(92, 225, 255)
        Me.pnlBar2.Location = New System.Drawing.Point(8, 10)
        Me.pnlBar2.Name = "pnlBar2"
        Me.pnlBar2.Size = New System.Drawing.Size(34, 6)
        Me.pnlBar2.TabIndex = 0
        '
        'pnlLine2
        '
        Me.pnlLine2.BackColor = System.Drawing.Color.Transparent
        Me.pnlLine2.BorderRadius = 2
        Me.pnlLine2.FillColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pnlLine2.Location = New System.Drawing.Point(8, 23)
        Me.pnlLine2.Name = "pnlLine2"
        Me.pnlLine2.Size = New System.Drawing.Size(52, 5)
        Me.pnlLine2.TabIndex = 1
        '
        'pnlTask3
        '
        Me.pnlTask3.BackColor = System.Drawing.Color.Transparent
        Me.pnlTask3.BorderColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pnlTask3.BorderRadius = 6
        Me.pnlTask3.BorderThickness = 1
        Me.pnlTask3.Controls.Add(Me.pnlBar3)
        Me.pnlTask3.Controls.Add(Me.pnlLine3)
        Me.pnlTask3.FillColor = System.Drawing.Color.FromArgb(17, 24, 51)
        Me.pnlTask3.Location = New System.Drawing.Point(94, 32)
        Me.pnlTask3.Name = "pnlTask3"
        Me.pnlTask3.Size = New System.Drawing.Size(76, 40)
        Me.pnlTask3.TabIndex = 5
        '
        'pnlBar3
        '
        Me.pnlBar3.BackColor = System.Drawing.Color.Transparent
        Me.pnlBar3.BorderRadius = 3
        Me.pnlBar3.FillColor = System.Drawing.Color.FromArgb(255, 184, 0)
        Me.pnlBar3.Location = New System.Drawing.Point(8, 10)
        Me.pnlBar3.Name = "pnlBar3"
        Me.pnlBar3.Size = New System.Drawing.Size(48, 6)
        Me.pnlBar3.TabIndex = 0
        '
        'pnlLine3
        '
        Me.pnlLine3.BackColor = System.Drawing.Color.Transparent
        Me.pnlLine3.BorderRadius = 2
        Me.pnlLine3.FillColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pnlLine3.Location = New System.Drawing.Point(8, 23)
        Me.pnlLine3.Name = "pnlLine3"
        Me.pnlLine3.Size = New System.Drawing.Size(58, 5)
        Me.pnlLine3.TabIndex = 1
        '
        'pnlTask4
        '
        Me.pnlTask4.BackColor = System.Drawing.Color.Transparent
        Me.pnlTask4.BorderColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pnlTask4.BorderRadius = 6
        Me.pnlTask4.BorderThickness = 1
        Me.pnlTask4.Controls.Add(Me.pnlBar4)
        Me.pnlTask4.Controls.Add(Me.pnlLine4)
        Me.pnlTask4.FillColor = System.Drawing.Color.FromArgb(17, 24, 51)
        Me.pnlTask4.Location = New System.Drawing.Point(94, 80)
        Me.pnlTask4.Name = "pnlTask4"
        Me.pnlTask4.Size = New System.Drawing.Size(76, 40)
        Me.pnlTask4.TabIndex = 6
        '
        'pnlBar4
        '
        Me.pnlBar4.BackColor = System.Drawing.Color.Transparent
        Me.pnlBar4.BorderRadius = 3
        Me.pnlBar4.FillColor = System.Drawing.Color.FromArgb(34, 80, 232)
        Me.pnlBar4.Location = New System.Drawing.Point(8, 10)
        Me.pnlBar4.Name = "pnlBar4"
        Me.pnlBar4.Size = New System.Drawing.Size(40, 6)
        Me.pnlBar4.TabIndex = 0
        '
        'pnlLine4
        '
        Me.pnlLine4.BackColor = System.Drawing.Color.Transparent
        Me.pnlLine4.BorderRadius = 2
        Me.pnlLine4.FillColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pnlLine4.Location = New System.Drawing.Point(8, 23)
        Me.pnlLine4.Name = "pnlLine4"
        Me.pnlLine4.Size = New System.Drawing.Size(46, 5)
        Me.pnlLine4.TabIndex = 1
        '
        'pnlTask5
        '
        Me.pnlTask5.BackColor = System.Drawing.Color.Transparent
        Me.pnlTask5.BorderColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pnlTask5.BorderRadius = 6
        Me.pnlTask5.BorderThickness = 1
        Me.pnlTask5.Controls.Add(Me.pnlBar5)
        Me.pnlTask5.Controls.Add(Me.pnlLine5)
        Me.pnlTask5.FillColor = System.Drawing.Color.FromArgb(17, 24, 51)
        Me.pnlTask5.Location = New System.Drawing.Point(178, 32)
        Me.pnlTask5.Name = "pnlTask5"
        Me.pnlTask5.Size = New System.Drawing.Size(76, 40)
        Me.pnlTask5.TabIndex = 7
        '
        'pnlBar5
        '
        Me.pnlBar5.BackColor = System.Drawing.Color.Transparent
        Me.pnlBar5.BorderRadius = 3
        Me.pnlBar5.FillColor = System.Drawing.Color.FromArgb(46, 204, 113)
        Me.pnlBar5.Location = New System.Drawing.Point(8, 10)
        Me.pnlBar5.Name = "pnlBar5"
        Me.pnlBar5.Size = New System.Drawing.Size(42, 6)
        Me.pnlBar5.TabIndex = 0
        '
        'pnlLine5
        '
        Me.pnlLine5.BackColor = System.Drawing.Color.Transparent
        Me.pnlLine5.BorderRadius = 2
        Me.pnlLine5.FillColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pnlLine5.Location = New System.Drawing.Point(8, 23)
        Me.pnlLine5.Name = "pnlLine5"
        Me.pnlLine5.Size = New System.Drawing.Size(56, 5)
        Me.pnlLine5.TabIndex = 1
        '
        'lblSprint
        '
        Me.lblSprint.BackColor = System.Drawing.Color.Transparent
        Me.lblSprint.Font = New System.Drawing.Font("Segoe UI", 6.75!, System.Drawing.FontStyle.Bold)
        Me.lblSprint.ForeColor = System.Drawing.Color.FromArgb(133, 144, 184)
        Me.lblSprint.Location = New System.Drawing.Point(10, 140)
        Me.lblSprint.Name = "lblSprint"
        Me.lblSprint.Size = New System.Drawing.Size(244, 16)
        Me.lblSprint.TabIndex = 8
        Me.lblSprint.Text = "SPRINT 1  ·  2 WEEKS"
        '
        'pbSprint
        '
        Me.pbSprint.BorderRadius = 3
        Me.pbSprint.FillColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.pbSprint.Location = New System.Drawing.Point(10, 162)
        Me.pbSprint.Name = "pbSprint"
        Me.pbSprint.ProgressColor = System.Drawing.Color.FromArgb(92, 225, 255)
        Me.pbSprint.ProgressColor2 = System.Drawing.Color.FromArgb(34, 80, 232)
        Me.pbSprint.Size = New System.Drawing.Size(244, 6)
        Me.pbSprint.TabIndex = 9
        Me.pbSprint.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.pbSprint.Value = 60
        '
        'lblSprintPct
        '
        Me.lblSprintPct.BackColor = System.Drawing.Color.Transparent
        Me.lblSprintPct.Font = New System.Drawing.Font("Segoe UI", 6.75!)
        Me.lblSprintPct.ForeColor = System.Drawing.Color.FromArgb(133, 144, 184)
        Me.lblSprintPct.Location = New System.Drawing.Point(10, 176)
        Me.lblSprintPct.Name = "lblSprintPct"
        Me.lblSprintPct.Size = New System.Drawing.Size(244, 16)
        Me.lblSprintPct.TabIndex = 10
        Me.lblSprintPct.Text = "60% done  ·  4 days left"
        '
        'lblCycle
        '
        Me.lblCycle.BackColor = System.Drawing.Color.Transparent
        Me.lblCycle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCycle.ForeColor = System.Drawing.Color.White
        Me.lblCycle.Location = New System.Drawing.Point(18, 252)
        Me.lblCycle.Name = "lblCycle"
        Me.lblCycle.Size = New System.Drawing.Size(264, 40)
        Me.lblCycle.TabIndex = 1
        Me.lblCycle.Text = "Plan  →  Build  →  Review  →  Improve"
        Me.lblCycle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblScrum
        '
        Me.lblScrum.BackColor = System.Drawing.Color.Transparent
        Me.lblScrum.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold)
        Me.lblScrum.ForeColor = System.Drawing.Color.White
        Me.lblScrum.Location = New System.Drawing.Point(340, 16)
        Me.lblScrum.Name = "lblScrum"
        Me.lblScrum.Size = New System.Drawing.Size(440, 34)
        Me.lblScrum.TabIndex = 1
        Me.lblScrum.Text = "Scrum"
        '
        'lblScrumDesc
        '
        Me.lblScrumDesc.BackColor = System.Drawing.Color.Transparent
        Me.lblScrumDesc.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblScrumDesc.ForeColor = System.Drawing.Color.FromArgb(167, 176, 208)
        Me.lblScrumDesc.Location = New System.Drawing.Point(340, 52)
        Me.lblScrumDesc.Name = "lblScrumDesc"
        Me.lblScrumDesc.Size = New System.Drawing.Size(440, 52)
        Me.lblScrumDesc.TabIndex = 2
        Me.lblScrumDesc.Text = "An agile framework where the team works in short, fixed cycles called sprints. Each sprint delivers a working piece of the product, and the team improves after every one."
        '
        'pnlDotB1
        '
        Me.pnlDotB1.BackColor = System.Drawing.Color.Transparent
        Me.pnlDotB1.BorderRadius = 5
        Me.pnlDotB1.FillColor = System.Drawing.Color.FromArgb(92, 225, 255)
        Me.pnlDotB1.Location = New System.Drawing.Point(340, 117)
        Me.pnlDotB1.Name = "pnlDotB1"
        Me.pnlDotB1.Size = New System.Drawing.Size(10, 10)
        Me.pnlDotB1.TabIndex = 3
        '
        'lblB1Title
        '
        Me.lblB1Title.BackColor = System.Drawing.Color.Transparent
        Me.lblB1Title.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblB1Title.ForeColor = System.Drawing.Color.White
        Me.lblB1Title.Location = New System.Drawing.Point(358, 112)
        Me.lblB1Title.Name = "lblB1Title"
        Me.lblB1Title.Size = New System.Drawing.Size(422, 20)
        Me.lblB1Title.TabIndex = 4
        Me.lblB1Title.Text = "Product Backlog"
        '
        'lblB1Desc
        '
        Me.lblB1Desc.BackColor = System.Drawing.Color.Transparent
        Me.lblB1Desc.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblB1Desc.ForeColor = System.Drawing.Color.FromArgb(167, 176, 208)
        Me.lblB1Desc.Location = New System.Drawing.Point(358, 132)
        Me.lblB1Desc.Name = "lblB1Desc"
        Me.lblB1Desc.Size = New System.Drawing.Size(422, 22)
        Me.lblB1Desc.TabIndex = 5
        Me.lblB1Desc.Text = "A prioritized list of everything the product needs: features, bugs and fixes."
        '
        'pnlDotB2
        '
        Me.pnlDotB2.BackColor = System.Drawing.Color.Transparent
        Me.pnlDotB2.BorderRadius = 5
        Me.pnlDotB2.FillColor = System.Drawing.Color.FromArgb(92, 225, 255)
        Me.pnlDotB2.Location = New System.Drawing.Point(340, 167)
        Me.pnlDotB2.Name = "pnlDotB2"
        Me.pnlDotB2.Size = New System.Drawing.Size(10, 10)
        Me.pnlDotB2.TabIndex = 6
        '
        'lblB2Title
        '
        Me.lblB2Title.BackColor = System.Drawing.Color.Transparent
        Me.lblB2Title.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblB2Title.ForeColor = System.Drawing.Color.White
        Me.lblB2Title.Location = New System.Drawing.Point(358, 162)
        Me.lblB2Title.Name = "lblB2Title"
        Me.lblB2Title.Size = New System.Drawing.Size(422, 20)
        Me.lblB2Title.TabIndex = 7
        Me.lblB2Title.Text = "Sprint"
        '
        'lblB2Desc
        '
        Me.lblB2Desc.BackColor = System.Drawing.Color.Transparent
        Me.lblB2Desc.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblB2Desc.ForeColor = System.Drawing.Color.FromArgb(167, 176, 208)
        Me.lblB2Desc.Location = New System.Drawing.Point(358, 182)
        Me.lblB2Desc.Name = "lblB2Desc"
        Me.lblB2Desc.Size = New System.Drawing.Size(422, 22)
        Me.lblB2Desc.TabIndex = 8
        Me.lblB2Desc.Text = "A 1–4 week cycle where the team commits to finishing a set of backlog items."
        '
        'pnlDotB3
        '
        Me.pnlDotB3.BackColor = System.Drawing.Color.Transparent
        Me.pnlDotB3.BorderRadius = 5
        Me.pnlDotB3.FillColor = System.Drawing.Color.FromArgb(92, 225, 255)
        Me.pnlDotB3.Location = New System.Drawing.Point(340, 217)
        Me.pnlDotB3.Name = "pnlDotB3"
        Me.pnlDotB3.Size = New System.Drawing.Size(10, 10)
        Me.pnlDotB3.TabIndex = 9
        '
        'lblB3Title
        '
        Me.lblB3Title.BackColor = System.Drawing.Color.Transparent
        Me.lblB3Title.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblB3Title.ForeColor = System.Drawing.Color.White
        Me.lblB3Title.Location = New System.Drawing.Point(358, 212)
        Me.lblB3Title.Name = "lblB3Title"
        Me.lblB3Title.Size = New System.Drawing.Size(422, 20)
        Me.lblB3Title.TabIndex = 10
        Me.lblB3Title.Text = "Daily Stand-up"
        '
        'lblB3Desc
        '
        Me.lblB3Desc.BackColor = System.Drawing.Color.Transparent
        Me.lblB3Desc.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblB3Desc.ForeColor = System.Drawing.Color.FromArgb(167, 176, 208)
        Me.lblB3Desc.Location = New System.Drawing.Point(358, 232)
        Me.lblB3Desc.Name = "lblB3Desc"
        Me.lblB3Desc.Size = New System.Drawing.Size(422, 22)
        Me.lblB3Desc.TabIndex = 11
        Me.lblB3Desc.Text = "A 15-minute daily meeting: what I did, what I'll do next, and what's blocking me."
        '
        'pnlDotB4
        '
        Me.pnlDotB4.BackColor = System.Drawing.Color.Transparent
        Me.pnlDotB4.BorderRadius = 5
        Me.pnlDotB4.FillColor = System.Drawing.Color.FromArgb(92, 225, 255)
        Me.pnlDotB4.Location = New System.Drawing.Point(340, 267)
        Me.pnlDotB4.Name = "pnlDotB4"
        Me.pnlDotB4.Size = New System.Drawing.Size(10, 10)
        Me.pnlDotB4.TabIndex = 12
        '
        'lblB4Title
        '
        Me.lblB4Title.BackColor = System.Drawing.Color.Transparent
        Me.lblB4Title.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.lblB4Title.ForeColor = System.Drawing.Color.White
        Me.lblB4Title.Location = New System.Drawing.Point(358, 262)
        Me.lblB4Title.Name = "lblB4Title"
        Me.lblB4Title.Size = New System.Drawing.Size(422, 20)
        Me.lblB4Title.TabIndex = 13
        Me.lblB4Title.Text = "Sprint Review && Retrospective"
        '
        'lblB4Desc
        '
        Me.lblB4Desc.BackColor = System.Drawing.Color.Transparent
        Me.lblB4Desc.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.lblB4Desc.ForeColor = System.Drawing.Color.FromArgb(167, 176, 208)
        Me.lblB4Desc.Location = New System.Drawing.Point(358, 282)
        Me.lblB4Desc.Name = "lblB4Desc"
        Me.lblB4Desc.Size = New System.Drawing.Size(422, 22)
        Me.lblB4Desc.TabIndex = 14
        Me.lblB4Desc.Text = "Show the finished work, then talk about how to do better in the next sprint."
        '
        'lblRoles
        '
        Me.lblRoles.BackColor = System.Drawing.Color.Transparent
        Me.lblRoles.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblRoles.ForeColor = System.Drawing.Color.FromArgb(92, 225, 255)
        Me.lblRoles.Location = New System.Drawing.Point(340, 308)
        Me.lblRoles.Name = "lblRoles"
        Me.lblRoles.Size = New System.Drawing.Size(440, 20)
        Me.lblRoles.TabIndex = 15
        Me.lblRoles.Text = "Roles:  Product Owner  ·  Scrum Master  ·  Developers"
        '
        'btnBack
        '
        Me.btnBack.BorderRadius = 8
        Me.btnBack.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBack.FillColor = System.Drawing.Color.FromArgb(38, 48, 85)
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnBack.ForeColor = System.Drawing.Color.White
        Me.btnBack.HoverState.FillColor = System.Drawing.Color.FromArgb(48, 60, 105)
        Me.btnBack.Location = New System.Drawing.Point(330, 548)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(160, 42)
        Me.btnBack.TabIndex = 6
        Me.btnBack.Text = "Back"
        '
        'btnStart
        '
        Me.btnStart.BorderRadius = 8
        Me.btnStart.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStart.FillColor = System.Drawing.Color.FromArgb(34, 80, 232)
        Me.btnStart.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnStart.ForeColor = System.Drawing.Color.White
        Me.btnStart.HoverState.FillColor = System.Drawing.Color.FromArgb(58, 102, 240)
        Me.btnStart.Location = New System.Drawing.Point(510, 548)
        Me.btnStart.Name = "btnStart"
        Me.btnStart.Size = New System.Drawing.Size(160, 42)
        Me.btnStart.TabIndex = 7
        Me.btnStart.Text = "Start now"
        '
        'FrmStart
        '
        Me.AcceptButton = Me.btnStart
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(10, 15, 36)
        Me.ClientSize = New System.Drawing.Size(1000, 630)
        Me.Controls.Add(Me.btnStart)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.pnlCard)
        Me.Controls.Add(Me.lblSub)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblBrand)
        Me.Controls.Add(Me.pnlLogo)
        Me.Controls.Add(Me.pnlTitle)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FrmStart"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Jinx - Get Started"
        Me.pnlTitle.ResumeLayout(False)
        Me.pnlTitle.PerformLayout()
        Me.pnlLogo.ResumeLayout(False)
        Me.pnlTask1.ResumeLayout(False)
        Me.pnlTask2.ResumeLayout(False)
        Me.pnlTask3.ResumeLayout(False)
        Me.pnlTask4.ResumeLayout(False)
        Me.pnlTask5.ResumeLayout(False)
        Me.pnlBoard.ResumeLayout(False)
        Me.pnlArt.ResumeLayout(False)
        Me.pnlCard.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTitle As System.Windows.Forms.Panel
    Friend WithEvents cbMin As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents cbClose As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents lblBar As System.Windows.Forms.Label
    Friend WithEvents pnlDot As System.Windows.Forms.Panel
    Friend WithEvents dcMoveStart As Guna.UI2.WinForms.Guna2DragControl
    Friend WithEvents pnlLogo As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblLogo As System.Windows.Forms.Label
    Friend WithEvents lblBrand As System.Windows.Forms.Label
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSub As System.Windows.Forms.Label
    Friend WithEvents pnlCard As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlArt As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents pnlBoard As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblCol1 As System.Windows.Forms.Label
    Friend WithEvents lblCol2 As System.Windows.Forms.Label
    Friend WithEvents lblCol3 As System.Windows.Forms.Label
    Friend WithEvents pnlTask1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlBar1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlLine1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlTask2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlBar2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlLine2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlTask3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlBar3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlLine3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlTask4 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlBar4 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlLine4 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlTask5 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlBar5 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents pnlLine5 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblSprint As System.Windows.Forms.Label
    Friend WithEvents pbSprint As Guna.UI2.WinForms.Guna2ProgressBar
    Friend WithEvents lblSprintPct As System.Windows.Forms.Label
    Friend WithEvents lblCycle As System.Windows.Forms.Label
    Friend WithEvents lblScrum As System.Windows.Forms.Label
    Friend WithEvents lblScrumDesc As System.Windows.Forms.Label
    Friend WithEvents pnlDotB1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblB1Title As System.Windows.Forms.Label
    Friend WithEvents lblB1Desc As System.Windows.Forms.Label
    Friend WithEvents pnlDotB2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblB2Title As System.Windows.Forms.Label
    Friend WithEvents lblB2Desc As System.Windows.Forms.Label
    Friend WithEvents pnlDotB3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblB3Title As System.Windows.Forms.Label
    Friend WithEvents lblB3Desc As System.Windows.Forms.Label
    Friend WithEvents pnlDotB4 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblB4Title As System.Windows.Forms.Label
    Friend WithEvents lblB4Desc As System.Windows.Forms.Label
    Friend WithEvents lblRoles As System.Windows.Forms.Label
    Friend WithEvents btnBack As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnStart As Guna.UI2.WinForms.Guna2Button
End Class
