Public Class Form1
    Private Sub TNombre_TextChanged(sender As Object, e As EventArgs) Handles TNombre.TextChanged

    End Sub

    Private Sub TDni_TextChanged(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TDni.TextChanged
        If Not IsNumeric(Me.TDni.Text) Then
            e.Cancel = True
            MessageBox.Show("Se requiere un número")
        End If
    End Sub
End Class
