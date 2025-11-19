Public Class Compra
    Public Property IdCompra As Integer
    Public Property IdUsuario As Integer?
    Public Property IdProveedor As Integer?
    Public Property TipoDocumento As String
    Public Property NumeroDocumento As String
    Public Property MontoTotal As Decimal?
    Public Property FechaRegistro As DateTime?
    Public Overridable Property T_Usuario As Usuario
    Public Overridable Property T_Proveedor As Proveedor
End Class
