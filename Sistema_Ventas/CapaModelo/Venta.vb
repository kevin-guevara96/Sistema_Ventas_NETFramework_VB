Public Class Venta
    Public Property IdVenta As Integer
    Public Property IdUsuario As Integer?
    Public Property TipoDocumento As String
    Public Property NumeroDocumento As String
    Public Property DocumentoDocumento As String
    Public Property NombreCliente As String
    Public Property MontoPago As Decimal?
    Public Property MontoCambio As Decimal?
    Public Property MontoTotal As Decimal?
    Public Property FechaRegistro As DateTime?
    Public Overridable Property T_Usuario As Usuario
End Class
