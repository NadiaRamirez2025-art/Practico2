Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Private Sub TDni_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TDni.KeyPress
        e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar)
        If Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            MsgBox("Solo Puede digitar numeros")
        End If

    End Sub

    Private Sub TNombre_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TNombre.KeyPress
        If Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
            MsgBox("Solo puede digitar letras")
        End If
    End Sub

    Private Sub TApellido_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TApellido.KeyPress

        If Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
            MsgBox("Solo puede digitar letras")
        End If
    End Sub

    Private Sub TGuardar_Click(sender As Object, e As EventArgs) Handles TGuardar.Click
        Dim ask As MsgBoxResult

        If TDni.Text <> "" And TNombre.Text <> "" And TApellido.Text <> "" Then
            ask = MsgBox("¿Seguro que desea insertar un nuevo Cliente?",
                     MsgBoxStyle.Question Or MsgBoxStyle.YesNo Or MsgBoxStyle.DefaultButton1,
                     "Confirmar Inserción")
            If ask = MsgBoxResult.Yes Then

                MsgBox("El Cliente insertado: " & TNombre.Text & " " & TApellido.Text, MsgBoxStyle.Information, "se inserto Correctamente")
            End If
        Else
            MsgBox("Debe completar todos los campos antes de guardar.",
               MsgBoxStyle.Critical, "Campos incompletos")
        End If

        'CAMBIA EL NOMBRE EN LABEL DE MODIFICA
        Dim Actualizacion As String
        Actualizacion = TNombre.Text & " " & TApellido.Text
        LModificar.Text = Actualizacion
    End Sub

    Private Sub TEliminar_Click(sender As Object, e As EventArgs) Handles TEliminar.Click
        Dim ask As MsgBoxResult

        If TDni.Text <> "" And TNombre.Text <> "" And TApellido.Text <> "" Then
            ask = MsgBox("Está a punto de eliminar el Cliente " & TNombre.Text & " " & TApellido.Text,
                 MsgBoxStyle.Question Or MsgBoxStyle.YesNo Or MsgBoxStyle.Exclamation,
                 "Confirmar Eliminación")
            TNombre.Clear()
            TApellido.Clear()
            TDni.Clear()
            LModificar.Text = String.Empty

            If ask = MsgBoxResult.Yes Then
                MsgBox("El Cliente: " & TNombre.Text & " se eliminó Correctamente",
               MsgBoxStyle.Information, "Eliminado")
            End If
        End If



    End Sub

    Private Sub TDni_TextChanged(sender As Object, e As EventArgs) Handles TDni.TextChanged

    End Sub
End Class
