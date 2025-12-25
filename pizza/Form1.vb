Public Class Form1



    Private Sub commander_Click(sender As Object, e As EventArgs) Handles commander.Click
        Dim commande As String = ""
        If rpizza.Checked Then
            commande = "pizza"
        ElseIf rburger.Checked Then
            commande = "birger"
        ElseIf rpates.Checked Then
            commande = "pates"
        Else
            ErrorProvider1.SetError(grp1, "veuiller selectionnner quelque chose")




        End If
        For Each ctrl In grp2.Controls
            If ctrl.checked Then
                commande = commande + ctrl.Text
            End If
        Next


        Dim boisson As String = list.Text
        commande = commande + boisson
        res.Text = commande



    End Sub
End Class
