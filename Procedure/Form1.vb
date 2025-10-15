Public Class Form1
    Private random As New Random() ' Generatore di numeri casuali

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = My.Application.Info.Version.ToString
        Label2.Text = My.Application.Info.Copyright.ToString
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = 100
        ProgressBar1.Value = 0
        Timer1.Interval = 47 ' Imposta un intervallo per il timer
        Timer1.Start() ' Avvia il timer
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ' Incremento casuale più piccolo per una progressione più lenta e precisa
        Dim increment As Integer = random.Next(1, 3)
        ProgressBar1.Value = Math.Min(ProgressBar1.Value + increment, ProgressBar1.Maximum)

        If ProgressBar1.Value >= 33 Then
            PictureBox6.Visible = True
            Label3.Visible = True
        End If
        If ProgressBar1.Value >= 66 Then
            PictureBox7.Visible = True
            Label4.Visible = True
        End If
        If ProgressBar1.Value >= 100 Then
            PictureBox8.Visible = True
            Label5.Visible = True
        End If
        If ProgressBar1.Value >= 100 Then
            PictureBox9.Visible = True
        End If

        ' Se il valore della progress bar è esattamente 100, ferma il timer e avvia Main
        If ProgressBar1.Value >= ProgressBar1.Maximum Then
            Timer1.Stop() ' Ferma il timer
            Label3.ForeColor = Color.Black
            Label4.ForeColor = Color.Black
            Label5.ForeColor = Color.Black

            ' Nasconde il Form1 e mostra il Main form
            'Dim mainForm As New Main()
            'mainForm.Show()
            'Me.Hide()
        End If
    End Sub

    Private Sub PictureBox9_Click(sender As Object, e As EventArgs) Handles PictureBox9.Click
        Me.Close()
    End Sub

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
        If Timer1.Enabled = False Then
            Main.Show()
        End If
    End Sub

    Private Sub PictureBox7_Click(sender As Object, e As EventArgs) Handles PictureBox7.Click
        If Timer1.Enabled = False Then
            NuovoTSO.Show()
        End If
    End Sub
End Class
