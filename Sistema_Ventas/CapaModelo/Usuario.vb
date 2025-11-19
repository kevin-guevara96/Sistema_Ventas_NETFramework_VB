Public Class Usuario
    Public Property IdUsuario As Integer
    Public Property Documento As String
    Public Property NombreCompleto As String
    Public Property Correo As String
    Public Property Clave As String
    Public Property IdRol As Integer?
    Public Property Estado As Boolean?
    Public Property FechaRegistro As DateTime?
    Public Overridable Property T_Rol As Rol
End Class
