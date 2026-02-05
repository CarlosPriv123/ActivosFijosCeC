 /*CABECERA FIJA*/
DECLARE @ARREGLO INT
DECLARE @NOMBREARREGLO varchar(100) 
DECLARE @VERSION char(10)
DECLARE @FECHAARREGLO VARCHAR(10)
DECLARE @VERSIONEJECUTABLE VARCHAR(10)

/*FIN CABECERA FIJA*/

/*INICIO ARREGLO*/
SET @NOMBREARREGLO='INSERT config 20240508 11:10'
SET @VERSION='1.0.0'
SET @FECHAARREGLO = '20240508'

SET @VERSIONEJECUTABLE = (SELECT VALOR FROM DBO.CONFIG WHERE CONFIGID = 'WVERSION')
SET @ARREGLO=(SELECT COUNT(DESCRIPCION) FROM DBO.[LogArreglo] WHERE RTRIM(DESCRIPCION)=RTRIM(@NOMBREARREGLO)
				AND [CONCLUIDO] = 1 )
IF @ARREGLO=0
BEGIN
	INSERT INTO [DBO].[LogArreglo](Descripcion, NombreArchivo, FechaArreglo, 
	                               FechaEjecucion,VersionEjecutable, VersionEjecutableActual)
	VALUES (@NOMBREARREGLO, @NOMBREARREGLO, @FECHAARREGLO,GETDATE(),@VERSION,@VERSIONEJECUTABLE)
	 ----------------------------
	INSERT INTO [dbo].[Config]
           ([ConfigId]
           ,[Tipo]
           ,[Valor]
           ,[Descripcion]
           ,[Activo]
           ,[FechaRegistro])
     VALUES
           ('WCTRL_LICCEN','L','True','Activa control licencia CENTRAL',1,getdate())
		  ,('WCTRL_LICSUC','L','True','Activa control licencia SUCURSAL',1,getdate())
	---------------------------------
	UPDATE [DBO].[LogArreglo]   SET [CONCLUIDO] = 1 WHERE  DESCRIPCION=@NOMBREARREGLO
END
/*FIN ARREGLO*/
-----------------------------------------------------------------------------------------------------
/*INICIO ARREGLO*/
SET @NOMBREARREGLO='LICENCIA 20241031 11:10'
SET @VERSION='1.0.0'
SET @FECHAARREGLO = '20241031'

SET @VERSIONEJECUTABLE = (SELECT VALOR FROM DBO.CONFIG WHERE CONFIGID = 'WVERSION')
SET @ARREGLO=(SELECT COUNT(DESCRIPCION) FROM DBO.[LogArreglo] WHERE RTRIM(DESCRIPCION)=RTRIM(@NOMBREARREGLO)
				AND [CONCLUIDO] = 1 )
IF @ARREGLO=0
BEGIN
	INSERT INTO [DBO].[LogArreglo](Descripcion, NombreArchivo, FechaArreglo, 
	                               FechaEjecucion,VersionEjecutable, VersionEjecutableActual)
	VALUES (@NOMBREARREGLO, @NOMBREARREGLO, @FECHAARREGLO,GETDATE(),@VERSION,@VERSIONEJECUTABLE)
	 ----------------------------
 UPDATE DBO.CONFIG SET VALOR='meVUHlcGiA6S+VSHzZyoYA==' WHERE CONFIGID ='WCLICENCIA'
	---------------------------------
	UPDATE [DBO].[LogArreglo]   SET [CONCLUIDO] = 1 WHERE  DESCRIPCION=@NOMBREARREGLO
END
/*FIN ARREGLO*/
-----------------------------------------------------------------------------
-----------------------------------------------------------------------------------------------------
/*INICIO ARREGLO*/
SET @NOMBREARREGLO='20240429 11:10'
SET @VERSION='1.0.0'
SET @FECHAARREGLO = '20240429'

SET @VERSIONEJECUTABLE = (SELECT VALOR FROM DBO.CONFIG WHERE CONFIGID = 'WVERSION')
SET @ARREGLO=(SELECT COUNT(DESCRIPCION) FROM DBO.[LogArreglo] WHERE RTRIM(DESCRIPCION)=RTRIM(@NOMBREARREGLO)
				AND [CONCLUIDO] = 1 )
IF @ARREGLO=0
BEGIN
	INSERT INTO [DBO].[LogArreglo](Descripcion, NombreArchivo, FechaArreglo, 
	                               FechaEjecucion,VersionEjecutable, VersionEjecutableActual)
	VALUES (@NOMBREARREGLO, @NOMBREARREGLO, @FECHAARREGLO,GETDATE(),@VERSION,@VERSIONEJECUTABLE)
	 ----------------------------
 
	---------------------------------
	UPDATE [DBO].[LogArreglo]   SET [CONCLUIDO] = 1 WHERE  DESCRIPCION=@NOMBREARREGLO
END
/*FIN ARREGLO*/
-----------------------------------------------------------------------------