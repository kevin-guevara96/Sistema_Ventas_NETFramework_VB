Imports CapaModelo
Imports FontAwesome.Sharp

Public Class Inicio

    Private Shared usuarioAcutal As New Usuario()
    Private Shared menuActivo As IconMenuItem = Nothing
    Private Shared formularioActivo As Form = Nothing

    Sub New(usuario As Usuario)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        usuarioAcutal = usuario
    End Sub

    Private Sub Inicio_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim form As New Login()

        form.Show()
    End Sub

    Private Sub Inicio_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUsuario.Text = usuarioAcutal.NombreCompleto
    End Sub

    Private Sub AbrirFormulario(ByVal menu As IconMenuItem, ByVal formulario As Form)

        If (menuActivo IsNot Nothing) Then

            menuActivo.BackColor = Color.White

        End If

        menu.BackColor = Color.Silver
        menuActivo = menu

        If (formularioActivo IsNot Nothing) Then

            formularioActivo.Close()

        End If

        formularioActivo = formulario
        formulario.FormBorderStyle = FormBorderStyle.None
        formulario.TopLevel = False
        formulario.Dock = DockStyle.Fill
        formulario.BackColor = SystemColors.MenuHighlight

        contenedor.Controls.Add(formulario)

        formulario.Show()

    End Sub

    Private Sub menuUsuarios_Click(sender As Object, e As EventArgs) Handles menuUsuarios.Click

        AbrirFormulario(TryCast(sender, IconMenuItem), New frmUsuarios())

    End Sub

    Private Sub subMenuCategoria_Click(sender As Object, e As EventArgs) Handles subMenuCategoria.Click
        AbrirFormulario(menuMantenedor, New frmCategoria())
    End Sub

    Private Sub subMenuProducto_Click(sender As Object, e As EventArgs) Handles subMenuProducto.Click
        AbrirFormulario(menuMantenedor, New frmProducto())
    End Sub

    Private Sub subMenuRegistrarVenta_Click(sender As Object, e As EventArgs) Handles subMenuRegistrarVenta.Click
        AbrirFormulario(menuVentas, New frmVentas())
    End Sub

    Private Sub subMenuVerDetalleVenta_Click(sender As Object, e As EventArgs) Handles subMenuVerDetalleVenta.Click
        AbrirFormulario(menuVentas, New frmDetalleVenta())
    End Sub

    Private Sub subMenuRegistrarCompra_Click(sender As Object, e As EventArgs) Handles subMenuRegistrarCompra.Click
        AbrirFormulario(menuCompras, New frmCompras())
    End Sub

    Private Sub subMenuVerDetalleCompra_Click(sender As Object, e As EventArgs) Handles subMenuVerDetalleCompra.Click
        AbrirFormulario(menuCompras, New frmDetalleCompra())
    End Sub

    Private Sub menuClientes_Click(sender As Object, e As EventArgs) Handles menuClientes.Click
        AbrirFormulario(TryCast(sender, IconMenuItem), New frmClientes())
    End Sub

    Private Sub menuProveedores_Click(sender As Object, e As EventArgs) Handles menuProveedores.Click
        AbrirFormulario(TryCast(sender, IconMenuItem), New frmProveedores())
    End Sub

    Private Sub menuReportes_Click(sender As Object, e As EventArgs) Handles menuReportes.Click
        AbrirFormulario(TryCast(sender, IconMenuItem), New frmReportes())
    End Sub
End Class
