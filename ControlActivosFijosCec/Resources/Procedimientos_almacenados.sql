 --------------------------------------------------------------------------------------------------------------------------------------
/*INICIO ARREGLO 1*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'EXISTE', @nombre =  'SSIS_ImporLicenCOI 20240507_10_35'
/*FIN ARREGLO 1*/

/*INICIO ARREGLO 2*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'INICIAR', @nombre = 'SSIS_ImporLicenCOI 20240507_10_35', @version = '1.0.0', @fecha_arreglo = '20240507'
/*FIN ARREGLO 2*/

/*INICIO ARREGLO*/
 ALTER  PROCEDURE [dbo].[SSIS_ImportarLicenCOI]
AS
BEGIN

    DECLARE @intERROR int
    DECLARE @nvcMENSAJE nvarchar(200)
    DECLARE @nvcMENSAJESQL nvarchar(4000)

    DECLARE @query Nvarchar(MAX)
    DECLARE @ruta varchar(100)

    DECLARE @NroDias varchar(10)
    declare @fechaLimite varchar(8)
    DECLARE @Existe int
    
    declare @wcoi varchar(4)
	declare @suc INT
    DECLARE @rutaTemp varchar(100)
    DECLARE @vchRuta  VARchar(100)  
    set @vchRuta = (select valor from dbo.config where ConfigId='WC_UNI_DROPBOX')
    set @wcoi = (SELECT ltrim(rtrim(VALOR))  FROM dbo.CONFIG WHERE RTRIM(ConfigId) = 'WCOI')	
    set @suc = (SELECT  cast(VALOR as int)  FROM dbo.CONFIG WHERE RTRIM(ConfigId) = 'WSUCURSALID')

    BEGIN TRAN Transac
    BEGIN TRY
     
    SET @rutaTemp = substring(@vchRuta,1,2) + N'\Recursos\Dropbox\COI_' + @wcoi + '_0\LICOICEN'-- + @vchSuc
 
    -----TAMAÑO DE ARCHIVOS -----------
    if object_id(N'tempdb.dbo.#Files', N'U') IS NOT NULL
    BEGIN
        drop TABLE #Files
    END
    if object_id(N'tempdb.dbo.#Files2', N'U') IS NOT NULL
    BEGIN
        drop TABLE #Files2
    END
     
    DECLARE @vchRuta2 varchar(200)
    DECLARE @tamanioArchivo int
    SET @vchRuta2 = 'DIR '+ @rutaTemp + ' /s'


    CREATE TABLE #Files(ROW VARCHAR(400))
    INSERT  #Files(ROW)
    EXEC    master..xp_cmdshell @vchRuta2
    CREATE TABLE #Files2(fileName VARCHAR(100),fileSize VARCHAR(50))
    INSERT #Files2(fileName ,fileSize)
    SELECT  fileName ,fileSize
                FROM (SELECT  SUBSTRING(ROW, 37, 400) AS fileName ,
                              REPLACE(REPLACE(SUBSTRING(ROW, 18, 19), CHAR(160), ''), CHAR(32), '') AS fileSize
                        FROM    #Files
                      ) AS d
               WHERE   fileSize NOT LIKE '%[^0-9]%'                       
     
    --------FIN TAMAÑO DE ARCHIVOS ------     
    --Config
    set @ruta = @rutaTemp + N'\control.txt'  

    EXEC Master.dbo.xp_fileexist @ruta , @Existe OUT 
    set @tamanioArchivo= (SELECT  fileSize from #Files2 where fileName='control.txt')
 
    if @tamanioArchivo is null set @tamanioArchivo=-1
         
    IF @existe = 1 and @tamanioArchivo!=0
    BEGIN
        
        if object_id(N'tempdb.dbo.#AUXCONFIG', N'U') IS NOT NULL
        BEGIN
            DROP TABLE #AUXCONFIG
        END 
         
        select ConfigId,Tipo, Valor,Descripcion
        into #AUXCONFIG
        from dbo.CONFIG
        DELETE FROM #AUXCONFIG
         
        SET @query='
        BULK 
        INSERT #AUXCONFIG
        FROM ' + CHAR(39) +  @ruta + CHAR(39) + '
        WITH 
        ( FIELDTERMINATOR = ''|'',
        ROWTERMINATOR = ''\n'')'

        EXEC sp_executesql @query   
		  if @suc = 0
		  begin
				UPDATE [dbo].[CONFIG]
				   SET [CONFIG].[VALOR] = #AUXCONFIG.VALOR
				FROM #AUXCONFIG 
				WHERE CONFIG.ConfigId='WCLICENCIA' AND #AUXCONFIG.ConfigId = @wcoi
		  END
		  ELSE
		  BEGIN 
			declare @fec varchar(10)
			declare @fec1 varchar(100)
			set @fec = (select convert(char(8), cast(dbo.desencriptar(valor) as datetime) + 60 , 112) 
						 from #AUXCONFIG where ConfigId = @wcoi )
			set @fec1 = (select dbo.encriptar(@fec))

				UPDATE [dbo].[CONFIG]
				   SET [CONFIG].[VALOR] = @fec1
				FROM #AUXCONFIG 
				WHERE CONFIG.ConfigId='WCLICENCIA'               
		   END
			DROP TABLE #AUXCONFIG
    END             
    COMMIT TRAN Transac
    END TRY
    BEGIN CATCH
        ROLLBACK TRAN Transac
        
        SET @intERROR = 1
        SET @nvcMENSAJE = ERROR_MESSAGE()
        SET @nvcMENSAJESQL = ERROR_MESSAGE()                
       -- EXEC [COI].[ERROR_Rethrow] 'SISTEMA COI', @intERROR, 16, @nvcMENSAJE, @nvcMENSAJESQL
    END CATCH
    SET NOCOUNT OFF;
END 
/*FIN ARREGLO*/

/*INICIO ARREGLO 3*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'FIN', @nombre = 'SSIS_ImporLicenCOI 20240507_10_35'
/*FIN ARREGLO 3*/
--------------------------------------------------------------------------------------------------------------------------------------
 --------------------------------------------------------------------------------------------------------------------------------------
/*INICIO ARREGLO 1*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'EXISTE', @nombre =  'paSfeFacStdInsUpd 20240614_10_00'
/*FIN ARREGLO 1*/

/*INICIO ARREGLO 2*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'INICIAR', @nombre = 'paSfeFacStdInsUpd 20240614_10_00', @version = '1.0.0', @fecha_arreglo = '20240614'
/*FIN ARREGLO 2*/

/*INICIO ARREGLO*/ 
ALTER PROCEDURE [dbo].[paSfe_FacturaStandardInsertUpdate](@pEntidad nvarchar(max), @pOpciones int)
AS
BEGIN
	SET NOCOUNT ON;
	set language spanish
	DECLARE @intERROR int
	DECLARE @nvcMENSAJESQL nvarchar(4000)

	DECLARE @CuisId int  

	declare @codigoSucursal int

	declare @SucursalId INT 

	BEGIN TRY
		BEGIN TRAN Transac
			set @SucursalId = (select CAST(Valor AS int) from dbo.Config where ConfigId = 'WSUCURSALID')

			declare @FacturaCabeceraId int
			
			declare @FacturaStandardCabeceraDto nvarchar(max)
				
			declare @FacturaStandardDetalleDto nvarchar(max)

			declare @FacturaEmitidaDto nvarchar(max)

			declare @tipoempresa varchar(2) = (select valor from dbo.Config where ConfigId = 'WTIPO_EMPRESA')

			declare @wcoi varchar(4) = (select Valor from dbo.Config where ConfigId = 'WCOI' )

			if @pOpciones = 1 --Insert
			begin	
				
				declare @NroFactura int

				declare @NroFacturaId int

				set @FacturaStandardCabeceraDto = (select top 1 JSON_QUERY(@pEntidad, '$.FacturaStandardCabeceraDto'))

				set @FacturaStandardDetalleDto = (select top 1 JSON_QUERY(@pEntidad, '$.FacturaStandardDetalleDto'))

				set @FacturaEmitidaDto = (select top 1 JSON_QUERY(@pEntidad, '$.Sfe_FacturaEmitidaDto'))

				--asignacion id FacturaCabecera
				set @FacturaCabeceraId = (select top 1 valor + 1 from dbo.NumeroDocumento where NumeroDocumentoId = 'FACTURA_CABECERA')

				update dbo.NumeroDocumento set valor = @FacturaCabeceraId
				where NumeroDocumentoId = 'FACTURA_CABECERA'

				insert into dbo.Sfe_FacturaCabecera([SucursalId],[FacturaCabeceraId],[Fecha],[NitEmisor],[RazonSocialEmisor]
					,[Municipio],[Telefono],[NumeroFactura],[Cuf],[Cufd],[CodigoSucursal],[Direccion],[CodigoPuntoVenta],
					[FechaEmision],[NombreRazonSocial],[CodigoTipoDocumentoIdentidad],[NumeroDocumento],[Complemento]
					,[CodigoCliente],[CodigoMetodoPago],[NumeroTarjeta],[MontoTotal],
					[MontoTotalSujetoIva], [MontoGiftCard], [DescuentoAdicional], [CodigoExcepcion], [Cafc]
					, [CodigoMoneda], [TipoCambio], [MontoTotalMoneda], [Leyenda], [Usuario], [CodigoDocumentoSector]
					,[NroHabilitacionCajero],[Anulado])
				SELECT @SucursalId as [SucursalId], @FacturaCabeceraId as [FacturaCabeceraId]
					, cast([FechaEmision] as date) as [Fecha],[NitEmisor],[RazonSocialEmisor], [Municipio], [Telefono]
					, [NumeroFactura], Cuf, [Cufd], [CodigoSucursal]
					, [Direccion],[CodigoPuntoVenta], cast([FechaEmision] as datetime) as [FechaEmision],[NombreRazonSocial]
					, [CodigoTipoDocumentoIdentidad], [NumeroDocumento], [Complemento], [CodigoCliente]
					, [CodigoMetodoPago], [NumeroTarjeta], [MontoTotal], [MontoTotalSujetoIva], [MontoGiftCard]
					, [DescuentoAdicional], [CodigoExcepcion], [Cafc], [CodigoMoneda], [TipoCambio], [MontoTotalMoneda]
					, [Leyenda], [Usuario], [CodigoDocumentoSector], [NroHabilitacionCajero], [Anulado]
				FROM OPENJSON(@FacturaStandardCabeceraDto)
				  WITH ([nitEmisor] varchar(15)
					, [razonSocialEmisor] varchar(100), [municipio] varchar(25),[telefono] varchar(25)
					, [numeroFactura] int, [cuf] varchar(100), [cufd] varchar(100), [codigoSucursal] int
					, [direccion] varchar(500), [codigoPuntoVenta] int, [fechaEmision] varchar(30)
					, [nombreRazonSocial] varchar(150), [codigoTipoDocumentoIdentidad] int, [numeroDocumento] varchar(20)
					, [complemento] varchar(5), [codigoCliente] varchar(10), [codigoMetodoPago] int, [numeroTarjeta] bigint
					, [montoTotal] decimal(12,2), [montoTotalSujetoIva] decimal(12,2), [montoGiftCard] decimal(12,2)
					, [descuentoAdicional] decimal(12,2), [codigoExcepcion] int, [cafc] varchar(50), [codigoMoneda] int
					, [tipoCambio] decimal(12,2), [montoTotalMoneda] decimal(12,2), [leyenda] varchar(200)
					, [usuario] varchar(100), [codigoDocumentoSector] int, [sucursalId] int
					, [facturaCabeceraId] int, [nroHabilitacionCajero] int, [anulado] bit);

				insert into dbo.Sfe_FacturaDetalle([SucursalId], [FacturaCabeceraId], [ActividadEconomica]
					, [CodigoProductoSin], [CodigoProducto], [Descripcion], [Cantidad], [UnidadMedida]
					,[PrecioUnitario], [MontoDescuento], [SubTotal], [NumeroSerie], [NumeroImei])

				select @SucursalId as [SucursalId], @FacturaCabeceraId as [FacturaCabeceraId]
					, [ActividadEconomica], [CodigoProductoSin], [codigoProducto]
					, [Descripcion], [Cantidad], [UnidadMedida], [PrecioUnitario], [MontoDescuento], [SubTotal]
					, [NumeroSerie], [NumeroImei]
				FROM OPENJSON(@FacturaStandardDetalleDto)
				  WITH ([actividadEconomica] varchar(10), [codigoProductoSin] int, [codigoProducto] varchar(10)
					, [descripcion] varchar(100), [cantidad] decimal(12,5), [unidadMedida] int
					, [precioUnitario] decimal(12,5), [montoDescuento] decimal(12,5), [subTotal] decimal(12,5)
					, [numeroSerie] varchar(20), [numeroImei] varchar(20)
					, [SucursalId] int, [FacturaCabeceraId] int);

				--insertar facturaEmitida
				insert into dbo.Sfe_FacturasEmitidas([Fecha], [SucursalId], [FacturaCabeceraId], [NumeroFactura]
					, [FechaEmision], [Cuf], [xml], [CodigoRecepcion], [TipoEmision]
					, [EnviadoSin], [FacturaPorContingencia])
				select [Fecha], [SucursalId], @FacturaCabeceraId as [FacturaCabeceraId], [NumeroFactura]
					, [FechaEmision], [Cuf], [xml], [CodigoRecepcion], [TipoEmision]
					, [EnviadoSin], [FacturaPorContingencia]
				FROM OPENJSON(@FacturaEmitidaDto)
				  WITH ([Fecha] date, [SucursalId] int, [FacturaCabeceraId] int, [NumeroFactura] int
					, [FechaEmision] datetime, [Cuf] varchar(100), [xml] nvarchar(max), [CodigoRecepcion] varchar(100)
					, [TipoEmision] tinyint, [EnviadoSin] bit, [FacturaPorContingencia] bit)

				--Para agencias de Turismo y mayoristas de agencias de turismo
				if @tipoempresa = '5'
				begin
					declare @ndDetalleFacturadas varchar(max)

					set @ndDetalleFacturadas = (select top 1 JSON_QUERY(@pEntidad, '$.NotasDebitoDetalleFacturadas'))

					declare @notaDebito bigint = (select top 1 [NotaDebitoId]
						FROM OPENJSON(@ndDetalleFacturadas)
						  WITH ([NotaDebitoId] bigint))

					if @notaDebito > 0
					begin
						insert into dbo.NotasDebitoDetalleFacturadas([SucursalId], [FacturaCabeceraId], [NotaDebitoId]
							, [NotaDebitoDetalleId], [ServicioId], [FechaRegistro])
						select [SucursalId], @FacturaCabeceraId as [FacturaCabeceraId], [NotaDebitoId]
							, [NotaDebitoDetalleId], [ServicioId], cast([FechaRegistro] as datetime)
						FROM OPENJSON(@ndDetalleFacturadas)
						  WITH ([SucursalId] INT, [FacturaCabeceraId] int, [NotaDebitoId] bigint
							, [NotaDebitoDetalleId] int, [ServicioId] varchar(5), [FechaRegistro] varchar(30))
					end 
				end
				-- Fin Agencias de turismo

				set @FacturaStandardCabeceraDto = JSON_MODIFY(@FacturaStandardCabeceraDto, '$.facturaCabeceraId', @FacturaCabeceraId);

				Select 0 as Success, @FacturaStandardCabeceraDto as Data, '' as MensajeError;
			end

			if @pOpciones = 2 --Registro Venta y Factura emitida y validada en Impuestos si es online
			begin

				declare @facturaEmitida nvarchar(max) = (select top 1 JSON_QUERY(@pEntidad, '$.Sfe_FacturaEmitida'))

				update dbo.Sfe_FacturasEmitidas set Sfe_FacturasEmitidas.CodigoRecepcion = b.CodigoRecepcion,
					Sfe_FacturasEmitidas.EnviadoSin = b.[EnviadoSin], 
					Sfe_FacturasEmitidas.TipoEmision = b.TipoEmision					
				FROM OPENJSON(@facturaEmitida)
				  WITH ([SucursalId] int, [FacturaCabeceraId] int, [NumeroFactura] int
					, [FechaEmision] datetime, [CodigoRecepcion] varchar(100), TipoEmision tinyint
					, [EnviadoSin] bit) b
				where Sfe_FacturasEmitidas.SucursalId =  b.[SucursalId]
				and Sfe_FacturasEmitidas.FacturaCabeceraId = b.FacturaCabeceraId
				
				update dbo.Sfe_FacturaCabecera set ValidadoSin = 1
				FROM OPENJSON(@facturaEmitida)
				  WITH ([SucursalId] int, [FacturaCabeceraId] int) b
				where Sfe_FacturaCabecera.SucursalId = b.[SucursalId]
				and Sfe_FacturaCabecera.FacturaCabeceraId = b.FacturaCabeceraId

				Select 0 as Success, @facturaEmitida as Data, '' as MensajeError;
			end

			if @pOpciones = 3 -- AnulaFactura
			begin
				 declare @facturaEmitidaAnular nvarchar(max) = (select top 1 JSON_QUERY(@pEntidad, '$.FacturaEmitida'))

				 set @facturacabeceraId  = (select top 1 JSON_VALUE(@facturaEmitidaAnular, '$.FacturaCabeceraId'))

				insert into dbo.Sfe_AnulaFactura([SucursalId], [FacturaCabeceraId], [Cuf]
					, [FechaAnulacion])
				select a.[SucursalId], a.[FacturaCabeceraId], a.[Cuf]
					, getdate() as [FechaAnulacion]
				FROM OPENJSON(@facturaEmitidaAnular)
				  WITH ([Fecha] date, [SucursalId] int, [FacturaCabeceraId] int, [NumeroFactura] int
					, [Cuf] varchar(100)) a

				--Tablas Consolidadas
				update dbo.Sfe_FacturaCabecera set Sfe_FacturaCabecera.Anulado = 1
				FROM OPENJSON(@facturaEmitidaAnular)
				  WITH ([SucursalId] int, [FacturaCabeceraId] int) b
				where Sfe_FacturaCabecera.SucursalId = b.[SucursalId]
				and Sfe_FacturaCabecera.FacturaCabeceraId = b.FacturaCabeceraId

				update dbo.Sfe_FacturasEmitidas set Sfe_FacturasEmitidas.CodigoRecepcion = B.CodigoRecepcion
				FROM OPENJSON(@facturaEmitidaAnular)
				  WITH ([SucursalId] int, [FacturaCabeceraId] int, [CodigoRecepcion] VARCHAR(100)) b
				where Sfe_FacturasEmitidas.SucursalId = b.[SucursalId]
				and Sfe_FacturasEmitidas.FacturaCabeceraId = b.FacturaCabeceraId
				AND B.CodigoRecepcion LIKE 'SIAT%'
				--Fin|

				Select 0 as Success, @pEntidad as Data, '' as MensajeError;
			end

		COMMIT TRAN Transac

	END TRY
	BEGIN CATCH
		ROLLBACK TRAN Transac
		SET @intERROR = ERROR_NUMBER()
		SET @nvcMENSAJESQL = ERROR_MESSAGE()
		
		select @intERROR as Success, '{"error": "Grabacion Fallida"}' as Data, @nvcMENSAJESQL as MensajeError
	
	END CATCH
	SET NOCOUNT OFF;
END
/*FIN ARREGLO*/

/*INICIO ARREGLO 3*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'FIN', @nombre = 'paSfeFacStdInsUpd 20240614_10_00'
/*FIN ARREGLO 3*/
--------------------------------------------------------------------------------------------------------------------------------------
 --------------------------------------------------------------------------------------------------------------------------------------
/*INICIO ARREGLO 1*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'EXISTE', @nombre =  'paSfe_NotCredDebCon 20240722_10_00'
/*FIN ARREGLO 1*/

/*INICIO ARREGLO 2*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'INICIAR', @nombre = 'paSfe_NotCredDebCon 20240722_10_00', @version = '1.0.0', @fecha_arreglo = '20240722'
/*FIN ARREGLO 2*/

/*INICIO ARREGLO*/
 ALTER PROCEDURE [dbo].[paSfe_NotaCredDebConsultas](
	@pOpciones tinyint = 2,   @pEntidad nvarchar(max) = '')
AS
BEGIN

	SET NOCOUNT ON;

	declare @indice1 int 
	declare @indice2 int
	declare @indice3 int
	declare @sucId int
	declare @facId int

	declare @consulta nvarchar(max)

	declare @Id varchar(4)

	declare @pBusqueda varchar(50)

	declare @pActivo bit

	set @Id = (select top 1 JSON_VALUE(@pEntidad, '$.Id'))

	set @pBusqueda = (select top 1 JSON_VALUE(@pEntidad, '$.Busqueda'))

	set @pActivo = cast((select top 1 JSON_VALUE(@pEntidad, '$.Activo')) as bit)


    if @pOpciones = 1 --NotasEmitidas para anulacion por fecha y numero factura
	begin
		declare @fecha date = Cast(substring(@pBusqueda, 1, CHARINDEX('|', @pBusqueda) - 1) as date)

		declare @nroFactura int = Cast(substring(@pBusqueda, CHARINDEX('|', @pBusqueda) + 1, len(@pBusqueda) - CHARINDEX('|', @pBusqueda))  as int)

		set @consulta = (select b.Fecha, b.SucursalId, b.NotaCabeceraId, b.NumeroNotaCreditoDebito , b.FechaEmision, b.Cuf, b.Xml
			, a.NombreRazonSocial, a.NumeroDocumento, a.MontoTotalDevuelto, a.MontoTotalOriginal
		from dbo.Sfe_NotaCredDebCabecera_Temp a
		inner join dbo.Sfe_NotaCredDebEmitidas_Temp b
		on a.SucursalId = b.SucursalId and A.NotaCabeceraId = b.NotaCabeceraId
		and a.Fecha = b.Fecha
		WHERE a.Anulado = 0 and a.Fecha = @fecha and a.NumeroNotaCreditoDebito = @nroFactura
		FOR JSON PATH, INCLUDE_NULL_VALUES)

		if isnull(@consulta, '') = ''
		begin
			set @consulta = ( select b.Fecha, b.SucursalId, b.NotaCabeceraId, b.NumeroNotaCreditoDebito , b.FechaEmision, b.Cuf, b.Xml
				, a.NombreRazonSocial, a.NumeroDocumento, a.MontoTotalDevuelto , a.MontoTotalOriginal
			from dbo.Sfe_NotaCredDebCabecera a
			inner join dbo.Sfe_NotaCredDebEmitidas b
			on a.SucursalId = b.SucursalId and A.NotaCabeceraId = b.NotaCabeceraId
			and a.Fecha = b.Fecha
			WHERE a.Anulado = 0 and a.Fecha = @fecha and a.NumeroNotaCreditoDebito = @nroFactura 
			FOR JSON PATH, INCLUDE_NULL_VALUES)
		end 
	end

	if @pOpciones = 2 --NotasEmitidas para anulacion Por fecha y numero documento
	begin
		declare @fecha2 date = Cast(substring(@pBusqueda, 1, CHARINDEX('|', @pBusqueda) - 1) as date)

		declare @nroDocumento2 varchar(20) = substring(@pBusqueda, CHARINDEX('|', @pBusqueda) + 1, len(@pBusqueda) - CHARINDEX('|', @pBusqueda)) 

		set @consulta = (select b.Fecha, b.SucursalId, b.NotaCabeceraId, b.NumeroNotaCreditoDebito , b.FechaEmision, b.Cuf, b.Xml
			, a.NombreRazonSocial, a.NumeroDocumento, a.MontoTotalDevuelto , a.MontoTotalOriginal
		from dbo.Sfe_NotaCredDebCabecera a
		inner join dbo.Sfe_NotaCredDebEmitidas b
		on a.SucursalId = b.SucursalId and A.NotaCabeceraId = b.NotaCabeceraId
		where b.EnviadoSin = 1 and a.Anulado = 0 and a.Fecha = @fecha2 and a.NumeroDocumento = @nroDocumento2
		FOR JSON PATH, INCLUDE_NULL_VALUES)
	end

	if @pOpciones = 3 -- Notas emitidas por rango de fecha
	begin

		declare @fechaDesde date = Cast(substring(@pBusqueda, 1, CHARINDEX('|', @pBusqueda) - 1) as date)

		declare @fechaHasta date = cast(substring(@pBusqueda, CHARINDEX('|', @pBusqueda) + 1, len(@pBusqueda) - CHARINDEX('|', @pBusqueda)) as date)

		set @consulta = (SELECT Fecha, SucursalId, NotaCabeceraId, NumeroNotaCreditoDebito, FechaEmision, Cuf, Xml 				
		FROM dbo.Sfe_NotaCredDebEmitidas
		WHERE EnviadoSin = @pActivo and Fecha >= @fechaDesde and Fecha <= @fechaHasta
		FOR JSON PATH, INCLUDE_NULL_VALUES)
	end

	if @pOpciones = 4 -- Nota detalle
	begin

		declare @SucursalId int = Cast(substring(@pBusqueda, 1, CHARINDEX('|', @pBusqueda) - 1) as int)

		declare @FacturaCabeceraId int = cast(substring(@pBusqueda, CHARINDEX('|', @pBusqueda) + 1, len(@pBusqueda) - CHARINDEX('|', @pBusqueda)) as int)

		set @consulta = (SELECT CodigoProducto, Descripcion, Cantidad, PrecioUnitario, MontoDescuento, SubTotal
		FROM dbo.Sfe_NotaCredDebDetalle_Temp a
		WHERE a.SucursalId = @SucursalId and A.NotaCabeceraId = @FacturaCabeceraId and CodigoDetalleTransaccion=2      ---- 2- item devuelto
		FOR JSON PATH, INCLUDE_NULL_VALUES)

		IF isnull(@consulta, '') = ''
		begin
			set @consulta = (SELECT CodigoProducto, Descripcion, Cantidad, PrecioUnitario, MontoDescuento, SubTotal
			FROM dbo.Sfe_NotaCredDebDetalle a
			WHERE a.SucursalId = @SucursalId and A.NotaCabeceraId = @FacturaCabeceraId and CodigoDetalleTransaccion=2      ---- 2- item devuelto
			FOR JSON PATH, INCLUDE_NULL_VALUES)
		end
	end
	if @pOpciones = 5 --Reporte 
	begin
	----para el 1er item

		set @indice1= 1
		set @indice2=  CHARINDEX('|', @pBusqueda,@indice1) 
		set @indice3=@indice2-@indice1
		declare @fec1 varchar(10)  = substring(@pBusqueda,1, @indice3) 

		-----------misma formula para los item centrales
		set @indice1= @indice2 + 1
		set @indice2= CHARINDEX('|', @pBusqueda,@indice1) 
		set @indice3=@indice2-@indice1
		declare @fec2 varchar(10) =  substring(@pBusqueda,@indice1, @indice3)  

		set @indice1= @indice2 + 1
		set @indice2= CHARINDEX('|', @pBusqueda,@indice1) 
		set @indice3=@indice2-@indice1
		declare @Suc int = CAST(substring(@pBusqueda,@indice1, @indice3) AS INT)

		set @indice1= @indice2 + 1
		set @indice2= CHARINDEX('|', @pBusqueda,@indice1) 
		set @indice3=@indice2-@indice1
		declare @HabCajero varchar(10) = cast(substring(@pBusqueda,@indice1, @indice3) as int)
		
		----para el ultimo item
		set @indice1= @indice2
		set @indice3= len(@pBusqueda)- @indice1 
		declare @OpcionReporte int = CAST(substring(@pBusqueda,@indice1+1, @indice3) AS INT)

		if @OpcionReporte=1   ---para reprte de ventas general
		begin
			set @consulta = (   select * from (
			                SELECT Fc.FechaEmision as 'FechaEmision', FC.Cuf, FC.NumeroFactura as 'NumeroFactura', 
								ltrim(rtrim(L.UsuarioId + '-' + L.NOMBRE )) as 'Usuario',  
								CASE WHEN F.Anulado = 1 THEN 'FACTURA ANULADA' ELSE FC.NombreRazonSocial END AS 'NombreRazonSocial', FC.NumeroDocumento,
								CASE WHEN F.Anulado = 1 THEN 0 ELSE Fc.MontoTotalOriginal    END AS MontoTotal,  
								CASE WHEN FE.TipoEmision = 1 THEN 'ONLINE' ELSE 'OFFLINE' END AS 'TipoEmision',
								CASE WHEN FE.EnviadoSin = 1 THEN 'ENVIADO' ELSE 'NO ENVIADO' END AS 'EnviadoSiat',
								CASE WHEN F.Anulado = 1 THEN 'ANULADA' ELSE 'VALIDA' END AS 'Anulada', S.Nombre AS 'NombreSucursal'
								,fc.SucursalId, fc.NotaCabeceraId
						FROM [dbo].[NotasCredDebCabecera] F
								INNER JOIN DBO.Sfe_NotaCredDebCabecera FC ON F.NotaId=FC.NotaCabeceraId AND F.SucursalId=FC.SucursalId
								INNER JOIN DBO.Sfe_NotaCredDebEmitidas Fe ON Fe.NotaCabeceraId=FC.NotaCabeceraId AND Fe.SucursalId=FC.SucursalId
								inner join dbo.Cajeros C on f.NroHabilitacionCajero=c.NroHabilitacionCajero and f.SucursalId=c.SucursalId
								LEFT JOIN DBO.Usuarios L ON c.UsuarioId=L.UsuarioId
								LEFT JOIN DBO.SUCURSALES S ON F.SucursalId=S.SucursalId
							WHERE  convert(char(8),Fc.FechaEmision,112) 	between  @fec1  AND  @fec2 
							AND (F.NroHabilitacionCajero = @HabCajero OR @HabCajero = 0)
							AND (F.SucursalId=@Suc OR @Suc=-1)

							union all
				
							SELECT F.Fecha as 'FechaEmision', FC.Cuf, FC.NumeroFactura as 'NumeroFactura', 
								ltrim(rtrim(L.UsuarioId + '-' + L.NOMBRE )) as 'Usuario',    
								CASE WHEN F.Anulado = 1 THEN 'FACTURA ANULADA' ELSE FC.NombreRazonSocial END AS 'NombreRazonSocial', FC.NumeroDocumento ,
								CASE WHEN F.Anulado = 1 THEN 0 ELSE Fc.MontoTotal    END AS MontoTotal,  
								CASE WHEN FE.TipoEmision = 1 THEN 'ONLINE' ELSE 'OFFLINE' END AS 'TipoEmision',
								CASE WHEN FE.EnviadoSin = 1 THEN 'ENVIADO' ELSE 'NO ENVIADO' END AS 'EnviadoSiat',
								CASE WHEN F.Anulado = 1 THEN 'ANULADA' ELSE 'VALIDA' END AS 'Anulada', S.Nombre AS 'NombreSucursal'
								,fc.SucursalId, fc.FacturaCabeceraId
								FROM [dbo].[VentasCabeceraTemp] F
								INNER JOIN DBO.Sfe_FacturaCabeceraTemp FC ON F.VentaId=FC.FacturaCabeceraId AND F.SucursalId=FC.SucursalId
								INNER JOIN DBO.Sfe_FacturasEmitidasTemp Fe ON Fe.FacturaCabeceraId=FC.FacturaCabeceraId AND Fe.SucursalId=FC.SucursalId
								inner join dbo.Cajeros C on f.NroHabilitacionCajero=c.NroHabilitacionCajero and f.SucursalId=c.SucursalId
								LEFT JOIN DBO.Usuarios L ON c.UsuarioId=L.UsuarioId
								LEFT JOIN DBO.SUCURSALES S ON F.SucursalId=S.SucursalId
							WHERE  convert(char(8),Fc.FechaEmision,112) 	between  @fec1  AND  @fec2 
							AND (F.NroHabilitacionCajero = @HabCajero OR @HabCajero = 0)
							AND (F.SucursalId=@Suc OR @Suc=-1)
							) as g
							order by g.FechaEmision, g.NombreSucursal, g.NumeroFactura
					FOR JSON PATH, INCLUDE_NULL_VALUES)
		end
	end

	if @pOpciones = 6 --Para obteener cabecera de factura (Sfe_FacturaCabecera)
	begin
		set @indice1= 1
		set @indice2=  CHARINDEX('|', @pBusqueda,@indice1) 
		set @indice3=@indice2-@indice1
		set @sucId = cast(substring(@pBusqueda,1, @indice3) as int)

		-----------misma formula para los item centrales
		--set @indice1= @indice2 + 1
		--set @indice2= CHARINDEX('|', @pBusqueda,@indice1) 
		--set @indice3=@indice2-@indice1
		--set @facId =  cast(substring(@pBusqueda,@indice1, @indice3) as int)

		----para el ultimo item
		set @indice1= @indice2
		set @indice3= len(@pBusqueda)- @indice1 
		set @facId = CAST(substring(@pBusqueda,@indice1+1, @indice3) AS int)
			 
		set @consulta = ( select * from dbo.Sfe_NotaCredDebCabecera
							  where SucursalId = @sucId and NotaCabeceraId = @facId
							  FOR JSON PATH, INCLUDE_NULL_VALUES)
		
	end

	if @pOpciones = 7 --Para obteener detalle de factura (Sfe_FacturaCabecera)
	begin
		set @indice1= 1
		set @indice2=  CHARINDEX('|', @pBusqueda,@indice1) 
		set @indice3=@indice2-@indice1
		set @sucId = cast(substring(@pBusqueda,1, @indice3) as int)

		-------------misma formula para los item centrales
		--set @indice1= @indice2 + 1
		--set @indice2= CHARINDEX('|', @pBusqueda,@indice1) 
		--set @indice3=@indice2-@indice1
		--set @facId =  cast(substring(@pBusqueda,@indice1, @indice3) as int)

		----para el ultimo item
		set @indice1= @indice2
		set @indice3= len(@pBusqueda)- @indice1 
		set @facId = CAST(substring(@pBusqueda,@indice1+1, @indice3) AS int)

		set @consulta = ( select * from dbo.Sfe_NotaCredDebDetalle
							  where SucursalId = @sucId and NotaCabeceraId = @facId
							  FOR JSON PATH, INCLUDE_NULL_VALUES)
		 
	end
	 if @pOpciones = 8 --Notas anuladas verifica estado
	begin
	----para el 1er item
			set @indice1= 1
			set @indice2=  CHARINDEX('|', @pBusqueda,@indice1) 
			set @indice3=@indice2-@indice1
		declare @fech1 varchar(10)  = substring(@pBusqueda,1, @indice3) 

		-----------misma formula para los item centrales
			set @indice1= @indice2 + 1
			set @indice2= CHARINDEX('|', @pBusqueda,@indice1) 
			set @indice3=@indice2-@indice1
		declare @fech2 varchar(10) =  substring(@pBusqueda,@indice1, @indice3) 
			 		
		----para el ultimo item
			set @indice1= @indice2
			set @indice3= len(@pBusqueda)- @indice1 
		declare @SucursalId1 int = CAST(substring(@pBusqueda,@indice1+1, @indice3) AS INT)
 
		set @consulta = (select b.Fecha, b.SucursalId, b.NotaCabeceraId, b.NumeroNotaCreditoDebito , b.FechaEmision, b.Cuf, b.Xml
			, a.NombreRazonSocial, a.NumeroDocumento, a.MontoTotalDevuelto, a.MontoTotalOriginal
		from dbo.Sfe_NotaCredDebCabecera_Temp a
		inner join dbo.Sfe_NotaCredDebEmitidas_Temp b
		on a.SucursalId = b.SucursalId and A.NotaCabeceraId = b.NotaCabeceraId
		and a.Fecha = b.Fecha
		WHERE a.Anulado = 0 and a.Fecha = @fecha and a.NumeroNotaCreditoDebito = @nroFactura
		FOR JSON PATH, INCLUDE_NULL_VALUES)


		set @consulta = (		
		    SELECT 	FechaEmision, NumeroNotaCreditoDebito, NumeroDocumento, NombreRazonSocial, MontoTotalDevuelto, MontoTotalOriginal
			       , NumeroFactura, SucursalId, FacturaCabeceraId, Cuf,   CodigoSucursal,Anulada,EnviadoSIN
			from
			(
					SELECT 
					fc.FechaEmision, fc.NumeroNotaCreditoDebito, NumeroDocumento, NombreRazonSocial, MontoTotalDevuelto,  
					MontoTotalOriginal, fc.NumeroFactura
						, fc.SucursalId, fc.FacturaCabeceraId, fe.Cuf,  fc.CodigoSucursal
						,case when fc.Anulado =1 then 'ANULADO' ELSE '' END AS Anulada
						,case when fe.EnviadoSin  =1 then 'ENVIADO' ELSE 'NO ENVIADO' END AS EnviadoSIN
					FROM dbo.Sfe_NotaCredDebCabecera fc
					inner join dbo.Sfe_NotaCredDebEmitidas fe
					on fc.SucursalId = fe.SucursalId and fc.NotaCabeceraId = fe.NotaCabeceraId
					WHERE   fc.Anulado=1 -- and ISNULL(fc.Cafc, '') = ''  
					 and convert(char(8),fe.Fecha,112) between   convert(char(8),cast(@fech1 as date),112) and convert(char(8),cast(@fech2 as date),112)
					AND fc.SucursalId = @SucursalId1

					union all

					SELECT fc.FechaEmision, fc.NumeroNotaCreditoDebito, NumeroDocumento, NombreRazonSocial, MontoTotalDevuelto, MontoTotalOriginal, fc.NumeroFactura
						, fc.SucursalId, fc.FacturaCabeceraId, fe.Cuf,  fc.CodigoSucursal
						,case when fc.Anulado =1 then 'ANULADO' ELSE '' END AS Anulada
						,case when fe.EnviadoSin  =1 then 'ENVIADO' ELSE 'NO ENVIADO' END AS EnviadoSIN
					FROM dbo.Sfe_NotaCredDebCabecera_Temp fc
					inner join dbo.Sfe_NotaCredDebEmitidas_Temp fe
					on fc.SucursalId = fe.SucursalId and fc.NotaCabeceraId = fe.NotaCabeceraId
					WHERE  fc.Anulado=1  -- and ISNULL(fc.Cafc, '') = ''  
						 and convert(char(8),fe.Fecha,112) between   convert(char(8),cast(@fech1 as date),112) and convert(char(8),cast(@fech2 as date),112)
					AND fc.SucursalId = @SucursalId1
			) as f
		order by f.FechaEmision 
		FOR JSON PATH, INCLUDE_NULL_VALUES)
	end
	   if @pOpciones = 9   -- listado de facturas revisar SIN
	begin
		declare @fecha9 date = Cast(substring(@pBusqueda, 1, CHARINDEX('|', @pBusqueda) - 1) as date)

		declare @nroFactura9 int = Cast(substring(@pBusqueda, CHARINDEX('|', @pBusqueda) + 1, len(@pBusqueda) - CHARINDEX('|', @pBusqueda))  as int)

		set @consulta = (select b.Fecha, b.SucursalId, b.NotaCabeceraId, b.NumeroNotaCreditoDebito , b.FechaEmision, b.Cuf, b.Xml
			, a.NombreRazonSocial, a.NumeroDocumento, a.MontoTotalDevuelto, a.MontoTotalOriginal
		from dbo.Sfe_NotaCredDebCabecera_Temp a
		inner join dbo.Sfe_NotaCredDebEmitidas_Temp b
		on a.SucursalId = b.SucursalId and A.NotaCabeceraId = b.NotaCabeceraId
		and a.Fecha = b.Fecha
		WHERE  a.Fecha = @fecha9 and a.NumeroNotaCreditoDebito = @nroFactura9
		FOR JSON PATH, INCLUDE_NULL_VALUES)

		if isnull(@consulta, '') = ''
		begin
			set @consulta = ( select b.Fecha, b.SucursalId, b.NotaCabeceraId, b.NumeroNotaCreditoDebito , b.FechaEmision, b.Cuf, b.Xml
				, a.NombreRazonSocial, a.NumeroDocumento, a.MontoTotalDevuelto , a.MontoTotalOriginal
			from dbo.Sfe_NotaCredDebCabecera a
			inner join dbo.Sfe_NotaCredDebEmitidas b
			on a.SucursalId = b.SucursalId and A.NotaCabeceraId = b.NotaCabeceraId
			and a.Fecha = b.Fecha
			WHERE  a.Fecha = @fecha9 and a.NumeroNotaCreditoDebito = @nroFactura9 
			FOR JSON PATH, INCLUDE_NULL_VALUES)
		end 				 
	end	  
	
	IF isnull(@consulta, '') != ''
	begin
		Select 0 as Success, @consulta as Data, '' as MensajeError;
	end
	else
	begin
		Select -1 as Success, '' as Data, 'no existen datos con los parametros solicitados' as MensajeError;
	end
END
/*FIN ARREGLO*/

/*INICIO ARREGLO 3*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'FIN', @nombre = 'paSfe_NotCredDebCon 20240722_10_00'
/*FIN ARREGLO 3*/
--------------------------------------------------------------------------------------------------------------------------------------
 --------------------------------------------------------------------------------------------------------------------------------------
/*INICIO ARREGLO 1*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'EXISTE', @nombre =  '20240429_10_00'
/*FIN ARREGLO 1*/

/*INICIO ARREGLO 2*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'INICIAR', @nombre = '20240429_10_00', @version = '1.0.0', @fecha_arreglo = '20240429'
/*FIN ARREGLO 2*/

/*INICIO ARREGLO*/
 
/*FIN ARREGLO*/

/*INICIO ARREGLO 3*/
exec dbo.ProcesosLogArreglo @tipo_proceso = 'FIN', @nombre = '20240429_10_00'
/*FIN ARREGLO 3*/
--------------------------------------------------------------------------------------------------------------------------------------