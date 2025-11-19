<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Inicio
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.menu = New System.Windows.Forms.MenuStrip()
        Me.menuUsuarios = New FontAwesome.Sharp.IconMenuItem()
        Me.menuMantenedor = New FontAwesome.Sharp.IconMenuItem()
        Me.subMenuCategoria = New FontAwesome.Sharp.IconMenuItem()
        Me.subMenuProducto = New FontAwesome.Sharp.IconMenuItem()
        Me.menuVentas = New FontAwesome.Sharp.IconMenuItem()
        Me.menuCompras = New FontAwesome.Sharp.IconMenuItem()
        Me.menuClientes = New FontAwesome.Sharp.IconMenuItem()
        Me.menuProveedores = New FontAwesome.Sharp.IconMenuItem()
        Me.menuReportes = New FontAwesome.Sharp.IconMenuItem()
        Me.menuAcercaDe = New FontAwesome.Sharp.IconMenuItem()
        Me.menuTitulo = New System.Windows.Forms.MenuStrip()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblUsuario = New System.Windows.Forms.Label()
        Me.contenedor = New System.Windows.Forms.Panel()
        Me.subMenuRegistrarVenta = New FontAwesome.Sharp.IconMenuItem()
        Me.subMenuVerDetalleVenta = New FontAwesome.Sharp.IconMenuItem()
        Me.subMenuRegistrarCompra = New FontAwesome.Sharp.IconMenuItem()
        Me.subMenuVerDetalleCompra = New FontAwesome.Sharp.IconMenuItem()
        Me.menu.SuspendLayout()
        Me.SuspendLayout()
        '
        'menu
        '
        Me.menu.BackColor = System.Drawing.Color.White
        Me.menu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.menuUsuarios, Me.menuMantenedor, Me.menuVentas, Me.menuCompras, Me.menuClientes, Me.menuProveedores, Me.menuReportes, Me.menuAcercaDe})
        Me.menu.Location = New System.Drawing.Point(0, 66)
        Me.menu.Name = "menu"
        Me.menu.Size = New System.Drawing.Size(1175, 73)
        Me.menu.TabIndex = 0
        Me.menu.Text = "MenuStrip1"
        '
        'menuUsuarios
        '
        Me.menuUsuarios.AutoSize = False
        Me.menuUsuarios.BackColor = System.Drawing.Color.White
        Me.menuUsuarios.IconChar = FontAwesome.Sharp.IconChar.UsersGear
        Me.menuUsuarios.IconColor = System.Drawing.Color.Black
        Me.menuUsuarios.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.menuUsuarios.IconSize = 50
        Me.menuUsuarios.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.menuUsuarios.Name = "menuUsuarios"
        Me.menuUsuarios.Size = New System.Drawing.Size(80, 69)
        Me.menuUsuarios.Text = "Usuarios"
        Me.menuUsuarios.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'menuMantenedor
        '
        Me.menuMantenedor.AutoSize = False
        Me.menuMantenedor.BackColor = System.Drawing.Color.White
        Me.menuMantenedor.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.subMenuCategoria, Me.subMenuProducto})
        Me.menuMantenedor.IconChar = FontAwesome.Sharp.IconChar.Toolbox
        Me.menuMantenedor.IconColor = System.Drawing.Color.Black
        Me.menuMantenedor.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.menuMantenedor.IconSize = 50
        Me.menuMantenedor.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.menuMantenedor.Name = "menuMantenedor"
        Me.menuMantenedor.Size = New System.Drawing.Size(80, 69)
        Me.menuMantenedor.Text = "Mantenedor"
        Me.menuMantenedor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'subMenuCategoria
        '
        Me.subMenuCategoria.IconChar = FontAwesome.Sharp.IconChar.None
        Me.subMenuCategoria.IconColor = System.Drawing.Color.Black
        Me.subMenuCategoria.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.subMenuCategoria.Name = "subMenuCategoria"
        Me.subMenuCategoria.Size = New System.Drawing.Size(125, 22)
        Me.subMenuCategoria.Text = "Categoría"
        '
        'subMenuProducto
        '
        Me.subMenuProducto.IconChar = FontAwesome.Sharp.IconChar.None
        Me.subMenuProducto.IconColor = System.Drawing.Color.Black
        Me.subMenuProducto.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.subMenuProducto.Name = "subMenuProducto"
        Me.subMenuProducto.Size = New System.Drawing.Size(125, 22)
        Me.subMenuProducto.Text = "Producto"
        '
        'menuVentas
        '
        Me.menuVentas.AutoSize = False
        Me.menuVentas.BackColor = System.Drawing.Color.White
        Me.menuVentas.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.subMenuRegistrarVenta, Me.subMenuVerDetalleVenta})
        Me.menuVentas.IconChar = FontAwesome.Sharp.IconChar.Tags
        Me.menuVentas.IconColor = System.Drawing.Color.Black
        Me.menuVentas.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.menuVentas.IconSize = 50
        Me.menuVentas.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.menuVentas.Name = "menuVentas"
        Me.menuVentas.Size = New System.Drawing.Size(80, 69)
        Me.menuVentas.Text = "Ventas"
        Me.menuVentas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'menuCompras
        '
        Me.menuCompras.AutoSize = False
        Me.menuCompras.BackColor = System.Drawing.Color.White
        Me.menuCompras.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.subMenuRegistrarCompra, Me.subMenuVerDetalleCompra})
        Me.menuCompras.IconChar = FontAwesome.Sharp.IconChar.DollyFlatbed
        Me.menuCompras.IconColor = System.Drawing.Color.Black
        Me.menuCompras.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.menuCompras.IconSize = 50
        Me.menuCompras.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.menuCompras.Name = "menuCompras"
        Me.menuCompras.Size = New System.Drawing.Size(80, 69)
        Me.menuCompras.Text = "Compras"
        Me.menuCompras.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'menuClientes
        '
        Me.menuClientes.AutoSize = False
        Me.menuClientes.BackColor = System.Drawing.Color.White
        Me.menuClientes.IconChar = FontAwesome.Sharp.IconChar.UsersBetweenLines
        Me.menuClientes.IconColor = System.Drawing.Color.Black
        Me.menuClientes.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.menuClientes.IconSize = 50
        Me.menuClientes.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.menuClientes.Name = "menuClientes"
        Me.menuClientes.Size = New System.Drawing.Size(80, 69)
        Me.menuClientes.Text = "Clientes"
        Me.menuClientes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'menuProveedores
        '
        Me.menuProveedores.AutoSize = False
        Me.menuProveedores.BackColor = System.Drawing.Color.White
        Me.menuProveedores.IconChar = FontAwesome.Sharp.IconChar.AddressCard
        Me.menuProveedores.IconColor = System.Drawing.Color.Black
        Me.menuProveedores.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.menuProveedores.IconSize = 50
        Me.menuProveedores.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.menuProveedores.Name = "menuProveedores"
        Me.menuProveedores.Size = New System.Drawing.Size(80, 69)
        Me.menuProveedores.Text = "Proveedores"
        Me.menuProveedores.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'menuReportes
        '
        Me.menuReportes.AutoSize = False
        Me.menuReportes.BackColor = System.Drawing.Color.White
        Me.menuReportes.IconChar = FontAwesome.Sharp.IconChar.ChartBar
        Me.menuReportes.IconColor = System.Drawing.Color.Black
        Me.menuReportes.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.menuReportes.IconSize = 50
        Me.menuReportes.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.menuReportes.Name = "menuReportes"
        Me.menuReportes.Size = New System.Drawing.Size(80, 69)
        Me.menuReportes.Text = "Reportes"
        Me.menuReportes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'menuAcercaDe
        '
        Me.menuAcercaDe.AutoSize = False
        Me.menuAcercaDe.BackColor = System.Drawing.Color.White
        Me.menuAcercaDe.IconChar = FontAwesome.Sharp.IconChar.CircleInfo
        Me.menuAcercaDe.IconColor = System.Drawing.Color.Black
        Me.menuAcercaDe.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.menuAcercaDe.IconSize = 50
        Me.menuAcercaDe.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.menuAcercaDe.Name = "menuAcercaDe"
        Me.menuAcercaDe.Size = New System.Drawing.Size(80, 69)
        Me.menuAcercaDe.Text = "Acerca de"
        Me.menuAcercaDe.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'menuTitulo
        '
        Me.menuTitulo.AutoSize = False
        Me.menuTitulo.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.menuTitulo.Location = New System.Drawing.Point(0, 0)
        Me.menuTitulo.Name = "menuTitulo"
        Me.menuTitulo.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.menuTitulo.Size = New System.Drawing.Size(1175, 66)
        Me.menuTitulo.TabIndex = 1
        Me.menuTitulo.Text = "MenuStrip2"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(12, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(241, 31)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Sistema de Ventas"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(901, 34)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 15)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Usuario:"
        '
        'lblUsuario
        '
        Me.lblUsuario.AutoSize = True
        Me.lblUsuario.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.lblUsuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsuario.ForeColor = System.Drawing.Color.White
        Me.lblUsuario.Location = New System.Drawing.Point(950, 34)
        Me.lblUsuario.Name = "lblUsuario"
        Me.lblUsuario.Size = New System.Drawing.Size(73, 15)
        Me.lblUsuario.TabIndex = 4
        Me.lblUsuario.Text = "lblUsuario"
        '
        'contenedor
        '
        Me.contenedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.contenedor.Location = New System.Drawing.Point(0, 139)
        Me.contenedor.Name = "contenedor"
        Me.contenedor.Size = New System.Drawing.Size(1175, 720)
        Me.contenedor.TabIndex = 5
        '
        'subMenuRegistrarVenta
        '
        Me.subMenuRegistrarVenta.IconChar = FontAwesome.Sharp.IconChar.None
        Me.subMenuRegistrarVenta.IconColor = System.Drawing.Color.Black
        Me.subMenuRegistrarVenta.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.subMenuRegistrarVenta.Name = "subMenuRegistrarVenta"
        Me.subMenuRegistrarVenta.Size = New System.Drawing.Size(180, 22)
        Me.subMenuRegistrarVenta.Text = "Registrar"
        '
        'subMenuVerDetalleVenta
        '
        Me.subMenuVerDetalleVenta.IconChar = FontAwesome.Sharp.IconChar.None
        Me.subMenuVerDetalleVenta.IconColor = System.Drawing.Color.Black
        Me.subMenuVerDetalleVenta.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.subMenuVerDetalleVenta.Name = "subMenuVerDetalleVenta"
        Me.subMenuVerDetalleVenta.Size = New System.Drawing.Size(180, 22)
        Me.subMenuVerDetalleVenta.Text = "Ver Detalle"
        '
        'subMenuRegistrarCompra
        '
        Me.subMenuRegistrarCompra.IconChar = FontAwesome.Sharp.IconChar.None
        Me.subMenuRegistrarCompra.IconColor = System.Drawing.Color.Black
        Me.subMenuRegistrarCompra.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.subMenuRegistrarCompra.Name = "subMenuRegistrarCompra"
        Me.subMenuRegistrarCompra.Size = New System.Drawing.Size(180, 22)
        Me.subMenuRegistrarCompra.Text = "Registrar"
        '
        'subMenuVerDetalleCompra
        '
        Me.subMenuVerDetalleCompra.IconChar = FontAwesome.Sharp.IconChar.None
        Me.subMenuVerDetalleCompra.IconColor = System.Drawing.Color.Black
        Me.subMenuVerDetalleCompra.IconFont = FontAwesome.Sharp.IconFont.[Auto]
        Me.subMenuVerDetalleCompra.Name = "subMenuVerDetalleCompra"
        Me.subMenuVerDetalleCompra.Size = New System.Drawing.Size(180, 22)
        Me.subMenuVerDetalleCompra.Text = "Ver Detalle"
        '
        'Inicio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1175, 859)
        Me.Controls.Add(Me.contenedor)
        Me.Controls.Add(Me.lblUsuario)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.menu)
        Me.Controls.Add(Me.menuTitulo)
        Me.MainMenuStrip = Me.menu
        Me.Name = "Inicio"
        Me.Text = "Form1"
        Me.menu.ResumeLayout(False)
        Me.menu.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents menu As MenuStrip
    Friend WithEvents menuTitulo As MenuStrip
    Friend WithEvents menuAcercaDe As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents menuUsuarios As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents menuMantenedor As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents menuVentas As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents menuCompras As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents menuClientes As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents menuProveedores As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents menuReportes As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents Label2 As Label
    Friend WithEvents lblUsuario As Label
    Friend WithEvents subMenuCategoria As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents subMenuProducto As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents contenedor As Panel
    Friend WithEvents subMenuRegistrarVenta As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents subMenuVerDetalleVenta As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents subMenuRegistrarCompra As FontAwesome.Sharp.IconMenuItem
    Friend WithEvents subMenuVerDetalleCompra As FontAwesome.Sharp.IconMenuItem
End Class
