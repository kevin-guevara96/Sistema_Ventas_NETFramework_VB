Public Class Producto
    Public Property IdProducto As Integer
    Public Property Codigo As String
    Public Property Nombre As String
    Public Property Descripcion As String
    Public Property IdCategoria As Integer?
    Public Property Stock As Integer
    Public Property PrecioCompra As Decimal?
    Public Property PrecioVenta As Decimal?
    Public Property Estado As Boolean?
    Public Overridable Property T_Categoria As Categoria
End Class
