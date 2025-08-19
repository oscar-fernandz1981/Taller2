Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles LModificar.Click

    End Sub

    Private Sub TNombre_TextChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TNombre.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsWhiteSpace(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TApellido_TextChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TApellido.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsWhiteSpace(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TDni_TextChanged(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TDni.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub BGuardar_Click(sender As Object, e As EventArgs) Handles BGuardar.Click
        Dim ask As MsgBoxResult

        ask = MsgBox("¿Seguro que desea insertar un nuevo cliente?", MsgBoxStyle.YesNo, "confirmar insercion")
        If ask = MsgBoxResult.Yes Then
            If TDni.Text = "" Or TNombre.Text = "" Or TApellido.Text = "" Then
                MsgBox("Debe ingresar todos los datos", MsgBoxStyle.Critical, "Error")

            ElseIf IsNumeric(TNombre.Text) Or IsNumeric(TApellido.Text) Then
                MsgBox("Por favor ingresar solo letras en campos nombre y apellido")

            ElseIf Not IsNumeric(TDni.Text) Then
                MsgBox("Por favor ingresar valor numérico")

            Else
                LModificar.Text = $"{TNombre.Text} {TApellido.Text}"

                MsgBox("El cliente " & $"{LModificar.Text}" & " se registró")
            End If
        End If

    End Sub

    Private Sub BEliminar_Click(sender As Object, e As EventArgs) Handles BEliminar.Click
        If (LModificar.Text = "Modificar") Or (LModificar.Text = "") Then
            MsgBox("No Existe Cliente", MsgBoxStyle.Information, "Aviso")
        Else

            Dim ask As MsgBoxResult = MsgBox("Está apunto de eliminar el cliente: " & $"{LModificar.Text}", MsgBoxStyle.Exclamation Or MsgBoxStyle.YesNo Or MsgBoxStyle.DefaultButton2, "Confirmar eliminación")

            If ask = MsgBoxResult.Yes Then
                MsgBox("El Cliente: " & $"{LModificar.Text}" & " se eliminó correctamente")
                TDni.Clear()
                TNombre.Clear()
                TApellido.Clear()
                LModificar.Text = "Modificar"
            End If
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
