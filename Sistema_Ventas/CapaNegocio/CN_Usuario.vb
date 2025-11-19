Imports CapaDatos
Imports CapaModelo

Public Class CN_Usuario

    Private cd_Usuario As New CD_Usuario()

    Public Function Listar() As List(Of Usuario)

        Return cd_Usuario.Listar()

    End Function

End Class
