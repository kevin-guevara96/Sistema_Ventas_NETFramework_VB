Imports System.Configuration

Public Class Conexion
    Public Shared cadenaConexicon As String = ConfigurationManager.ConnectionStrings("cadena_conexion").ToString()
End Class
