Public Class ChangingColor
    Private Sub BlueRadioButton_CheckedChanged(sender As Object, e As EventArgs) Handles BlueRadioButton.CheckedChanged
        Me.BackColor = Color.Blue
    End Sub
    Private Sub BeigeRadioButton_CheckedChanged(sender As Object, e As EventArgs) Handles BeigeRadioButton.CheckedChanged
        Me.BackColor = Color.Beige
    End Sub
    Private Sub YellowRadioButton_CheckedChanged(sender As Object, e As EventArgs) Handles YellowRadioButton.CheckedChanged
        Me.BackColor = Color.Yellow
    End Sub
    Private Sub GrayRadioButton_CheckedChanged(sender As Object, e As EventArgs) Handles GrayRadioButton.CheckedChanged
        Me.BackColor = Color.Gray
    End Sub
    Private Sub BlackRadioButton_CheckedChanged(sender As Object, e As EventArgs) Handles BlackRadioButton.CheckedChanged
        Me.ForeColor = Color.Black
    End Sub
    Private Sub WhiteRadioButton_CheckedChanged(sender As Object, e As EventArgs) Handles WhiteRadioButton.CheckedChanged
        Me.ForeColor = Color.White
    End Sub
End Class
