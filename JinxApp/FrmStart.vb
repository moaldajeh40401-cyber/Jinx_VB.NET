Public Class FrmStart


    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        FrmLogin.Show()
        Me.Hide()
    End Sub


    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        MessageBox.Show("Your Scrum board is coming next!", "Jinx")
    End Sub


    Private Sub FrmStart_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

End Class
