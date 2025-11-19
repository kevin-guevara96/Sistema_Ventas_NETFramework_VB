Public Class DetalleVenta
    Public Property IdDetalleVenta As Integer
    Public Property IdVenta As Integer?
    Public Property IdProducto As Integer?
    Public Property PrecioVenta As Decimal?
    Public Property Cantidad As Integer?
    Public Property SubTotal As Decimal?
    Public Property FechaRegistro As DateTime?
    Public Overridable Property T_Producto As Producto
    Public Overridable Property T_Venta As Venta
End Class
