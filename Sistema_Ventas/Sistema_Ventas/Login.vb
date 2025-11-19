Imports CapaNegocio

Public Class Login
    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Close()
    End Sub

    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        Dim usuario = New CN_Usuario().Listar().Find(Function(u) u.Documento = txtDocumento.Text And u.Clave = txtClave.Text)

        If (usuario IsNot Nothing) Then

            Dim formInicio As New Inicio(usuario)
            formInicio.Show()
            Me.Hide()

        Else

            MessageBox.Show("No se encontró el usuario", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        End If

    End Sub

    Private Sub Login_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        txtDocumento.Text = String.Empty

        txtClave.Text = String.Empty

    End Sub
End Class