Imports System.Data
Imports System.Data.SqlClient
Imports CapaModelo

Public Class CD_Usuario

    Public Function Listar() As List(Of Usuario)

        Dim lista = New List(Of Usuario)

        Using conexion As New SqlConnection(CapaDatos.Conexion.cadenaConexicon)

            Try

                Dim storedProcedure = "[LISTAR_USUARIOS]"
                Dim commandSQL = New SqlCommand(storedProcedure, conexion)
                commandSQL.CommandType = CommandType.StoredProcedure

                conexion.Open()

                Using dataReader = commandSQL.ExecuteReader()

                    While dataReader.Read()

                        lista.Add(New Usuario() With {
                            .IdUsuario = Convert.ToInt32(dataReader("IdUsuario")),
                            .Documento = dataReader("Documento").ToString,
                            .NombreCompleto = dataReader("NombreCompleto").ToString,
                            .Correo = dataReader("Correo").ToString,
                            .Clave = dataReader("Clave").ToString,
                            .IdRol = Convert.ToInt32(dataReader("IdRol")),
                            .Estado = Convert.ToBoolean(dataReader("Estado")),
                            .FechaRegistro = Convert.ToDateTime(dataReader("FechaRegistro"))
                        })

                    End While

                End Using

            Catch ex As SqlException
                lista = New List(Of Usuario)
            Finally
                conexion.Close()
            End Try

        End Using

        Return lista
    End Function

End Class
