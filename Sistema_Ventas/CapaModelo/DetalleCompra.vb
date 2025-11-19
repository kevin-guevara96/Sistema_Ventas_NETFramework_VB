Public Class DetalleCompra
    Public Property IdDetalleCompra As Integer
    Public Property IdCompra As Integer?
    Public Property IdProducto As Integer?
    Public Property PrecioCompra As Decimal?
    Public Property PrecioVenta As Decimal?
    Public Property Cantidad As Integer?
    Public Property MontoTotal As Decimal?
    Public Property FechaRegistro As DateTime?
    Public Overridable Property T_Compra As Compra
    Public Overridable Property T_Producto As Producto
End Class
