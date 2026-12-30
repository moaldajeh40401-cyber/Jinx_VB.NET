Imports System.Data.SqlClient
Public Class FrmRegister
    'connection string for malik =" Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=JinxDB;Integrated Security=True"'
    'connection string for dajeh = "Data Source=localhost;Initial Catalog=jinxDB;Integrated Security=True;TrustServerCertificate=True;"'
    Private connString As String =
    "Data Source=localhost;Initial Catalog=jinxDB;Integrated Security=True;TrustServerCertificate=True;"
    Private Sub pnlRegister_Paint(sender As Object, e As PaintEventArgs) Handles pnlRegister.Paint

    End Sub

    Private Sub lblLinkToLogin_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblLinkToLogin.LinkClicked
        FrmLogin.Show()
        Me.Hide()

    End Sub
    Private Sub FrmRegister_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

    Private Sub btnCreateAcc_Click(sender As Object, e As EventArgs) Handles btnCreateAcc.Click
        Dim strName, strEmail, strPassword, strRole As String

        If String.IsNullOrEmpty(txtRegName.Text.Trim()) Then
            MessageBox.Show("Please enter your full name!", "Error Register")
            txtRegName.Focus()
            Exit Sub
        Else
            strName = txtRegName.Text.Trim()
        End If

        If String.IsNullOrEmpty(txtRegEmail.Text.Trim()) Then
            MessageBox.Show("Please enter your email!", "Error Register")
            txtRegEmail.Focus()
            Exit Sub
        Else
            strEmail = txtRegEmail.Text.Trim()
        End If

        If Not strEmail.Contains("@") Then
            MessageBox.Show("Please enter a valid email!", "Error Register")
            txtRegEmail.Focus()
            Exit Sub
        End If

        If txtRegPwd.Text.Length < 8 Then
            MessageBox.Show("Password must be at least 8 characters!", "Error Register")
            txtRegPwd.Focus()
            Exit Sub
        Else
            strPassword = txtRegPwd.Text
        End If

        If cbRole.SelectedIndex = -1 Then
            MessageBox.Show("Please choose your role!", "Error Register")
            cbRole.Focus()
            Exit Sub
        Else
            strRole = cbRole.Text
        End If

        If Not checkTerms.Checked Then
            MessageBox.Show("You must agree to the Terms and Privacy Policy!", "Error Register")
            Exit Sub
        End If

        Try
            Using conn As New SqlConnection(connString)
                conn.Open()

                Dim sqlCheck As String = "SELECT COUNT(*) FROM Users WHERE Email = @Email"
                Using cmdCheck As New SqlCommand(sqlCheck, conn)
                    cmdCheck.Parameters.AddWithValue("@Email", strEmail)
                    Dim count As Integer = CInt(cmdCheck.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("This email is already registered!", "Error Register")
                        txtRegEmail.Focus()
                        Exit Sub
                    End If
                End Using

                Dim sqlInsert As String = "INSERT INTO Users (FullName, Email, password, Role) VALUES (@Name, @Email, @Pwd, @Role)"
                Using cmdInsert As New SqlCommand(sqlInsert, conn)
                    cmdInsert.Parameters.AddWithValue("@Name", strName)
                    cmdInsert.Parameters.AddWithValue("@Email", strEmail)
                    cmdInsert.Parameters.AddWithValue("@Pwd", strPassword)
                    cmdInsert.Parameters.AddWithValue("@Role", strRole)
                    cmdInsert.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Account created! You can sign in now.", "Jinx")
            txtRegName.Clear()
            txtRegEmail.Clear()
            txtRegPwd.Clear()
            cbRole.SelectedIndex = -1
            FrmLogin.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error")
        End Try
    End Sub

    Private Sub txtRegPwd_IconRightClick(sender As Object, e As EventArgs) Handles txtRegPwd.IconRightClick
        txtRegPwd.UseSystemPasswordChar = Not txtRegPwd.UseSystemPasswordChar
    End Sub

    Private Sub linkLblTerms_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkLblTerms.LinkClicked
        FrmTerms.Show()
        Me.Hide()



    End Sub

    Private Sub linkLblPrivacy_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkLblPrivacy.LinkClicked
        frmPrivacy.Show()
        Me.Hide()

    End Sub
End Class