
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE LISTAR_USUARIOS
AS
BEGIN
	SELECT [IdUsuario]
      ,[Documento]
      ,[NombreCompleto]
      ,[Correo]
      ,[Clave]
      ,[IdRol]
      ,[Estado]
      ,[FechaRegistro]
  FROM [dbo].[USUARIO]
END
GO
