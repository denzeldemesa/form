Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        djdemesa.Label4.Text = TextBox1.Text
        djdemesa.Label3.Text = TextBox2.Text
        Me.Hide()
        djdemesa.Show()


    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub
End Class
