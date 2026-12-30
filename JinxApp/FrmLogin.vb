Imports System.Data.SqlClient
Public Class FrmLogin
    'connection string for malik =" Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=JinxDB;Integrated Security=True"'
    'connection string for dajeh = "Data Source=localhost;Initial Catalog=jinxDB;Integrated Security=True;TrustServerCertificate=True;"'
    Private connString As String =
    "Data Source=localhost;Initial Catalog=jinxDB;Integrated Security=True;TrustServerCertificate=True;"
    Private Sub lblLinkToRegister_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblLinkToRegister.LinkClicked
        FrmRegister.Show()
        Me.Hide()


    End Sub

    Private Sub btnSignIn_Click(sender As Object, e As EventArgs) Handles btnSignIn.Click
        Dim strUsername, strUserPassword As String

        If String.IsNullOrEmpty(txtEmail.Text.Trim()) Then
            MessageBox.Show("Please enter your email!", "Error Login")
            txtEmail.Focus()
            Exit Sub
        Else
            strUsername = txtEmail.Text.Trim()
        End If

        If Not strUsername.Contains("@") Then
            MessageBox.Show("Please enter a valid email!", "Error Login")
            txtEmail.Focus()
            Exit Sub
        End If

        If String.IsNullOrEmpty(txtPwd.Text) Then
            MessageBox.Show("Please enter your password!", "Error Login")
            txtPwd.Focus()
            Exit Sub
        Else
            strUserPassword = txtPwd.Text
        End If

        Try
            Using conn As New SqlConnection(connString)
                Dim sql As String = "SELECT FullName FROM Users WHERE Email = @Email AND Password = @Pwd"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@Email", strUsername)
                    cmd.Parameters.AddWithValue("@Pwd", strUserPassword)
                    conn.Open()
                    Dim result As Object = cmd.ExecuteScalar()

                    If result Is Nothing Then
                        MessageBox.Show("Wrong email or password!", "Error Login")
                        txtPwd.Clear()
                        txtPwd.Focus()
                    Else
                        Me.Hide()
                        FrmWelcome.Show()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error")
        End Try
    End Sub

    Private Sub lblLinkForgotPwd_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblLinkForgotPwd.LinkClicked
        MessageBox.Show("Please contact your admin to reset your password.", "Forgot Password")
    End Sub

    Private Sub txtPwd_IconRightClick(sender As Object, e As EventArgs) Handles txtPwd.IconRightClick
        txtPwd.UseSystemPasswordChar = Not txtPwd.UseSystemPasswordChar
    End Sub

    Private Sub pnlLogin_Paint(sender As Object, e As PaintEventArgs) Handles pnlLogin.Paint

    End Sub
    ' Closing Login closes the whole program (the splash is only hidden)
    Private Sub FrmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub
End Class
