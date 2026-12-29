Public Class FrmSplash

    Private Sub FrmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pbLoading.Value = 0
        tmrSplash.Start()          ' start the clock
    End Sub

    ' Runs every 30 milliseconds
    Private Sub tmrSplash_Tick(sender As Object, e As EventArgs) Handles tmrSplash.Tick
        pbLoading.Value += 1       ' fill the bar a little

        If pbLoading.Value >= pbLoading.Maximum Then
            tmrSplash.Stop()       ' stop the clock
            FrmLogin.Show()        ' open Login
            Me.Hide()              ' hide the splash
        End If
    End Sub

End Class
