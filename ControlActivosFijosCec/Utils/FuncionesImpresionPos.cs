using ControlActivosFijosCec.Formularios;
using iText.IO.Font;
using iText.IO.Image;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Geom;
using Models;
using QuestPDF.Helpers;
using System.Collections;
using System.Data;
using System.Drawing.Printing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Tools;
using ControlActivosFijosCec.Utils;


namespace ControlActivosFijosCec.Utilitarios
{
    public static class FuncionesImpresionPos
    {
        #region Impresion Factura

        public static FacturaImpresionDto GenerarDatosCopiaDigitalPos(Sfe_FacturaCabeceraDto pFacturaDto, List<Sfe_FacturaDetalleDto> pSfe_FacturaDetalleDtos, DatosCopiaDigitalDto pDatosCopiaDigitalDto)
        {
            try
            {
                #region Variables Factura

                var factura = pFacturaDto.numeroFactura;

                decimal montoTotal = 0;

                decimal? anotadoTotal = 0;

                decimal descuentoTotal = 0;

                decimal totalMontoIce = 0;

                var efectivo = pDatosCopiaDigitalDto.Efectivo;

                foreach (var item in pSfe_FacturaDetalleDtos)
                {
                    montoTotal += item.subTotal;

                    anotadoTotal += item.subTotal + item.montoDescuento;
                    descuentoTotal += item.montoDescuento;
                    totalMontoIce += item.montoIceEspecifico;
                }

                var monto = montoTotal.ToString(); // cobrado

                var anotado = anotadoTotal.ToString();

                var montoVale = 0;// No se aplica pDatosComplementoImpresionDto.Vales;

                var descuento = montoVale > 0 ? montoVale.ToString() : descuentoTotal.ToString();

                var cuentasPorCobrar = 0;// No se aplica pDatosComplementoImpresionDto.CuentasPorCobrar.ToString();

                var tarjeta = 0; // No se aplica pDatosComplementoImpresionDto.Tarjeta.ToString();

                var fechaRegistro = Convert.ToDateTime(pDatosCopiaDigitalDto.fechaEmision);

                var nombreCliente = pFacturaDto.nombreRazonSocial;

                var comanda = 0;// No se aplica pDatosComplementoImpresionDto.Comanda.ToString();

                var nitCliente = pFacturaDto.numeroDocumento;

                var estado = "";// No se aplica pDatosComplementoImpresionDto.Estado.ToString();

                #endregion

                DataTable dtres = new DataTable();
                DataTable dtdetalle = new DataTable("dtdetalle");
                DataColumn dtCol = new DataColumn("detalle", typeof(String));

                dtdetalle.Columns.Add(dtCol);
                dtdetalle.Columns.Add("grafico", System.Type.GetType("System.Byte[]")!);
                dtdetalle.Columns.Add("pie1", typeof(String));
                dtdetalle.Columns.Add("pie2", typeof(String));

                if (!System.IO.Directory.Exists("c:\\xmlpos"))
                {
                    System.IO.Directory.CreateDirectory("c:\\xmlpos");
                }

                CreaTicket Imp = new CreaTicket(true, "");

                FacturaImpresionDto facImp = new FacturaImpresionDto();

                TicketImpresionFactura Imprimir = new TicketImpresionFactura();

                // Cabecera

                Imp.TextoCentro(pDatosCopiaDigitalDto.razonSocialEmisor!);

                if (pDatosCopiaDigitalDto.codigoSucursal == 0)
                    Imp.TextoCentro("Casa Matriz");
                else
                    Imp.TextoCentro("Sucursal " + pDatosCopiaDigitalDto.codigoSucursal.ToString().Trim());//Numero de sucursal

                Imp.TextoCentro(pDatosCopiaDigitalDto.DireccionSucursal!.Trim());//Direccion
                Imp.TextoCentro("Telef. " + pDatosCopiaDigitalDto.telefonoSucursal!.Trim() + " " + pDatosCopiaDigitalDto.ciudadSucursal + " - Bolivia");

                if(pFacturaDto.codigoDocumentoSector == 6)
                {
                    Imp.LiteralImporte("FACTURA DE SERVICIOS TURISTICOS Y HOSPEDAJE");
                    Imp.TextoCentro("(Sin Derecho a Crédito Fiscal)");
                    Imp.TextoCentro("----------------------------------------");
                }
                else
                {
                    Imp.TextoCentro("FACTURA");
                    Imp.TextoCentro("(Con Derecho a Crédito Fiscal)");
                    Imp.TextoCentro("----------------------------------------");
                }
                

                Imp.TextoCentro("N.I.T. " + pDatosCopiaDigitalDto.nitEmisor);
                Imp.TextoCentro("FACTURA No: " + factura.ToString());
                Imp.LiteralImporte("COD. AUTORIZACION: " + pFacturaDto.cuf);
                
                facImp.Cabecera = Imp.ticket;

                Imp.ticket = "";

                // Fin Cabecera

                // Cabecera2

                Imp.TextoCentro("----------------------------------------");

                Imp.TextoIzquierda("Fecha:  " + fechaRegistro.ToShortDateString() + "  Hora:  " + fechaRegistro.ToLongTimeString());
                Imp.LiteralImporte("NIT/CI: " + nitCliente!.Trim());
                Imp.LiteralImporte("Señor(es): " + nombreCliente!.Trim());

                if(pFacturaDto.codigoDocumentoSector == 2)
                {
                    Imp.AgregaSaltoLinea();
                    Imp.TextoDerecha("Periodo Facturado: " + pFacturaDto.periodoFacturado!);
                }

                if (estado == "A")
                {
                    Imp.LiteralImporte("----------------------------------------");
                    Imp.LiteralImporte("     ***  A  N  U  L  A  D  A  ***");
                    Imp.LiteralImporte("=----------------------------------------");
                }

                facImp.Cabecera2 = Imp.ticket;

                Imp.ticket = "";

                // Fin Cabecera2

                // Cabecera3

                Imp.LiteralImporte("----------------------------------------");

                decimal TotalImporte = 0;

                if(totalMontoIce > 0)
                    Imp.EncabezadoVentaIceSfe();
                else
                    Imp.EncabezadoVentaSfe();

                facImp.Cabecera3 = Imp.ticket;

                Imp.ticket = "";

                // Fin Cabecera3

                // Detalle

                foreach (var Fila in pSfe_FacturaDetalleDtos)
                {

                    string descripcion = "";

                    string unidad = "Unidad";

                    foreach (var item in pDatosCopiaDigitalDto.HomologacionMostrarDatosDtos)
                    {
                        if (item.CodigoId == Fila.codigoProducto)
                        {
                            unidad = item.Unidad!;
                            break;
                        }
                    }

                    descripcion = Fila.descripcion!.Trim();

                    if(totalMontoIce > 0)
                    {
                        Imp.AgregaArticuloSfe(Imprimir.textoDecimal(Fila.cantidad), Fila.codigoProducto!.Trim(), descripcion
                       , Imprimir.textoDecimalIce(Fila.precioUnitario), Imprimir.textoDecimalIce(Fila.montoDescuento)
                       , Imprimir.textoDecimalIce(Fila.montoIceEspecifico), Imprimir.textoDecimalIce(Fila.subTotal));

                        TotalImporte += (Fila.precioUnitario * Fila.cantidad) + Fila.montoIceEspecifico;
                    }
                    else
                    {
                        Imp.AgregaArticuloSinIceSfe(Imprimir.textoDecimal(Fila.cantidad), Fila.codigoProducto!.Trim(), descripcion
                       , Imprimir.textoDecimal(Fila.precioUnitario), Imprimir.textoDecimal(Fila.montoDescuento)
                       , Imprimir.textoDecimal(Fila.subTotal), unidad!);

                        TotalImporte += Fila.precioUnitario * Fila.cantidad;
                    }
                }
                Imp.LiteralImporte("----------------------------------------");

                facImp.Detalle = Imp.ticket;

                Imp.ticket = "";

                // Fin Detalle

                // Totales

                //descuento
                decimal TotalFactura;               

                if (pFacturaDto.descuentoAdicional > 0)
                    TotalFactura = TotalImporte - descuentoTotal - pFacturaDto.descuentoAdicional;
                else
                    TotalFactura = TotalImporte;

                var cadenaQr = pDatosCopiaDigitalDto.cadenaQr;

                var archivoCopiaDigital = UtilFunciones.GenerarQR(cadenaQr!, 2, 15);

                Imp.AgregaTotales("SUB TOTAL:            Bs. ", montoTotal);

                Imp.AgregaTotales("DESC. ADICIONAL:      Bs. ", pFacturaDto.descuentoAdicional);

                Imp.AgregaTotales("TOTAL:                Bs. ", montoTotal - pFacturaDto.descuentoAdicional);

                if (totalMontoIce > 0)
                    Imp.AgregaTotales("TOTAL ICE :           Bs. ", Convert.ToDecimal(Imprimir.textoDecimal(totalMontoIce)));

                if(pFacturaDto.montoGiftCard > 0)
                {
                    var textoDesc = "GIFTCARD";

                    Imp.AgregaTotales(textoDesc + ": ", (decimal)pFacturaDto.montoGiftCard);
                }

                Imp.AgregaTotales("MONTO A PAGAR:        Bs. ", Convert.ToDecimal(Imprimir.textoDecimal(montoTotal - pFacturaDto.montoGiftCard - pFacturaDto.descuentoAdicional)));

                Imp.AgregaTotales("CREDITO FISCAL:       Bs. ", Convert.ToDecimal(Imprimir.textoDecimal(montoTotal - totalMontoIce - pFacturaDto.montoGiftCard - pFacturaDto.descuentoAdicional)));
               
                var Efectivo = Convert.ToDecimal(efectivo);

                var Tarjeta = Convert.ToDecimal(tarjeta);
                
                var Descuento = montoVale > 0 ? montoVale : Convert.ToDecimal(descuento);

                var CxC = Convert.ToDecimal(cuentasPorCobrar);

                var Cambio = 0; //pDatosComplementoImpresionDto.Cambio;

                if (Efectivo != 0)
                {
                    Imp.AgregaTotales("EFECTIVO:             Bs. ", (decimal)Efectivo);
                }

                if (Tarjeta != 0)
                {
                    Imp.AgregaTotales("Tarjeta:              Bs. ", (decimal)Tarjeta);
                }

                if (CxC != 0)
                {
                    Imp.AgregaTotales("Cuentas por Cobrar:   Bs. ", (decimal)CxC);
                }

                if (Cambio != 0 && CxC == 0 && !(Convert.ToDecimal(descuento) == TotalImporte || montoVale > 0))
                {
                    Imp.AgregaTotales("CAMBIO:               Bs. ", (decimal)Cambio);
                }

                Imp.AgregaSaltoLinea();

                facImp.Totales = Imp.ticket;

                Imp.ticket = "";

                // Fin Totales

                // literal

                Imp.LiteralImporte("SON: " + NumeroLiteral.ToCardinal(TotalFactura.ToString()).ToUpper());

                Imp.TextoIzquierda("----------------------------------------");

                facImp.Literal = Imp.ticket;

                Imp.ticket = "";

                // Fin Literal

                try
                { 
                    // Pie1

                    Imp.TextoIzquierda("");
                    Imp.TextoIzquierda("\"Esta factura contribuye al desarrollo");
                    Imp.TextoIzquierda("del país, el uso ilícito será sancionado");
                    Imp.TextoIzquierda("penalmente de acuerdo a Ley\"");
                    Imp.TextoIzquierda("");

                    Imp.ImpresionInicio(pFacturaDto.leyenda!.Trim());
                    Imp.TextoIzquierda("");

                    if (pDatosCopiaDigitalDto.tipoEmision == 1)
                    {
                        Imp.ImpresionInicio("\"Este documento es una impresión de un ");
                        Imp.ImpresionInicio("Documento Digital emitido en una ");
                        Imp.ImpresionInicio("Modalidad de Facturación en Línea\"");
                    }
                    else
                    {
                        Imp.ImpresionInicio("\"Este documento es la Representación ");
                        Imp.ImpresionInicio("Gráfica de un Documento Fiscal Digital ");
                        Imp.ImpresionInicio("emitido fuera de línea, verifique su ");
                        Imp.ImpresionInicio("envío con su proveedor o en la página ");
                        Imp.ImpresionInicio("web www.impuestos.gob.bo\"");
                    }

                    facImp.Pie1 = Imp.ticket;

                    Imp.ticket = "";

                    // Fin Pie1

                    // Pie2

                    if (estado == "A")
                    {
                        Imp.TextoIzquierda("***  A  N  U  L  A  D  A  ***");
                    }

                    Imp.AgregaSaltoLinea();

                    Imp.TextoIzquierda("Cajero: " + pFacturaDto.usuario);

                    if (comanda != 0)
                        Imp.TextoIzquierda("Pedido: " + comanda.ToString());

                    Imp.AgregaSaltoLinea();

                    facImp.Pie2 = Imp.ticket;

                    Imp.ticket = "";

                    // Fin Literal

                    facImp.numeroFactura = pFacturaDto.numeroFactura;
                    facImp.fechaEmision = pDatosCopiaDigitalDto.fechaEmision;
                    facImp.pathArchivo = pDatosCopiaDigitalDto.pathArchivo;

                    return facImp;
                }
                catch (Exception ex)
                {
                    throw new Exception("picture " + ex.Message, ex);

                }

            }
            catch (Exception ex)
            {
                throw new Exception("genera " + ex.Message, ex);

            }
        }

        public static FacturaImpresionDto GenerarDatosTurismoCopiaDigitalPos(Sfe_FacturaTurismoDto pFacturaDto, DatosCopiaDigitalDto pDatosCopiaDigitalDto)
        {
            try
            {
                #region Variables Factura

                var factura = pFacturaDto.Sfe_FacturaCabeceraDto!.numeroFactura;

                decimal montoTotal = 0;

                decimal? anotadoTotal = 0;

                decimal? descuentoTotal = 0;

                foreach (var item in pFacturaDto.Sfe_FacturaDetalleDtos!)
                {
                    montoTotal += item.subTotal;
                    anotadoTotal += item.subTotal + item.montoDescuento;
                    descuentoTotal += item.montoDescuento;
                }

                var monto = montoTotal.ToString(); // cobrado

                var efectivo = 0; // No se aplica pDatosComplementoImpresionDto.Efectivo;

                var anotado = anotadoTotal.ToString();

                var montoVale = 0;// No se aplica pDatosComplementoImpresionDto.Vales;

                var descuento = montoVale > 0 ? montoVale.ToString() : descuentoTotal.ToString();

                var cuentasPorCobrar = 0;// No se aplica pDatosComplementoImpresionDto.CuentasPorCobrar.ToString();

                var tarjeta = 0; // No se aplica pDatosComplementoImpresionDto.Tarjeta.ToString();

                var fechaRegistro = Convert.ToDateTime(pDatosCopiaDigitalDto.fechaEmision);

                var nombreCliente = pFacturaDto.Sfe_FacturaCabeceraDto.nombreRazonSocial;

                var comanda = 0;// No se aplica pDatosComplementoImpresionDto.Comanda.ToString();

                var nitCliente = pFacturaDto.Sfe_FacturaCabeceraDto.numeroDocumento;

                var estado = "";// No se aplica pDatosComplementoImpresionDto.Estado.ToString();

                #endregion

                DataTable dtres = new DataTable();
                DataTable dtdetalle = new DataTable("dtdetalle");
                DataColumn dtCol = new DataColumn("detalle", typeof(String));

                dtdetalle.Columns.Add(dtCol);
                dtdetalle.Columns.Add("grafico", System.Type.GetType("System.Byte[]")!);
                dtdetalle.Columns.Add("pie1", typeof(String));
                dtdetalle.Columns.Add("pie2", typeof(String));

                if (!System.IO.Directory.Exists("c:\\xmlpos"))
                {
                    System.IO.Directory.CreateDirectory("c:\\xmlpos");
                }

                CreaTicket Imp = new CreaTicket(true, "");

                TicketImpresionFactura Imprimir = new TicketImpresionFactura();

                Imp.TextoCentro(pDatosCopiaDigitalDto.razonSocialEmisor!);

                if (pDatosCopiaDigitalDto.codigoSucursal == 0)
                    Imp.TextoCentro("Casa Matriz");
                else
                    Imp.TextoCentro("Sucursal " + pDatosCopiaDigitalDto.codigoSucursal.ToString().Trim());//Numero de sucursal

                Imp.TextoCentro(pDatosCopiaDigitalDto.DireccionSucursal!.Trim());//Direccion
                Imp.TextoCentro("Telef. " + pDatosCopiaDigitalDto.telefonoSucursal!.Trim() + " " + pDatosCopiaDigitalDto.ciudadSucursal + " - Bolivia");

                Imp.TextoCentro("FACTURA");
                Imp.TextoCentro("----------------------------------------");

                //Imp.LiteralImporte(Imprimir.centrarTexto("Actividad Ecónomica: " + ActividadEconomica));/*CAMBIADO DE POSICION*/
                Imp.TextoCentro("N.I.T. " + pDatosCopiaDigitalDto.nitEmisor);
                Imp.TextoCentro("FACTURA No: " + factura.ToString());
                Imp.LiteralImporte("COD. AUTORIZACION: " + pFacturaDto.Sfe_FacturaCabeceraDto.cuf);
                Imp.TextoCentro("----------------------------------------");

                Imp.TextoIzquierda("Fecha:  " + fechaRegistro.ToShortDateString() + "  Hora:  " + fechaRegistro.ToLongTimeString());
                Imp.LiteralImporte("NIT/CI: " + nitCliente!.Trim());
                Imp.LiteralImporte("Señor(es): " + nombreCliente!.Trim());

                if (estado == "A")
                {
                    Imp.LiteralImporte("----------------------------------------");
                    Imp.LiteralImporte("     ***  A  N  U  L  A  D  A  ***");
                    Imp.LiteralImporte("=----------------------------------------");
                }

                Imp.LiteralImporte("----------------------------------------");

                decimal TotalImporte = 0;

                Imp.EncabezadoVentaSfe();

                foreach (var Fila in pFacturaDto.Sfe_FacturaDetalleDtos)
                {

                    string descripcion = "";

                    string unidad = "Unidad";

                    foreach (var item in pDatosCopiaDigitalDto.HomologacionMostrarDatosDtos)
                    {
                        if (item.CodigoId == Fila.codigoProducto)
                        {
                            unidad = item.Unidad!;
                            break;
                        }
                    }

                    descripcion = Fila.descripcion!.ToString().Trim();

                    Imp.AgregaArticuloSinIceSfe(Imprimir.textoDecimal(Fila.cantidad), Fila.codigoProducto!.Trim(), descripcion
                        , Imprimir.textoDecimal(Fila.precioUnitario), Imprimir.textoDecimal(Fila.montoDescuento)
                        , Imprimir.textoDecimal(Fila.subTotal), unidad!);

                    TotalImporte += Convert.ToDecimal(Convert.ToDecimal(Fila.precioUnitario) * Convert.ToDecimal(Fila.cantidad));//Convert.ToDouble(Fila["Anotado"]);
                }
                Imp.LiteralImporte("----------------------------------------");

                //descuento
                decimal TotalFactura;


                if (Convert.ToDouble(descuento) != 0)
                {
                    TotalFactura = TotalImporte - Convert.ToDecimal(descuento);//(montoVale > 0 ? Convert.ToDouble(descuento) : 0);
                }
                else
                    TotalFactura = TotalImporte;

                var cadenaQr = pDatosCopiaDigitalDto.cadenaQr;

                var archivoCopiaDigital = UtilFunciones.GenerarQR(cadenaQr!, 2, 15);

                if (Convert.ToDecimal(descuento) == TotalImporte || montoVale > 0) // para cobro de vales menores o iguales al cobrado
                {
                    Imp.AgregaTotales("SUB TOTAL:            Bs. ", TotalImporte);
                }
                else
                {
                    Imp.AgregaTotales("SUB TOTAL:            Bs. ", TotalImporte - Convert.ToDecimal(descuento));
                }

                if (montoVale > 0)//(Convert.ToDecimal(descuento) != 0)
                {
                    var textoDesc = montoVale > 0 ? "GIFTCARD" : "[Desc.] ";

                    Imp.AgregaTotales(textoDesc + ": ", Convert.ToDecimal(descuento));
                }

                Imp.AgregaTotales("MONTO A PAGAR:        Bs. ", TotalFactura);

                Imp.AgregaTotales("CREDITO FISCAL:       Bs. ", TotalFactura);

                var Efectivo = Convert.ToDecimal(efectivo);

                var Tarjeta = Convert.ToDecimal(tarjeta);

                var Descuento = montoVale > 0 ? montoVale : Convert.ToDecimal(descuento);

                var CxC = Convert.ToDecimal(cuentasPorCobrar);

                var Cambio = 0; //pDatosComplementoImpresionDto.Cambio;

                if (Efectivo != 0)
                {
                    Imp.AgregaTotales("EFECTIVO:             Bs. ", (decimal)Efectivo);
                }

                if (Tarjeta != 0)
                {
                    Imp.AgregaTotales("Tarjeta:              Bs. ", (decimal)Tarjeta);
                }

                if (CxC != 0)
                {
                    Imp.AgregaTotales("Cuentas por Cobrar:   Bs. ", (decimal)CxC);
                }

                if (Cambio != 0 && CxC == 0 && !(Convert.ToDecimal(descuento) == TotalImporte || montoVale > 0))
                {
                    Imp.AgregaTotales("CAMBIO:               Bs. ", (decimal)Cambio);
                }

                Imp.LiteralImporte("SON: " + NumeroLiteral.ToCardinal(TotalFactura.ToString()).ToUpper());

                Imp.TextoIzquierda("----------------------------------------");

                string archivo = "c:\\xmlpos\\factura.xml";

                dtdetalle.WriteXmlSchema(archivo);
                dtres = dtdetalle;

                DataRow drDet = dtdetalle.NewRow();
                //inserta detalle factura
                drDet["detalle"] = Imp.ticket;
                //inserta grafico

                try
                {
                    Imp.ticket = "";

                    Imp.TextoIzquierda("");
                    Imp.TextoIzquierda("\"Esta factura contribuye al desarrollo");
                    Imp.TextoIzquierda("del país, el uso ilícito será sancionado");
                    Imp.TextoIzquierda("penalmente de acuerdo a Ley\"");
                    Imp.TextoIzquierda("");

                    Imp.ImpresionInicio(pFacturaDto.Sfe_FacturaCabeceraDto.leyenda!.Trim());
                    Imp.TextoIzquierda("");

                    if (pDatosCopiaDigitalDto.tipoEmision == 1)
                    {
                        Imp.ImpresionInicio("\"Este documento es una impresión de un ");
                        Imp.ImpresionInicio("Documento Digital emitido en una ");
                        Imp.ImpresionInicio("Modalidad de Facturación en Línea\"");
                    }
                    else
                    {
                        Imp.ImpresionInicio("\"Este documento es la Representación ");
                        Imp.ImpresionInicio("Gráfica de un Documento Fiscal Digital ");
                        Imp.ImpresionInicio("emitido fuera de línea, verifique su ");
                        Imp.ImpresionInicio("envío con su proveedor o en la página ");
                        Imp.ImpresionInicio("web www.impuestos.gob.bo\"");
                    }

                    drDet["pie1"] = Imp.ticket;

                    Imp.ticket = "";

                    if (estado == "A")
                    {
                        Imp.TextoIzquierda("***  A  N  U  L  A  D  A  ***");
                    }

                    Imp.AgregaSaltoLinea();

                    Imp.TextoIzquierda("Cajero: " + pFacturaDto.Sfe_FacturaCabeceraDto.usuario);

                    if (comanda != 0)
                        Imp.TextoIzquierda("Pedido: " + comanda.ToString());

                    Imp.AgregaSaltoLinea();

                    drDet["pie2"] = Imp.ticket;
                    Imp.ticket = "";

                    dtdetalle.Rows.Add(drDet);

                    Imp.ticket = "";

                    dtres = dtdetalle;

                    FacturaImpresionDto facImp = new FacturaImpresionDto();

                    foreach (DataRow item in dtres.Rows)
                    {
                        facImp.Cabecera = item["detalle"].ToString()!;
                        facImp.Pie1 = item["pie1"].ToString()!;
                        facImp.Pie2 = item["pie2"].ToString()!;
                        //facImp.Grafico = ms.GetBuffer();
                        facImp.numeroFactura = pFacturaDto.Sfe_FacturaCabeceraDto.numeroFactura;
                        facImp.fechaEmision = pDatosCopiaDigitalDto.fechaEmision;
                        facImp.pathArchivo = pDatosCopiaDigitalDto.pathArchivo;
                    }

                    return facImp;
                }
                catch (Exception ex)
                {
                    throw new Exception("picture " + ex.Message, ex);

                }

            }
            catch (Exception ex)
            {
                throw new Exception("genera " + ex.Message, ex);

            }
        }

        public static bool ImprimirFacturaSfePos(Sfe_FacturaCabeceraDto pSfe_FacturaCabeceraDto, List<Sfe_FacturaDetalleDto> pSfe_FacturaDetalleDto, 
                                                DatosCopiaDigitalDto pDatosCopiaDigitalDto) 
        {
            try
            {
                #region Variables Factura

                var factura = pSfe_FacturaCabeceraDto.numeroFactura;

                decimal montoTotal = 0;

                decimal? anotadoTotal = 0;

                decimal? descuentoTotal = 0;

                decimal totalMontoIce = 0;

                var efectivo = pDatosCopiaDigitalDto.Efectivo;

                foreach (var item in pSfe_FacturaDetalleDto)
                {
                    montoTotal += item.subTotal;
                    anotadoTotal += item.subTotal + item.montoDescuento;
                    descuentoTotal += item.montoDescuento;
                    totalMontoIce += item.montoIceEspecifico;
                }

                totalMontoIce = Math.Round(totalMontoIce, 2, MidpointRounding.AwayFromZero);

                montoTotal = Math.Round(montoTotal, 2, MidpointRounding.AwayFromZero);

                anotadoTotal = Math.Round((decimal)anotadoTotal!, 2, MidpointRounding.AwayFromZero);

                totalMontoIce = Math.Round(totalMontoIce, 2, MidpointRounding.AwayFromZero);

                var anotado = anotadoTotal.ToString();

                var montoVale = 0;// No se aplica pDatosComplementoImpresionDto.Vales;

                var descuento = montoVale > 0 ? montoVale.ToString() : descuentoTotal.ToString();

                var cuentasPorCobrar = 0;// No se aplica pDatosComplementoImpresionDto.CuentasPorCobrar.ToString();

                var tarjeta = 0; // No se aplica pDatosComplementoImpresionDto.Tarjeta.ToString();

                var fechaRegistro = Convert.ToDateTime(pDatosCopiaDigitalDto.fechaEmision);

                var nombreCliente = pSfe_FacturaCabeceraDto.nombreRazonSocial;

                var comanda = 0;// No se aplica pDatosComplementoImpresionDto.Comanda.ToString();

                var nitCliente = pSfe_FacturaCabeceraDto.numeroDocumento;

                var estado = "";// No se aplica pDatosComplementoImpresionDto.Estado.ToString();

                #endregion

                DataTable dtres = new DataTable();
                DataTable dtdetalle = new DataTable("dtdetalle");
                DataColumn dtCol = new DataColumn("detalle", typeof(String));

                dtdetalle.Columns.Add(dtCol);
                dtdetalle.Columns.Add("grafico", System.Type.GetType("System.Byte[]")!);
                dtdetalle.Columns.Add("pie1", typeof(String));
                dtdetalle.Columns.Add("pie2", typeof(String));

                if (!System.IO.Directory.Exists("c:\\xmlpos"))
                {
                    System.IO.Directory.CreateDirectory("c:\\xmlpos");
                }

                TicketImpresionFactura Imprimir = new TicketImpresionFactura();
                Imprimir.FontSizePedido = 8;

                Imprimir.AddHeaderLine(pDatosCopiaDigitalDto.razonSocialEmisor!);

                Imprimir.AddBoldHeaderLine("Sucursal" + " " + pDatosCopiaDigitalDto.codigoSucursal.ToString());//Numero de sucursal
                Imprimir.AddHeaderLine(pDatosCopiaDigitalDto.DireccionSucursal!.Trim());//Direccion
                Imprimir.AddHeaderLine("Telef. " + pDatosCopiaDigitalDto.telefonoSucursal!.Trim() + " " + pDatosCopiaDigitalDto.ciudadSucursal + " - Bolivia");

                if(pSfe_FacturaCabeceraDto.codigoDocumentoSector == 6)
                {
                    Imprimir.AddHeaderLine("FACTURA DE SERVICIOS TURISTICOS Y HOSPEDAJE");
                    Imprimir.AddHeaderLine("(Sin Derecho a Crédito Fiscal)");
                    Imprimir.AddHeaderLine("----------------------------------------"); 
                }
                else
                {
                    Imprimir.AddHeaderLine("FACTURA");
                    Imprimir.AddHeaderLine("(Con Derecho a Crédito Fiscal)");
                    Imprimir.AddHeaderLine("----------------------------------------");
                }
                

                Imprimir.AddHeaderLine("N.I.T. " + pDatosCopiaDigitalDto.nitEmisor);
                Imprimir.AddHeaderLine("FACTURA No: " + factura.ToString());
                Imprimir.AddHeaderLine("COD. AUTORIZACION: " + pSfe_FacturaCabeceraDto.cuf);
                Imprimir.AddHeaderLine("----------------------------------------");

                Imprimir.AddSubHeaderLine("Fecha:  " + fechaRegistro.ToShortDateString() + "  Hora:  " + fechaRegistro.ToLongTimeString());
                Imprimir.AddSubHeaderLine("NIT/CI: " + nitCliente!.Trim());
                Imprimir.AddSubHeaderLine("Señor(es): " + nombreCliente!.Trim());

                if (pSfe_FacturaCabeceraDto.codigoDocumentoSector == 2)
                {
                    Imprimir.AddSubHeaderLine("");
                    Imprimir.AddSubHeaderLine("Periodo Facturado: " + pSfe_FacturaCabeceraDto.periodoFacturado!);
                }

                if (estado == "A")
                {
                    Imprimir.AddSubHeaderLine("----------------------------------------");
                    Imprimir.AddSubHeaderLine("     ***  A  N  U  L  A  D  A  ***");
                    //Imprimir.AddSubHeaderLine("fecha Anulacion:" + Fecha_Anulacion.ToShortDateString() + " - " + Fecha_Anulacion.ToLongTimeString());
                    Imprimir.AddSubHeaderLine("=----------------------------------------");
                }

                Imprimir.AddSubHeaderLine("----------------------------------------");

                foreach (var Fila in pSfe_FacturaDetalleDto)
                {
                    string descripcion = "";

                    string unidad = "Unidad";

                    foreach (var item in pDatosCopiaDigitalDto.HomologacionMostrarDatosDtos)
                    {
                        if (Fila.unidadMedida == item.UnidadIdSin)
                        {
                            unidad = item.Unidad!;
                            break;
                        }
                    }

                    decimal ice = Fila.montoIceEspecifico;

                    if (Fila.descripcion!.Trim().Length > 23)
                        descripcion = Fila.descripcion.ToString().Trim().Substring(0, 23);
                    else
                        descripcion = Fila.descripcion.ToString().Trim();

                    if(totalMontoIce > 0)
                        Imprimir.AddItemSfeIce(Imprimir.textoDecimal(Fila.cantidad), Fila.codigoProducto!.Trim(), descripcion
                                        , Imprimir.textoDecimalIce(Fila.precioUnitario), Imprimir.textoDecimalIce(Fila.montoDescuento)
                                        , Imprimir.textoDecimalIce(Fila.montoIceEspecifico), Imprimir.textoDecimalIce(Fila.subTotal), unidad);  
                    else
                    {
                        Imprimir.AddItemSfe(Imprimir.textoDecimal(Fila.cantidad), Fila.codigoProducto!.Trim(), descripcion
                                        , Imprimir.textoDecimal(Fila.precioUnitario), Imprimir.textoDecimal(Fila.montoDescuento)
                                        , Imprimir.textoDecimal(Fila.subTotal), unidad); 
                    }
                }

                //descuento
                decimal TotalFactura;

                TotalFactura = montoTotal;

                Imprimir.HeaderImage = System.Drawing.Image.FromFile(@"C:\xmlpos\codigoqr.jpg");

                Imprimir.AddTotal("SUB TOTAL:            Bs. ", Imprimir.textoDecimal(montoTotal));

                Imprimir.AddTotal("DESC. ADICIONAL:      Bs. ", Imprimir.textoDecimal(pSfe_FacturaCabeceraDto.descuentoAdicional));

                Imprimir.AddTotal("TOTAL:                Bs. ", Imprimir.textoDecimal(montoTotal - pSfe_FacturaCabeceraDto.descuentoAdicional));

                if (totalMontoIce > 0)
                    Imprimir.AddTotal("TOTAL ICE :           Bs. ", Imprimir.textoDecimal(totalMontoIce));

                if (pSfe_FacturaCabeceraDto.montoGiftCard > 0)
                {
                    var textoDesc = "GIFTCARD";

                    Imprimir.AddTotal(textoDesc + ": ", Imprimir.textoDecimal(pSfe_FacturaCabeceraDto.montoGiftCard));
                }

                Imprimir.AddTotal("MONTO A PAGAR:        Bs. ", Imprimir.textoDecimal(montoTotal - pSfe_FacturaCabeceraDto.descuentoAdicional - pSfe_FacturaCabeceraDto.montoGiftCard));

                Imprimir.AddTotal("CREDITO FISCAL:       Bs. ", Imprimir.textoDecimal(montoTotal - totalMontoIce - pSfe_FacturaCabeceraDto.descuentoAdicional - pSfe_FacturaCabeceraDto.montoGiftCard));

                var Efectivo = Convert.ToDecimal(efectivo);

                var Tarjeta = Convert.ToDecimal(tarjeta);

                var Descuento = montoVale > 0 ? montoVale : Convert.ToDecimal(descuento);

                var CxC = Convert.ToDecimal(cuentasPorCobrar);

                var Cambio = 0; //pDatosComplementoImpresionDto.Cambio;

                if (Efectivo != 0)
                {
                    Imprimir.AddTotal("EFECTIVO:             Bs. ", Imprimir.textoDecimal((decimal)Efectivo));
                }

                if (Tarjeta != 0)
                {
                    Imprimir.AddTotal("Tarjeta:              Bs. ", Imprimir.textoDecimal((decimal)Tarjeta));
                }

                if (CxC != 0)
                {
                    Imprimir.AddTotal("Cuentas por Cobrar:   Bs. ", Imprimir.textoDecimal((decimal)CxC));
                }

                if (Cambio != 0 && CxC == 0 && !(Convert.ToDecimal(descuento) == montoTotal || montoVale > 0))
                {
                    Imprimir.AddTotal("CAMBIO:               Bs. ", Imprimir.textoDecimal((decimal)Cambio));
                }

                Imprimir.AddSumaryLine("SON: " + NumeroLiteral.ToCardinal(montoTotal.ToString()).ToUpper());

                Imprimir.AddSumaryLine("----------------------------------------");

                string archivo = "c:\\xmlpos\\factura.xml";

                dtdetalle.WriteXmlSchema(archivo);
                dtres = dtdetalle;

                Imprimir.AddFooterLine("");
                Imprimir.AddFooterLine("");
                Imprimir.AddFooterLine("");
                Imprimir.AddFooterLine("\"Esta factura contribuye al desarrollo");
                Imprimir.AddFooterLine("del país, el uso ilícito será sancionado");
                Imprimir.AddFooterLine("penalmente de acuerdo a Ley\"");
                Imprimir.AddFooterLine("");

                Imprimir.AddFooterLine(pSfe_FacturaCabeceraDto.leyenda!.Trim());
                Imprimir.AddFooterLine("");

                if (pDatosCopiaDigitalDto.tipoEmision == 1)
                {
                    Imprimir.AddFooterLine("\"Este documento es una impresión de un ");
                    Imprimir.AddFooterLine("Documento Digital emitido en una ");
                    Imprimir.AddFooterLine("Modalidad de Facturación en Línea\"");
                }
                else
                {
                    Imprimir.AddFooterLine("\"Este documento es la Representación ");
                    Imprimir.AddFooterLine("Gráfica de un Documento Fiscal Digital ");
                    Imprimir.AddFooterLine("emitido fuera de línea, verifique su ");
                    Imprimir.AddFooterLine("envío con su proveedor o en la página ");
                    Imprimir.AddFooterLine("web www.impuestos.gob.bo\"");
                }

                if (estado == "A")
                {
                    Imprimir.AddFooterLine("***  A  N  U  L  A  D  A  ***");
                }

                Imprimir.AddFooterLine("");
                Imprimir.AddFooterLine("Cajero: " + pSfe_FacturaCabeceraDto.usuario);

                if(comanda != 0)
                    Imprimir.AddFooterLinePedido("Pedido: " + comanda.ToString());

                //Imprimir.AddFooterLine(Imprimir.centrarTexto("Terminal:" + pDatosComplementoImpresionDto.PuntoVenta));

                Imprimir.AddFooterLine(" ");
                Imprimir.AddFooterLine(" ");

                if (totalMontoIce > 0)
                    Imprimir.PrintTicket(Imprimir.NombreImpresora(), true);
                else
                    Imprimir.PrintTicket(Imprimir.NombreImpresora(), false);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }          
        }

        public static bool ImprimirFacturaManualSfePos(Sfe_FacturaCabeceraDto pSfe_FacturaCabeceraDto, List<Sfe_FacturaDetalleDto> pSfe_FacturaDetalleDtos, DatosCopiaDigitalDto pDatosCopiaDigitalDto)
        {
            try
            {
                #region Variables Factura

                var factura = pSfe_FacturaCabeceraDto.numeroFactura;

                decimal montoTotal = 0;

                decimal? anotadoTotal = 0;

                decimal? descuentoTotal = 0;

                foreach (var item in pSfe_FacturaDetalleDtos)
                {
                    montoTotal += item.subTotal;
                    anotadoTotal += item.subTotal + item.montoDescuento;
                    descuentoTotal += item.montoDescuento;
                }

                var monto = montoTotal.ToString(); // cobrado

                //var efectivo = 0; // No se aplica pDatosComplementoImpresionDto.Efectivo;

                var anotado = anotadoTotal.ToString();

                var montoVale = 0;// No se aplica pDatosComplementoImpresionDto.Vales;

                var descuento = montoVale > 0 ? montoVale.ToString() : descuentoTotal.ToString();

                //var cuentasPorCobrar = 0;// No se aplica pDatosComplementoImpresionDto.CuentasPorCobrar.ToString();

                //var tarjeta = 0; // No se aplica pDatosComplementoImpresionDto.Tarjeta.ToString();

                var fechaRegistro = Convert.ToDateTime(pDatosCopiaDigitalDto.fechaEmision);

                var nombreCliente = pSfe_FacturaCabeceraDto.nombreRazonSocial;

                //var comanda = 0;// No se aplica pDatosComplementoImpresionDto.Comanda.ToString();

                var nitCliente = pSfe_FacturaCabeceraDto.numeroDocumento;

                var estado = "";// No se aplica pDatosComplementoImpresionDto.Estado.ToString();

                #endregion

                DataTable dtres = new DataTable();
                DataTable dtdetalle = new DataTable("dtdetalle");
                DataColumn dtCol = new DataColumn("detalle", typeof(String));

                dtdetalle.Columns.Add(dtCol);
                dtdetalle.Columns.Add("grafico", System.Type.GetType("System.Byte[]")!);
                dtdetalle.Columns.Add("pie1", typeof(String));
                dtdetalle.Columns.Add("pie2", typeof(String));

                if (!System.IO.Directory.Exists("c:\\xmlpos"))
                {
                    System.IO.Directory.CreateDirectory("c:\\xmlpos");
                }

                TicketImpresionFactura Imprimir = new TicketImpresionFactura();
                Imprimir.FontSizePedido = 8;

                Imprimir.AddHeaderLine(pDatosCopiaDigitalDto.razonSocialEmisor!);
                if (pDatosCopiaDigitalDto.codigoSucursal == 0)
                    Imprimir.AddBoldHeaderLine("Casa Matriz");
                else
                    Imprimir.AddBoldHeaderLine("Sucursal" + " " + pDatosCopiaDigitalDto.codigoSucursal.ToString());//Numero de sucursal

                Imprimir.AddHeaderLine(pDatosCopiaDigitalDto.DireccionSucursal!.Trim());//Direccion
                Imprimir.AddHeaderLine("Telef. " + pDatosCopiaDigitalDto.telefonoSucursal!.Trim() + " " + pDatosCopiaDigitalDto.ciudadSucursal + " - Bolivia");

                Imprimir.AddHeaderLine("FACTURA CONTINGENCIA");
                Imprimir.AddHeaderLine("----------------------------------------"); // LineasGuion();

                Imprimir.AddHeaderLine("N.I.T. " + pDatosCopiaDigitalDto.nitEmisor);
                Imprimir.AddHeaderLine("FACTURA No: " + factura.ToString());
                Imprimir.AddHeaderLine("COD. CAFC: " + pSfe_FacturaCabeceraDto.cafc);
                Imprimir.AddHeaderLine("COD. Autorizacion: " + pSfe_FacturaCabeceraDto.cuf);
                Imprimir.AddHeaderLine("----------------------------------------");

                Imprimir.AddSubHeaderLine("Fecha:  " + fechaRegistro.ToShortDateString() + "  Hora:  " + fechaRegistro.ToLongTimeString());
                Imprimir.AddSubHeaderLine("NIT/CI: " + nitCliente!.Trim());
                Imprimir.AddSubHeaderLine("Señor(es): " + nombreCliente!.Trim());


                if (estado == "A")
                {
                    Imprimir.AddSubHeaderLine("----------------------------------------");
                    Imprimir.AddSubHeaderLine("     ***  A  N  U  L  A  D  A  ***");
                    //Imprimir.AddSubHeaderLine("fecha Anulacion:" + Fecha_Anulacion.ToShortDateString() + " - " + Fecha_Anulacion.ToLongTimeString());
                    Imprimir.AddSubHeaderLine("=----------------------------------------");
                }

                Imprimir.AddSubHeaderLine("----------------------------------------");

                decimal TotalImporte = 0;

                foreach (var Fila in pSfe_FacturaDetalleDtos)
                {

                    string descripcion = "";

                    string unidad = "Unidad";

                    foreach (var item in pDatosCopiaDigitalDto.HomologacionMostrarDatosDtos)
                    {
                        if (item.CodigoId == Fila.codigoProducto)
                        {
                            unidad = item.Unidad!;
                            break;
                        }
                    }
                    decimal ice = 0;

                    //if (Fila.descripcion.Trim().Length > 23)
                    //    descripcion = Fila.descripcion.ToString().Trim().Substring(0, 23);
                    //else
                    descripcion = Fila.descripcion!.ToString().Trim();

                    if(Fila.montoIceEspecifico > 0)
                    Imprimir.AddItemSfe(Imprimir.textoDecimal(Fila.cantidad), Fila.codigoProducto!.Trim(), descripcion
                                    , Imprimir.textoDecimal(Fila.precioUnitario), Imprimir.textoDecimal(Fila.montoDescuento)
                                    , Imprimir.textoDecimal(Fila.subTotal), unidad); // Convert.ToDouble(Fila["UNIT"]), 
                    else
                        Imprimir.AddItemSfeIce(Imprimir.textoDecimal(Fila.cantidad), Fila.codigoProducto!.Trim(), descripcion
                                    , Imprimir.textoDecimal(Fila.precioUnitario), Imprimir.textoDecimal(Fila.montoDescuento)
                                    , Imprimir.textoDecimal(ice), Imprimir.textoDecimal(Fila.subTotal), unidad); // Convert.ToDouble(Fila["UNIT"]), 


                    TotalImporte += Convert.ToDecimal(Convert.ToDecimal(Fila.precioUnitario) * Convert.ToDecimal(Fila.cantidad));//Convert.ToDouble(Fila["Anotado"]);
                }

                //descuento
                decimal TotalFactura;


                if (Convert.ToDouble(descuento) != 0)
                {
                    TotalFactura = TotalImporte - Convert.ToDecimal(descuento);//(montoVale > 0 ? Convert.ToDouble(descuento) : 0);
                }
                else
                    TotalFactura = TotalImporte;



                if (Convert.ToDecimal(descuento) == TotalImporte || montoVale > 0) // para cobro de vales menores o iguales al cobrado
                {
                    Imprimir.AddTotal("SUB TOTAL:            Bs. ", Imprimir.textoDecimal((decimal)TotalImporte));
                }
                else
                {
                    Imprimir.AddTotal("SUB TOTAL:            Bs. ", Imprimir.textoDecimal((decimal)TotalImporte - Convert.ToDecimal(descuento)));
                }

                Imprimir.AddSumaryLine("SON: " + NumeroLiteral.ToCardinal(TotalFactura.ToString()).ToUpper());

                Imprimir.AddSumaryLine("----------------------------------------");


                if (estado == "A")
                {
                    Imprimir.AddFooterLine("***  A  N  U  L  A  D  A  ***");
                }

                Imprimir.AddFooterLine("");
                Imprimir.AddFooterLine("Cajero: " + pSfe_FacturaCabeceraDto.usuario);


                Imprimir.AddFooterLine(" ");
                Imprimir.AddFooterLine(" ");

                //if (!pDatosComplementoImpresionDto.ReimprimirFactura)
                Imprimir.PrintTicket(Imprimir.NombreImpresora(), true);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

        }
        #endregion Impresion Factura

        #region Impresion Bucher
        public static bool ImprimirNotaRemision(Sfe_FacturaCabeceraDto pSfe_FacturaCabeceraDto, List<Sfe_FacturaDetalleDto> pSfe_FacturaDetalleDtos, DatosCopiaDigitalDto pDatosCopiaDigitalDto)
        {
            TicketImpresionFactura Imprimir = new TicketImpresionFactura();
            Imprimir.FontSizePedido = 8;

            Imprimir.AddHeaderLine(pDatosCopiaDigitalDto.razonSocialEmisor!);

            Imprimir.AddBoldHeaderLine("Sucursal" + " " + pDatosCopiaDigitalDto.codigoSucursal.ToString());
            Imprimir.AddHeaderLine("Telef. " + pDatosCopiaDigitalDto.telefonoSucursal!.Trim() + " " + pDatosCopiaDigitalDto.ciudadSucursal + " - Bolivia");

            Imprimir.AddHeaderLine("----------------------------------------");
            Imprimir.AddHeaderLine("NOTA DE REMISION");
            Imprimir.AddHeaderLine("FACTURA No: " + pSfe_FacturaCabeceraDto.numeroFactura.ToString());
            Imprimir.AddHeaderLine("----------------------------------------");

            Imprimir.AddSubHeaderLine("Fecha:  " + Convert.ToDateTime(pDatosCopiaDigitalDto.fechaEmision).ToShortDateString() + "  Hora:  " + Convert.ToDateTime(pDatosCopiaDigitalDto.fechaEmision).ToLongTimeString());
            Imprimir.AddSubHeaderLine("Señor(es): " + pSfe_FacturaCabeceraDto.nombreRazonSocial!.Trim());

            decimal TotalImporte = 0;

            Imprimir.AddSubHeaderLine("----------------------------------------");
            foreach (var Fila in pSfe_FacturaDetalleDtos)
            {

                string descripcion = "";

                string unidad = "Unidad";

                foreach (var item in pDatosCopiaDigitalDto.HomologacionMostrarDatosDtos)
                {
                    if (Fila.unidadMedida == item.UnidadIdSin)
                    {
                        unidad = item.Unidad!;
                        break;
                    }
                }

                decimal ice = 0;

                if (Fila.descripcion!.Trim().Length > 23)
                    descripcion = Fila.descripcion.ToString().Trim().Substring(0, 23);
                else
                    descripcion = Fila.descripcion.ToString().Trim();

                if(Fila.montoIceEspecifico > 0)
                    Imprimir.AddItemSfeIce(Imprimir.textoDecimal(Fila.cantidad), Fila.codigoProducto!.Trim(), descripcion
                                , Imprimir.textoDecimal(Fila.precioUnitario), Imprimir.textoDecimal(Fila.montoDescuento)
                                , Imprimir.textoDecimal(ice), Imprimir.textoDecimal(Fila.subTotal), unidad); // Convert.ToDouble(Fila["UNIT"]), 
                else
                    Imprimir.AddItemSfe(Imprimir.textoDecimal(Fila.cantidad), Fila.codigoProducto!.Trim(), descripcion
                                , Imprimir.textoDecimal(Fila.precioUnitario), Imprimir.textoDecimal(Fila.montoDescuento)
                                , Imprimir.textoDecimal(Fila.subTotal), unidad);

                TotalImporte += Fila.subTotal;//Convert.ToDecimal(Convert.ToDecimal(Fila.precioUnitario) * Convert.ToDecimal(Fila.cantidad));//Convert.ToDouble(Fila["Anotado"]);
            }

            Imprimir.AddTotal("TOTAL:            Bs. ", Imprimir.textoDecimal((decimal)TotalImporte));

            Imprimir.PrintTicket(Imprimir.NombreImpresora(), true);

            return true;

        }
        #endregion Impresion Buocher

        public static string generaCopiaDigitalPos(FacturaImpresionDto dtimp, bool pActivaSfe = false)
        {
            try
            {
                var fechayyyyMMddHHmmss = Funciones.FechaToStringIso4(Convert.ToDateTime(dtimp.fechaEmision));

                var nombreArchivo = fechayyyyMMddHHmmss + "_" + dtimp.numeroFactura.ToString() + ".pdf";

                var archivo = dtimp.pathArchivo + nombreArchivo;

                string lcrutaCopia = Principal.WDIR_COPIA_DIGITAL!;

                if (!System.IO.Directory.Exists(@"c:\xmlpos"))
                {
                    System.IO.Directory.CreateDirectory(@"c:\xmlpos");
                }

                var swExisteDir = false;

                if (System.IO.Directory.Exists(lcrutaCopia))
                    swExisteDir = true;

                if (swExisteDir)
                {
                    string cfecha = Funciones.FechaToStringIso(Convert.ToDateTime(dtimp.fechaEmision));

                    if (!System.IO.Directory.Exists(lcrutaCopia + @"\\" + cfecha))
                    {
                        System.IO.Directory.CreateDirectory(lcrutaCopia + @"\\" + cfecha);
                    }

                    float fontSize = 8;

                    var dirFont = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Fonts\");

                    var font = dirFont + @"lucon.ttf";

                    FontProgram fontProgram = FontProgramFactory.CreateFont(font);

                    PdfFont bf = PdfFontFactory.CreateFont(fontProgram, PdfEncodings.WINANSI);

                    string copiadigital = lcrutaCopia + @"\\" + cfecha + @"\\" + nombreArchivo;

                    using (var writer = new PdfWriter(copiadigital))
                    {
                        using (var pdf = new PdfDocument(writer))
                        {                              

                            iText.Kernel.Geom.PageSize pagesize = new iText.Kernel.Geom.PageSize(216, 216 * 10);

                            iText.Layout.Document pdfDoc = new iText.Layout.Document(pdf, pagesize); // iText.Kernel.Geom.PageSize.LEDGER

                            pdfDoc.SetMargins(5,10,0,10);

                            pdfDoc.SetFontSize(fontSize);

                            //pdfDoc.SetTextAlignment(TextAlignment.JUSTIFIED);

                            pdfDoc.SetFont(bf);

                            pdfDoc.Add(new Paragraph(""));

                            pdfDoc.Add(new Paragraph(dtimp.Cabecera!).SetTextAlignment(TextAlignment.CENTER)); //

                            pdfDoc.Add(new Paragraph(dtimp.Cabecera2!)); //.SetTextAlignment(TextAlignment.LEFT)

                            pdfDoc.Add(new Paragraph(dtimp.Cabecera3!)); //.SetTextAlignment(TextAlignment.JUSTIFIED)

                            pdfDoc.Add(new Paragraph(dtimp.Detalle!).SetTextAlignment(TextAlignment.RIGHT)); //

                            pdfDoc.Add(new Paragraph(dtimp.Totales!).SetTextAlignment(TextAlignment.RIGHT)); //

                            pdfDoc.Add(new Paragraph(dtimp.Literal!)); // .SetTextAlignment(TextAlignment.LEFT)

                            if (File.Exists(@"C:\xmlpos\codigoqr.jpg"))
                            {
                                ImageData imageData = ImageDataFactory.Create(@"C:\xmlpos\codigoqr.jpg");

                                iText.Layout.Element.Image img = new iText.Layout.Element.Image(imageData);

                                img.ScaleToFit(80, 80);

                                //img.SetFixedPosition(pdfDoc.GetLeftMargin() + 90, pdfDoc.GetBottomMargin() - 90);

                                pdfDoc.Add(new Paragraph("").Add(img).SetTextAlignment(TextAlignment.CENTER));
                            }

                            pdfDoc.Add(new Paragraph(dtimp.Pie1!.ToString()));

                            pdfDoc.Add(new Paragraph(dtimp.Pie2!.ToString()));

                            pdfDoc.Close();
                        }
                    }

                    return copiadigital;
                }
                else
                {
                    MessageBox.Show("La carpeta para copias digitales no esta disponible, por favor revise la conexion con dicha carpeta", "Mensaje al Usuario");

                    return "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Mensaje al Usuario");

                return "";
            }
        }
    }

    #region Impresion Pos
    public class CreaTicket
    {
        public string ticket = "";

        string? parte1, parte2;

        bool ImpPredeterminada { get; set; }

        string impresora; 

        int max, cort;

        int maxChar { get; set; }

        public CreaTicket(bool Predeterminada, string NomImpresora, int pMaxChar = 40)
        {
            if (Predeterminada)
                impresora = NombreImpresora();//RutaImpresora(NombreImpresora());
            else
                impresora = NomImpresora; ;// RutaImpresora(NomImpresora);

            maxChar = pMaxChar;
        }

        public void LineasGuion()
        {
            var guiones = "----------------------------------------".Substring(0,maxChar);
            ticket += guiones + "\n";   // agrega lineas separadoras -
                                                                      //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime linea
        }

        public void LineasAsterisco()
        {
            var asteriscos = "****************************************".Substring(0, maxChar);
            ticket += asteriscos + "\n";   // agrega lineas separadoras *
                                                                      //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime linea
        }

        public void LineasIgual()
        {
            var iguales = "========================================".Substring(0,max);
            ticket += iguales + "\n";   // agrega lineas separadoras =
                                                                      //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime linea
        }

        public void LineasTotales()
        {
            var linTotales =  "___________".PadLeft(maxChar - 11);
            ticket += linTotales + "\n";    // agrega lineas de total
                                                                       //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime linea
        }

        /// <summary>   Encabezado venta. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>

        public void EncabezadoVenta(bool NuevoSFV)
        {
            //if(NuevoSFV)
            //    ticket += "Can Codigo Articulo      P.Unit  Importe\n";   // agrega lineas de  encabezados
            //else
            //    ticket += "Can Articulo             P.Unit  Importe\n";   // agrega lineas de  encabezados

            if (NuevoSFV)
                ticket += "Cant Codigo Detalle      P.Unit SubTotal\n";   // agrega lineas de  encabezados
            else
                ticket += "Cant Detalle             P.Unit SubTotal\n";   // agrega lineas de  encabezados
                                                                          //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        public void EncabezadoVentaSfe()
        {
            if(maxChar == 40)
            {
                ticket += "Cant Detalle Unid. P.Unit Desc. SubTotal\n";   // agrega lineas de  encabezados
                ticket += "----------------------------------------\n";
            }
            else
            {
                ticket += "Cant Det Unid. P.Unit Desc. SubTotal\n";   // agrega lineas de  encabezados
                ticket += "----------------------------------------\n";
            }
               
        }

        public void EncabezadoVentaIceSfe()
        {
            if (maxChar == 40)
            {
                ticket += "Cant Detalle P.Unit  Desc  Ice  SubTotal\n";   // agrega lineas de  encabezados
                ticket += "----------------------------------------\n";
            }
            else
            {
                ticket += "Cant Det P.Unit  Desc. Ice  SubTotal\n";   // agrega lineas de  encabezados
                ticket += "----------------------------------------\n";
            }

        }

        public void TextoIzquierda(string par1)
        {
            max = par1.Length;
            if (max > maxChar)                                 // **********
            {
                cort = max - maxChar;
                parte1 = par1.Remove(maxChar, cort);        // si es mayor que maxChar caracteres, lo corta
            }
            else { parte1 = par1; }                      // **********
            ticket += parte1 + "\n";
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        public void TextoDerecha(string par1)
        {
            //ticket = "";
            max = par1.Length;
            if (max > maxChar)                                 // **********
            {
                cort = max - maxChar;
                parte1 = par1.Remove(maxChar, cort);           // si es mayor que maxChar caracteres, lo corta
            }
            else { parte1 = par1; }                      // **********
            max = maxChar - par1.Length;                     // obtiene la cantidad de espacios para llegar a maxChar
            for (int i = 0; i < max; i++)
            {
                ticket += " ";                          // agrega espacios para alinear a la derecha
            }
            ticket += parte1 + "\n";                    //Agrega el texto
                                                        //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Texto centro. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="par1"> The first par. </param>

        public void TextoCentro(string par1)
        {
            //ticket = "";
            max = par1.Length;
            if (max > maxChar)                                 // **********
            {
                cort = max - maxChar;
                parte1 = par1.Remove(maxChar, cort);          // si es mayor que maxChar caracteres, lo corta
            }
            else { parte1 = par1; }                      // **********
            max = (int)(maxChar - parte1.Length) / 2;         // saca la cantidad de espacios libres y divide entre dos
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios antes del texto a centrar
            }                                            // **********
            ticket += parte1 + "\n";
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Texto extremos. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="par1"> The first par. </param>
        /// <param name="par2"> The second par. </param>

        public void TextoExtremos(string par1, string par2)
        {
            max = par1.Length;
            if (max > 24)                                 // **********
            {
                cort = max - 24;
                parte1 = par1.Remove(24, cort);          // si par1 es mayor que 18 lo corta
            }
            else { parte1 = par1; }                      // **********
            ticket += parte1;                             // agrega el primer parametro
            max = par2.Length;
            if (max > 24)                                 // **********
            {
                cort = max - 24;
                parte2 = par2.Remove(24, cort);          // si par2 es mayor que 18 lo corta
            }
            else { parte2 = par2; }
            max = maxChar - (parte1.Length + parte2.Length);
            for (int i = 0; i < max; i++)                 // **********
            {
                ticket += " ";                            // Agrega espacios para poner par2 al final
            }                                             // **********
            ticket += parte2 + "\n";                     // agrega el segundo parametro al final
                                                         //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Agrega totales. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="par1">     The first par. </param>
        /// <param name="total">    Number of. </param>

        public void AgregaTotales(string par1, decimal total)
        {
            max = ("      " + par1).Length;

            if (max > 27)                                 // **********
            {
                cort = max - 27;
                parte1 = ("      " + par1).Remove(27, cort);          // si es mayor que 25 lo corta
            }
            else
            {
                parte1 = ("      " + par1);
            }
            // **********
            ticket += parte1;

            parte2 = string.Format("{0:0.00}", decimal.Parse(total.ToString(), NumberStyles.Currency));

            max = maxChar - ((parte1).Length + parte2.Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios para poner el valor de moneda al final
            }                                            // **********
            ticket += parte2 + "\n";
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        public void AgregaTotales2(string par1, decimal total)
        {
            max = (par1).Length;
            if (max > 27)                                 // **********
            {
                cort = max - 27;
                parte1 = (par1).Remove(27, cort);          // si es mayor que 25 lo corta
            }
            else { parte1 = (par1); }                      // **********
            ticket += parte1;
            //parte2 = total.ToString("c");
            parte2 = string.Format("{0:0.00}", decimal.Parse(total.ToString(), NumberStyles.Currency));//total.ToString();
            max = maxChar - ((par1).Length + parte2.Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios para poner el valor de moneda al final
            }                                            // **********
            ticket += parte2 + "\n";
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Agrega totales calidad. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="par1">     The first par. </param>
        /// <param name="total">    Number of. </param>

        public void AgregaTotalesCalidad(string par1, decimal total)
        {
            max = par1.Length;
            if (max > 33)                                 // **********
            {
                cort = max - 33;
                parte1 = par1.Remove(33, cort);          // si es mayor que 25 lo corta
            }
            else { parte1 = par1; }                      // **********
            ticket += parte1;
            //parte2 = total.ToString("c");
            parte2 = string.Format("{0:0.00}", decimal.Parse(total.ToString(), NumberStyles.Currency));//total.ToString();
            max = maxChar - (parte1.Length + parte2.Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios para poner el valor de moneda al final
            }                                            // **********
            ticket += parte2 + "\n";
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Agrega articulo. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="par1">     The first par. </param>
        /// <param name="cant">     The cant. </param>
        /// <param name="precio">   The precio. </param>
        /// <param name="total">    Number of. </param>

        public void AgregaArticulo(string par1, int cant, decimal precio, decimal total)
        {
            if (cant.ToString().Length <= 3 && precio.ToString().Length <= 10 && total.ToString().Length <= 11) // valida que cant precio y total esten dentro de rango
            {
                string cantidad;                   // agrega articulo
                cantidad = cant.ToString().Trim();
                max = 3 - cant.ToString().Trim().Length;//(3 - cant.ToString().Length) + (16 - parte1.Length);
                max += 1;
                for (int i = 0; i < max; i++)                // **********
                {
                    cantidad += " ";                           // Agrega espacios para poner el valor de cantidad
                }
                ticket += cantidad;                   // agrega cantidad
                max = par1.Length;
                if (max > 19)                                 // **********
                {
                    cort = max - 19;
                    parte1 = par1.Remove(19, cort);          // corta a 16 la descripcion del articulo
                }
                else { parte1 = par1; }                      // **********
                max = 19 - parte1.Length;
                for (int i = 0; i < max; i++)                // **********
                {
                    parte1 += " ";                           // Agrega espacios para poner el valor de cantidad
                }
                ticket = ticket + parte1;

                ///////////////////////////////////////////////////////
                //max = par1.Length;
                //if (max > 16)                                 // **********
                //{
                //    cort = max - 16;
                //    parte1 = par1.Remove(16, cort);          // corta a 16 la descripcion del articulo
                //}
                //else { parte1 = par1; }                      // **********
                //ticket = parte1;                             // agrega articulo
                //max = (3 - cant.ToString().Length) + (16 - parte1.Length);
                //for (int i = 0; i < max; i++)                // **********
                //{
                //    ticket += " ";                           // Agrega espacios para poner el valor de cantidad
                //}
                //ticket += cant.ToString();                   // agrega cantidad
                ///////////////////////////////////////////////////////
                ////max = 10 - (precio.ToString("c").Length);
                //max = 10 - (precio.ToString().Length);
                //for (int i = 0; i < max; i++)                // **********
                //{
                //    ticket += " ";                           // Agrega espacios
                //}                                            // **********
                ////ticket += precio.ToString("c"); // agrega precio
                //ticket += precio.ToString(); 
                //max = 11 - (total.ToString().Length);
                //for (int i = 0; i < max; i++)                // **********
                //{
                //    ticket += " ";                           // Agrega espacios
                //}                                            // **********
                ////ticket += total.ToString("c") + "\n"; // agrega precio
                //ticket += total.ToString().TrimEnd() + "\n";
                ///////////////////////////////////////////////////////
                //max = 10 - (precio.ToString("c").Length);
                string precio2;
                precio2 = string.Format("{0:0.00}", decimal.Parse(precio.ToString(), NumberStyles.Currency));
                max = 8 - (precio2.ToString().Length);
                for (int i = 0; i < max; i++)                // **********
                {
                    ticket += " ";                           // Agrega espacios
                }                                            // **********
                                                             //ticket += precio.ToString("c"); // agrega precio
                ticket += precio2.ToString();
                string total2;
                total2 = string.Format("{0:0.00}", decimal.Parse(total.ToString(), NumberStyles.Currency));
                max = 9 - (total2.ToString().Length);
                for (int i = 0; i < max; i++)                // **********
                {
                    ticket += " ";                           // Agrega espacios
                }                                            // **********
                                                             //ticket += total.ToString("c") + "\n"; // agrega precio
                ticket += total2.ToString().TrimEnd() + "\n";

                //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
            }
            else
            {
                
                //RawPrinterHelper.SendStringToPrinter(impresora, "Error, valor fuera de rango\n"); // imprime texto
            }
        }
        public void AgregaArticulo2(string par1, int cant, decimal precio, decimal total)
        {
            if (cant.ToString().Length <= 3 && precio.ToString().Length <= 10 && total.ToString().Length <= 11) // valida que cant precio y total esten dentro de rango
            {
                string cantidad;                   // agrega articulo
                cantidad = cant.ToString().Trim();
                max = 3 - cant.ToString().Trim().Length;//(3 - cant.ToString().Length) + (16 - parte1.Length);
                max += 1;
                for (int i = 0; i < max; i++)                // **********
                {
                    cantidad += " ";                           // Agrega espacios para poner el valor de cantidad
                }
                ticket += cantidad;                   // agrega cantidad
                max = par1.Length;
                if (max > 20)                                 // **********
                {
                    cort = max - 20;
                    parte1 = par1.Remove(20, cort);          // corta a 16 la descripcion del articulo
                }
                else { parte1 = par1; }                      // **********
                max = 20 - parte1.Length;
                for (int i = 0; i < max; i++)                // **********
                {
                    parte1 += " ";                           // Agrega espacios para poner el valor de cantidad
                }
                ticket = ticket + parte1;

                string precio2;
                precio2 = string.Format("{0:0.00}", decimal.Parse(precio.ToString(), NumberStyles.Currency));
                max = 7 - (precio2.ToString().Length);
                for (int i = 0; i < max; i++)                // **********
                {
                    ticket += " ";                           // Agrega espacios
                }                                            // **********
                                                             //ticket += precio.ToString("c"); // agrega precio
                ticket += precio2.ToString();
                string total2;
                total2 = string.Format("{0:0.00}", decimal.Parse(total.ToString(), NumberStyles.Currency));
                max = 9 - (total2.ToString().Length);
                for (int i = 0; i < max; i++)                // **********
                {
                    ticket += " ";                           // Agrega espacios
                }                                            // **********
                                                             //ticket += total.ToString("c") + "\n"; // agrega precio
                ticket += total2.ToString().TrimEnd();

                //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
            }
            else
            {
               
                //RawPrinterHelper.SendStringToPrinter(impresora, "Error, valor fuera de rango\n"); // imprime texto
            }
        }

        public void AgregaArticuloSfe(string pCantidad, string pCodigo, string pDetalle, string pPrecioUnitario, string pDescuento, string pIce, string pSubTotal)
        {
            var maxLenMonto = 10;

            string cantidad;                   // agrega articulo
            cantidad = pCantidad.ToString().Trim().PadRight(maxLenMonto).Substring(0, maxLenMonto);

            ticket += cantidad;                   // agrega cantidad

            ticket = ticket + pCodigo.Trim() + " " + pDetalle.Trim().PadRight(23).Substring(0, 23) + "\n";

            //ticket = ticket + "----------------------------------------\n";

            //ticket = ticket + "";

            string precioUnitario;

            precioUnitario = string.Format("{0:0.0000}", decimal.Parse(pPrecioUnitario, NumberStyles.Currency));

            ticket += precioUnitario.Trim().PadLeft(maxLenMonto).Substring(0, maxLenMonto);

            string descuento;

            descuento = string.Format("{0:0.0000}", decimal.Parse(pDescuento, NumberStyles.Currency));

            ticket += descuento.Trim().PadLeft(maxLenMonto).Substring(0, maxLenMonto);

            string ice;

            ice = string.Format("{0:0.0000}", decimal.Parse(pIce, NumberStyles.Currency));

            ticket += ice.Trim().PadLeft(maxLenMonto).Substring(0, maxLenMonto);

            string subTotal;

            subTotal = string.Format("{0:0.0000}", decimal.Parse(pSubTotal, NumberStyles.Currency));

            ticket += subTotal.Trim().PadLeft(maxLenMonto).Substring(0, maxLenMonto) + "\n";
        }

        public void AgregaArticuloSinIceSfe(string pCantidad, string pCodigo, string pDetalle, string pPrecioUnitario, string pDescuento, string pSubTotal, string pUnidad)
        {

            string cantidad;                   // agrega articulo
            cantidad = pCantidad.ToString().Trim().PadRight(8).Substring(0, 8);

            ticket += cantidad;                   // agrega cantidad

            ticket = ticket + pCodigo.Trim() + " " + pDetalle.Trim().PadRight(23).Substring(0, 23) + "\n";

            //ticket = ticket + "----------------------------------------\n";

            ticket = ticket + "        ";

            ticket += pUnidad.Trim().PadLeft(8).Substring(0, 8);

            string precioUnitario;

            precioUnitario = string.Format("{0:0.00}", decimal.Parse(pPrecioUnitario, NumberStyles.Currency));

            ticket += precioUnitario.Trim().PadLeft(8).Substring(0, 8);

            string descuento;

            descuento = string.Format("{0:0.00}", decimal.Parse(pDescuento, NumberStyles.Currency));

            ticket += descuento.Trim().PadLeft(8).Substring(0, 8);

            string subTotal;

            subTotal = string.Format("{0:0.00}", decimal.Parse(pSubTotal, NumberStyles.Currency));

            ticket += subTotal.Trim().PadLeft(8).Substring(0, 8) + "\n";
        }


        /// <summary>   Corta ticket. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>

        public void CortaTicket()
        {
            string corte = "\x1B" + "m";                  // caracteres de corte
            string avance = "\x1B" + "d" + "\x09";        // avanza 9 renglones
            RawPrinterHelper.SendStringToPrinter(impresora, avance); // avanza
            RawPrinterHelper.SendStringToPrinter(impresora, corte); // corta
        }

        /// <summary>   Abre cajon. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>

        public void AbreCajon()
        {
            //string cajon0 = "\x1B" + "p" + "\x00" + "\x0F" + "\x96";                  // caracteres de apertura cajon 0
            ////string cajon1 = "\x1B" + "p" + "\x01" + "\x0F" + "\x96";                 // caracteres de apertura cajon 1
            //RawPrinterHelper.SendStringToPrinter(impresora, cajon0); // abre cajon0
            ////RawPrinterHelper.SendStringToPrinter(impresora, cajon1); // abre cajon1
        }

        /// <summary>   Gets the nombre impresora. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <returns>   . </returns>

        public static string NombreImpresora()
        {
            PrintDocument pd = new PrintDocument();
            string name = pd.PrinterSettings.PrinterName;//RutaImpresora(pd.PrinterSettings.PrinterName);
            return name;
        }

        /// <summary>   Ruta impresora. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="Ruta"> The ruta. </param>
        ///
        /// <returns>   . </returns>

        public static string RutaImpresora(string Ruta)
        {
            string aPath = "";//System.IO.Path.GetDirectoryName(modules[0].FullyQualifiedName);
            for (int i = 0; i < Ruta.Trim().Length; i++)
            {
                if ((Ruta != "") && (Ruta[i] == '\\'))//if ((aPath != "") && (aPath[aPath.Length - 1] != '\\'))
                    aPath += Ruta.Substring(i, 1) + '\\';
                else
                    if ((Ruta != "") && (Char.IsLetterOrDigit(Ruta[i]) || Char.IsPunctuation(Ruta[i])))
                    aPath += Ruta.Substring(i, 1);
                else
                {
                    if (Ruta[i] == '\a')
                        aPath += "\\a";
                    if (Ruta[i] == '\b')
                        aPath += "\\b";
                    if (Ruta[i] == '\f')
                        aPath += "\\f";
                    if (Ruta[i] == '\n')
                        aPath += "\\n";
                    if (Ruta[i] == '\t')
                        aPath += "\\t";
                    if (Ruta[i] == '\v')
                        aPath += "\\v";
                    if (Ruta[i] == '\r')
                        aPath += "\\r";
                }
            }
            return aPath.ToLower();
        }

        /// <summary>   Agrega salto linea. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>

        public void AgregaSaltoLinea()
        {
            ticket += "\n";
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // avanza
        }

        /// <summary>   Lineas total general. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>

        public void LineasTotalGeneral()
        {
            ticket += "                             ===========\n";    // agrega lineas de total
                                                                       //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime linea
        }

        /// <summary>   Literal importe. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="Literal">  The literal. </param>

        public void LiteralImporte(string Literal)
        {
            string Lit = Literal;
            if (Lit.Length > maxChar)
            {
                ticket += Lit.Substring(0, maxChar) + "\n";
                Lit = Literal.Substring(maxChar, Literal.Length - maxChar).Trim();
                ticket += Lit + "\n";
                //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime linea
            }
            else
            {
                ticket += Lit + "\n";
                //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime linea
            }
        }

        /// <summary>   Encabezado veles. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="CabeceraMonto">    The cabecera monto. </param>

        public void EncabezadoVeles(string CabeceraMonto)
        {
            if (CabeceraMonto.Length > 5)
                CabeceraMonto = CabeceraMonto.Substring(0, 5);

            ticket += "Nro.    Descripcion              " + CabeceraMonto + "  \n";   // agrega lineas de  encabezados
                                                                                      //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Detalle vales. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="par1">     The first par. </param>
        /// <param name="Num">      Number of. </param>
        /// <param name="precio">   The precio. </param>

        public void DetalleVales(string par1, string Num, decimal precio)
        {
            string Numero;                   // agrega articulo
            Numero = Num.ToString().Trim();
            max = 9 - Num.ToString().Trim().Length;
            max += 1;
            for (int i = 0; i < max; i++)                // **********
            {
                Numero += " ";                           // Agrega espacios para poner el valor de cantidad
            }
            ticket += Numero;
            max = par1.Length;
            if (max > 21)                                 // **********
            {
                cort = max - 21;
                parte1 = par1.Remove(21);          // corta a 25 la descripcion del articulo
            }
            else { parte1 = par1; }                      // **********
            max = 21 - parte1.Length;
            for (int i = 0; i < max; i++)                // **********
            {
                parte1 += " ";                           // Agrega espacios para poner el valor de cantidad
            }
            ticket = ticket + parte1;
            string precio2;
            precio2 = string.Format("{0:0.00}", decimal.Parse(precio.ToString(), NumberStyles.Currency));
            max = 9 - (precio2.ToString().Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios
            }                                            // **********
            ticket += precio2.ToString().TrimEnd() + "\n";
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Detalle cuentas por cobrar. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="par1">     The first par. </param>
        /// <param name="cant">     The cant. </param>
        /// <param name="precio">   The precio. </param>
        /// <param name="total">    Number of. </param>

        public void DetalleCuentasPorCobrar(string par1, int cant, double precio, double total)
        {
            max = par1.Length;
            if (max > maxChar)                                 // **********
            {
                cort = max - maxChar;
                parte1 = par1.Remove(maxChar, cort);          // corta a 16 la descripcion del articulo
            }
            else { parte1 = par1; }                      // **********
            ticket += parte1 + "\n";                             // agrega articulo
            max = (3 - cant.ToString().Length);//(maxChar - parte1.Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios para poner el valor de cantidad
            }
            ticket += cant.ToString();                   // agrega cantidad
                                                         /////////////////////////////////////////////////////
                                                         //max = 10 - (precio.ToString("c").Length);
            max = 28 - string.Format("{0:0.00}", decimal.Parse(precio.ToString(), NumberStyles.Currency)).Length;// (precio.ToString().Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios
            }                                            // **********
                                                         //ticket += precio.ToString("c"); // agrega precio
            ticket += string.Format("{0:0.00}", decimal.Parse(precio.ToString(), NumberStyles.Currency));

            max = 9 - string.Format("{0:0.00}", decimal.Parse(total.ToString(), NumberStyles.Currency)).Length;// (total.ToString().Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios
            }                                            // **********
                                                         //ticket += total.ToString("c") + "\n"; // agrega precio
            ticket += string.Format("{0:0.00}", decimal.Parse(total.ToString(), NumberStyles.Currency)).TrimEnd() + "\n";
            ///////////////////////////////////////////////////////
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Texto copia. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>

        public void TextoCopia()
        {
            ticket += "********       C O P I A        ********";

            ticket += "\n";
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Imprimir promix detalle. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="par1">     The first par. </param>
        /// <param name="cant">     The cant. </param>
        /// <param name="total">    Number of. </param>

        public void ImprimirPromixDetalle(string par1, int cant, Decimal total)
        {
            max = par1.Length;
            if (max > 24)                                 // **********
            {
                cort = max - 24;
                parte1 = par1.Remove(24, cort);          // corta a 16 la descripcion del articulo
            }
            else
            {
                if (par1.Length < 24)
                {
                    for (int i = 0; i < 24 - max; i++)                // **********
                    {
                        par1 += " ";                           // Agrega espacios para poner el valor de cantidad
                    }
                }
                parte1 = par1;
            }                      // **********
            ticket += parte1;                             // agrega articulo
            max = (5 - cant.ToString().Length);//(maxChar - parte1.Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios para poner el valor de cantidad
            }
            ticket += cant.ToString();                   // agrega cantidad

            max = 11 - string.Format("{0:0.00}", decimal.Parse(total.ToString(), NumberStyles.Currency)).Length;// (total.ToString().Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios
            }                                            // **********
                                                         //ticket += total.ToString("c") + "\n"; // agrega precio
            ticket += string.Format("{0:0.00}", decimal.Parse(total.ToString(), NumberStyles.Currency)).TrimEnd() + "\n";
            ///////////////////////////////////////////////////////
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Imrpimir hourly detalle. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="par1">     The first par. </param>
        /// <param name="Cantidad"> The cantidad. </param>
        /// <param name="Ventas">   The ventas. </param>
        /// <param name="Promedio"> The promedio. </param>

        public void ImrpimirHourlyDetalle(string par1, int Cantidad, decimal Ventas, decimal Promedio)
        {
            max = 15 - par1.Length;
            ticket += par1;
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios para poner el valor de cantidad
            }

            max = (4 - Cantidad.ToString().Length);//(maxChar - parte1.Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios para poner el valor de cantidad
            }
            ticket += Cantidad.ToString();                   // agrega cantidad
                                                             /////////////////////////////////////////////////////
                                                             //max = 10 - (precio.ToString("c").Length);
            max = 12 - string.Format("{0:0.00}", decimal.Parse(Ventas.ToString(), NumberStyles.Currency)).Length;// (precio.ToString().Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios
            }                                            // **********
                                                         //ticket += precio.ToString("c"); // agrega precio
            ticket += string.Format("{0:0.00}", decimal.Parse(Ventas.ToString(), NumberStyles.Currency));

            max = 9 - string.Format("{0:0.00}", decimal.Parse(Promedio.ToString(), NumberStyles.Currency)).Length;// (total.ToString().Length);
            for (int i = 0; i < max; i++)                // **********
            {
                ticket += " ";                           // Agrega espacios
            }                                            // **********
                                                         //ticket += total.ToString("c") + "\n"; // agrega precio
            ticket += string.Format("{0:0.00}", decimal.Parse(Promedio.ToString(), NumberStyles.Currency)).TrimEnd() + "\n";
            ///////////////////////////////////////////////////////
            //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
        }

        /// <summary>   Impresion inicio. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="Detalle">  The detalle. </param>

        public void ImpresionInicio(string Detalle)
        {
            string Lit = "";
            if (Detalle.Length <= maxChar)
                ticket += Detalle + "\n";
            else
            {
                for (int i = 0; i < Detalle.Length; i++)
                {
                    Lit += Detalle.Substring(i, 1);
                    if ((i + 1) % maxChar == 0 && i != 0)
                    {
                        Lit += "\n";
                    }
                }
                if (ticket.Substring(ticket.Length - 2) == "\n")
                    ticket += Lit;
                else
                    ticket += Lit + "\n";
            }
        }

        #region Sfe
        public void AgregaArticulo_Sfe(string pCodigo, string pArticulo, double pCant, double pPrecio, double pDescuento)
        {
            if (pCant.ToString().Length <= 8 && pPrecio.ToString().Length <= 8 && pDescuento.ToString().Length <= 8) // valida que cant precio y total esten dentro de rango
            {
                max = pCodigo.Length; // agrega articulo
                if (max > 10)                                 // **********
                {
                    cort = max - 10;
                    parte1 = pCodigo.Remove(10, cort);          // corta a 16 la descripcion del articulo
                }
                else { parte1 = pCodigo; }                      // **********

                max = 10 - parte1.Length;
                for (int i = 0; i < max; i++)                // **********
                {
                    parte1 += " ";                           // Agrega espacios para poner el valor de cantidad
                }
                ticket = ticket + parte1;

                max = pArticulo.Length; // agrega articulo
                if (max > 28)                                 // **********
                {
                    cort = max - 28;
                    parte1 = pArticulo.Remove(28, cort);          // corta a 16 la descripcion del articulo
                }
                else { parte1 = pArticulo; }                      // **********
                max = 17 - parte1.Length;
                for (int i = 0; i < max; i++)                // **********
                {
                    parte1 += "\n";                            // Agrega espacios para poner el valor de cantidad
                }
                ticket = ticket + parte1;

                string cantidad;
                cantidad = "    " + pCant.ToString().Trim();
                max = 11 - pCant.ToString().Trim().Length;//(3 - cant.ToString().Length) + (16 - parte1.Length);
                max += 1;
                for (int i = 0; i < max; i++)                // **********
                {
                    cantidad += " ";                           // Agrega espacios para poner el valor de cantidad
                }
                ticket += cantidad;                   // agrega cantidad

                string precio2;
                precio2 = string.Format("{0:0.00}", decimal.Parse(pPrecio.ToString(), NumberStyles.Currency));

                max = 8 - (precio2.ToString().Length);
                for (int i = 0; i < max; i++)                // **********
                {
                    ticket += " ";                           // Agrega espacios
                }                                            // **********
                                                             //ticket += precio.ToString("c"); // agrega precio
                ticket += precio2.ToString();

                string descuento;
                descuento = string.Format("{0:0.00}", decimal.Parse(pDescuento.ToString(), NumberStyles.Currency));

                max = 8 - (descuento.ToString().Length);
                for (int i = 0; i < max; i++)                // **********
                {
                    ticket += " ";                           // Agrega espacios
                }                                            // **********
                                                             //ticket += precio.ToString("c"); // agrega precio
                ticket += precio2.ToString();

                string total2;
                total2 = string.Format("{0:0.00}", decimal.Parse(((pPrecio * pCant) - pDescuento).ToString(), NumberStyles.Currency));
                max = 10 - (total2.ToString().Length);
                for (int i = 0; i < max; i++)                // **********
                {
                    ticket += "";                           // Agrega espacios
                }                                            // **********
                                                             //ticket += total.ToString("c") + "\n"; // agrega precio
                ticket += total2.ToString().TrimEnd() + "\n";

                //RawPrinterHelper.SendStringToPrinter(impresora, ticket); // imprime texto
            }
            else
            {
                //RawPrinterHelper.SendStringToPrinter(impresora, "Error, valor fuera de rango\n"); // imprime texto
            }
        }
        #endregion Sfe

        /// <summary>   Imprimir todo. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>

        public void ImprimirTodo()
        {
            //string s_unicode = ticket;

            //byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(s_unicode);

            //string s_unicode2 = System.Text.Encoding.UTF8.GetString(utf8Bytes); //, 0, utf8Bytes.Length

            //ticket = s_unicode2;

            RawPrinterHelper.SendStringToPrinter(impresora, ticket);
            ticket = "";
        }
    }
    public class TicketImpresionFactura
    {
        ArrayList headerLines = new ArrayList();
        ArrayList subHeaderLines = new ArrayList();
        ArrayList _items = new ArrayList();
        ArrayList totales = new ArrayList();
        ArrayList footerLines = new ArrayList();
        ArrayList sumaryLines = new ArrayList();
        ArrayList footerLinesPedido = new ArrayList();
        private System.Drawing.Image? headerImage = null;

        int _count = 0;

        int maxChar = 40;
        int maxCharDescription = 19;

        int imageHeight = 10;

        float _leftMargin = 0;
        float leftMarginImage = 10;
        float topMargin = 1;

        string fontName = "Lucida Console";
        int fontSize = 8;

        int fontSizePedido = 12;

        System.Drawing.Font? _printFont = null;
        System.Drawing.Font? printFontPedido = null;

        SolidBrush _myBrush = new SolidBrush(System.Drawing.Color.Black);

        Graphics? _Gfx = null;

        //Bitmap newImage;

        string? _line = null;

        public TicketImpresionFactura()
        {

        }

        public System.Drawing.Image HeaderImage
        {
            get { return headerImage!; }
            set { if (headerImage != value) headerImage = value; }
        }

        public int MaxChar
        {
            get { return maxChar; }
            set { if (value != maxChar) maxChar = value; }
        }

        public int MaxCharDescription
        {
            get { return maxCharDescription; }
            set { if (value != maxCharDescription) maxCharDescription = value; }
        }

        public int FontSize
        {
            get { return fontSize; }
            set { if (value != fontSize) fontSize = value; }
        }

        public int FontSizePedido
        {
            get { return fontSizePedido; }
            set { if (value != fontSizePedido) fontSizePedido = value; }
        }

        public string FontName
        {
            get { return fontName; }
            set { if (value != fontName) fontName = value; }
        }

        public void AddHeaderLine(string _line)
        {
            headerLines.Add(this.centrarTexto(_line));
        }

        /*AGREGAR UNA LINEA QUE SEA EN NEGRITA 04092017 ANDRES ALBINO*/
        public void AddBoldHeaderLine(string _line)
        {
            headerLines.Add(this.centrarTextoNegrita(_line));
        }

        public void AddSubHeaderLine(string _line)
        {
            subHeaderLines.Add(_line);
        }

        public void AddItem(string cantidad, string item, string price, string unit)
        {
            OrderItem newItem = new OrderItem('?');
            _items.Add(newItem.GenerateItem(cantidad, item, price, unit));
        }

        public void AddItemSfe(string pCantidad, string pCodigo, string pDetalle, string pPrecioUnitario, string pDescuento,
        string pSubTotal, string pUnidad)
        {
            OrderItem newItem = new OrderItem('?');
            _items.Add(newItem.GenerateItemSfe(pCantidad, pCodigo, pDetalle, pPrecioUnitario, pDescuento, pSubTotal, pUnidad));
        }

        public void AddItemSfeIce(string pCantidad, string pCodigo, string pDetalle, string pPrecioUnitario, string pDescuento,
           string pIce, string pSubTotal, string pUnidad)
        {
            OrderItem newItem = new OrderItem('?');
            _items.Add(newItem.GenerateItemSfeIce(pCantidad, pCodigo, pDetalle, pPrecioUnitario, pDescuento, pIce, pSubTotal, pUnidad));
        }

        public void AddTotal(string name, string price)
        {
            OrderTotal newTotal = new OrderTotal('?');
            totales.Add(newTotal.GenerateTotal(name, price));
        }

        public void AddFooterLine(string _line)
        {
            footerLines.Add(_line);
        }

        public void AddFooterLinePedido(string _line)
        {
            footerLinesPedido.Add(_line);
        }

        public void AddSumaryLine(string _line)
        {
            sumaryLines.Add(_line);
        }

        private string AlignRightText(int lenght)
        {
            string espacios = "";
            int spaces = maxChar - lenght;
            for (int x = 0; x < spaces; x++)
                espacios += " ";
            return espacios;
        }

        private string DottedLine()
        {
            string dotted = "";
            for (int x = 0; x < maxChar; x++)
                dotted += "-";
            return dotted;
        }

        public bool PrinterExists(string impresora)
        {
            foreach (String strPrinter in PrinterSettings.InstalledPrinters)
            {
                if (impresora == strPrinter)
                    return true;
            }
            return false;
        }

        public void PrintTicket(string impresora, bool pActivaSfeIce = false)
        {
            PrintDocument pr = new PrintDocument();

            _printFont = new System.Drawing.Font(fontName!, fontSize, FontStyle.Regular);

            printFontPedido = new System.Drawing.Font(fontName!, fontSizePedido, FontStyle.Regular);

            pr.PrinterSettings.PrinterName = impresora;

            if (pActivaSfeIce)
                pr.PrintPage += new PrintPageEventHandler(pr_PrintPageSfeIce);
            else
                pr.PrintPage += new PrintPageEventHandler(pr_PrintPageSfe);

            pr.PrintController = new StandardPrintController();
            pr.Print();

        }
        public string NombreImpresora()
        {
            PrintDocument pd = new PrintDocument();
            string name = pd.PrinterSettings.PrinterName;//RutaImpresora(pd.PrinterSettings.PrinterName);
            pd.Dispose();
            return name;
        }

        private void pr_PrintPageSfe(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //_Gfx = Graphics.FromImage(bmp);

            e.Graphics!.PageUnit = GraphicsUnit.Millimeter;
            _Gfx = e.Graphics;
            DrawHeader();
            DrawSubHeader();
            if (_items.Count > 0)
                DrawItemsSfe();
            DrawTotales();
            DrawSumary();
            DrawImage();
            DrawFooter();
            DrawFooterPedido();
            //newImage = new Bitmap(e.PageSettings.PaperSize.Width, e.PageSettings.PaperSize.Height, _Gfx);
            if (headerImage != null)
            {
                HeaderImage.Dispose();
                headerImage.Dispose();
            }
            //IntPtr hdc = _Gfx!.GetHdc();
            //_Gfx!.ReleaseHdc(hdc);
        }

        private void pr_PrintPageSfeIce(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //_Gfx = Graphics.FromImage(bmp);

            e.Graphics!.PageUnit = GraphicsUnit.Millimeter;
            _Gfx = e.Graphics;
            DrawHeader();
            DrawSubHeader();
            if (_items.Count > 0)
                DrawItemsSfeIce();
            DrawTotales();
            DrawSumary();
            DrawImage();
            DrawFooter();
            DrawFooterPedido();
            //newImage = new Bitmap(e.PageSettings.PaperSize.Width, e.PageSettings.PaperSize.Height, _Gfx);
            if (headerImage != null)
            {
                HeaderImage.Dispose();
                headerImage.Dispose();
            }
            //IntPtr hdc = _Gfx!.GetHdc();
            //_Gfx!.ReleaseHdc(hdc);
        }

        private float YPosition()
        {
            return topMargin + (_count * _printFont!.GetHeight(_Gfx!) + imageHeight);
        }

        private void DrawImage()
        {
            if (headerImage != null)
            {
                try
                {
                    _Gfx!.DrawImage(headerImage, new System.Drawing.Point((int)leftMarginImage, (int)YPosition()));
                    double height = ((double)headerImage.Height / 58) * 15;
                    imageHeight = (int)Math.Round(height) + 3;
                }
                catch (Exception)
                {
                }
            }
        }

        private void DrawHeader()
        {
            foreach (string header in headerLines)
            {
                if (header.Length > maxChar)
                {
                    int currentChar = 0;
                    int headerLenght = header.Length;

                    while (headerLenght > maxChar)
                    {
                        _line = header.Substring(currentChar, maxChar);
                        _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxChar;
                        headerLenght -= maxChar;
                    }
                    _line = header;
                    _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    _count++;
                }
                else
                {
                    _line = header;
                    _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());


                    _count++;
                }
            }
            //DrawEspacio();
        }

        private void DrawSubHeader()
        {
            foreach (string subHeader in subHeaderLines)
            {
                if (subHeader.Length > maxChar)
                {
                    int currentChar = 0;
                    int subHeaderLenght = subHeader.Length;

                    while (subHeaderLenght > maxChar)
                    {
                        _line = subHeader;
                        _Gfx!.DrawString(_line.Substring(currentChar, maxChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxChar;
                        subHeaderLenght -= maxChar;
                    }
                    _line = subHeader;
                    _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    _count++;
                }
                else
                {
                    _line = subHeader;

                    _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;

                    //_line = DottedLine();

                    //_Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    //_count++;
                }
            }
            //DrawEspacio();
        }

        private void DrawItemsSfe()
        {
            OrderItem ordIt = new OrderItem('?');

            if (_items.Count > 0)
            {
                _Gfx!.DrawString("Cant Detalle Unid. P.Unit Desc. SubTotal", _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
            }

            _count++;

            _leftMargin = 0;

            _line = DottedLine();

            _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

            _count++;

            foreach (string item in _items)
            {
                var maxLenMonto = 10;

                _line = ordIt.GetItemCantidad(item);

                _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                var detalle = ordIt.GetItemCodigo(item) + " " + ordIt.GetItemName(item);

                _Gfx!.DrawString("      " + detalle, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                _count++;

                var unidad = ordIt.GetItemUnidad(item);
                if (unidad.Length < maxLenMonto)
                    unidad = unidad.PadLeft(maxLenMonto);

                var unitario = ordIt.GetItemPriceUnit(item);
                if (unitario.Length < maxLenMonto)
                    unitario = unitario.PadLeft(maxLenMonto);

                var descuento = ordIt.GetItemDescuento(item);
                if (descuento.Length < maxLenMonto)
                    descuento = descuento.PadLeft(maxLenMonto);

                var subTotal = ordIt.GetItemPrice(item);
                if (subTotal.Length < maxLenMonto)
                    subTotal = subTotal.PadLeft(maxLenMonto);

                _leftMargin = 0;

                _line = unidad + unitario + descuento + subTotal;

                _Gfx!.DrawString("" + _line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                _count++;
            }

            _leftMargin = 0;
            //DrawEspacio();
            _line = DottedLine();

            if (_items.Count > 0)
                _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

            _count++;
            //DrawEspacio();
        }

        private void DrawItemsSfeIce()
        {
            OrderItem ordIt = new OrderItem('?');

            _Gfx!.DrawString("Cant Detalle  P.Unit Desc. Ice  SubTotal", _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

            _count++;

            _leftMargin = 0;

            _line = DottedLine();

            _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

            _count++;

            foreach (string item in _items)
            {
                var maxLenMonto = 10;

                _line = ordIt.GetItemCantidad(item);

                _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                var detalle = ordIt.GetItemCodigo(item) + " " + ordIt.GetItemName(item);

                _Gfx!.DrawString("      " + detalle, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                _count++;

                var unitario = ordIt.GetItemPriceUnit(item);
                if (unitario.Length < maxLenMonto)
                    unitario = unitario.PadLeft(maxLenMonto);

                var descuento = ordIt.GetItemDescuento(item);
                if (descuento.Length < maxLenMonto)
                    descuento = descuento.PadLeft(maxLenMonto);

                var ice = ordIt.GetItemIce(item);
                if (ice.Length < maxLenMonto)
                    ice = ice.PadLeft(maxLenMonto);

                var subTotal = ordIt.GetItemPrice(item);
                if (subTotal.Length < maxLenMonto)
                    subTotal = subTotal.PadLeft(maxLenMonto);

                _leftMargin = 0;

                _line = unitario + descuento + ice + subTotal;

                _Gfx!.DrawString("" + _line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                _count++;

            }

            _leftMargin = 0;

            _line = DottedLine();

            _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

            _count++;
        }

        private void DrawTotales()
        {
            OrderTotal ordTot = new OrderTotal('?');

            foreach (string total in totales)
            {
                _line = ordTot.GetTotalCantidad(total);
                _line = AlignRightText(_line.Length) + _line;

                _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                _leftMargin = 0;

                _line = "     " + ordTot.GetTotalName(total);
                _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                _count++;
            }
            _leftMargin = 0;
            //DrawEspacio();
            //DrawEspacio();
        }

        private void DrawFooter()
        {
            foreach (string footer in footerLines)
            {
                if (footer.Length > maxChar)
                {
                    int currentChar = 0;
                    int footerLenght = footer.Length;

                    while (footerLenght > maxChar)
                    {
                        _line = footer;
                        _Gfx!.DrawString(_line.Substring(currentChar, maxChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxChar;
                        footerLenght -= maxChar;
                    }
                    _line = footer;
                    _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    _count++;
                }
                else
                {
                    _line = footer;
                    _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
            }
            _leftMargin = 0;
            DrawEspacio();
        }

        private void DrawFooterPedido()
        {
            foreach (string footer in footerLinesPedido)
            {
                if (footer.Length > maxChar)
                {
                    int currentChar = 0;
                    int footerLenght = footer.Length;

                    while (footerLenght > maxChar)
                    {
                        _line = footer;
                        _Gfx!.DrawString(_line.Substring(currentChar, maxChar), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxChar;
                        footerLenght -= maxChar;
                    }
                    _line = footer;
                    _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    _count++;
                }
                else
                {
                    _line = footer;
                    _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
            }
            _leftMargin = 0;
            DrawEspacio();
        }

        private void DrawSumary()
        {
            foreach (string sumary in sumaryLines)
            {
                if (sumary.Length > maxChar)
                {
                    int currentChar = 0;
                    int footerLenght = sumary.Length;

                    while (footerLenght > maxChar)
                    {
                        _line = sumary;
                        _Gfx!.DrawString(_line.Substring(currentChar, maxChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxChar;
                        footerLenght -= maxChar;
                    }
                    _line = sumary;
                    _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    _count++;
                }
                else
                {
                    _line = sumary;
                    _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
            }
            _leftMargin = 0;
            //DrawEspacio();
        }
        private void DrawEspacio()
        {
            _line = "";

            _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

            _count++;
        }
        public string RutaImpresora(string Ruta)
        {
            string aPath = "";//System.IO.Path.GetDirectoryName(modules[0].FullyQualifiedName);
            for (int i = 0; i < Ruta.Trim().Length; i++)
            {
                if ((Ruta != "") && (Ruta[i] == '\\'))//if ((aPath != "") && (aPath[aPath.Length - 1] != '\\'))
                    aPath += Ruta.Substring(i, 1) + '\\';
                else
                    if ((Ruta != "") && (Char.IsLetterOrDigit(Ruta[i]) || Char.IsPunctuation(Ruta[i])))
                    aPath += Ruta.Substring(i, 1);
                else
                {
                    if (Ruta[i] == '\a')
                        aPath += "\\a";
                    if (Ruta[i] == '\b')
                        aPath += "\\b";
                    if (Ruta[i] == '\f')
                        aPath += "\\f";
                    if (Ruta[i] == '\n')
                        aPath += "\\n";
                    if (Ruta[i] == '\t')
                        aPath += "\\t";
                    if (Ruta[i] == '\v')
                        aPath += "\\v";
                    if (Ruta[i] == '\r')
                        aPath += "\\r";
                }
            }
            return aPath.ToLower();
        }

        public string textoDecimal(decimal? valor)
        {
            string num = string.Format("{0:0.00}", decimal.Parse(valor.ToString()!, NumberStyles.Currency)).ToString();
            return num;
        }

        public string textoDecimalIce(decimal? valor)
        {
            string num = string.Format("{0:0.00000}", decimal.Parse(valor.ToString()!, NumberStyles.Currency)).ToString();
            return num;
        }

        public string centrarTexto(string par1)
        {
            string parte1;
            parte1 = par1;
            int max = par1.Length;
            if (max > maxChar)                                 // **********
            {
                int cort = max - maxChar;
                //parte1 = par1.Substring(1, maxChar) + "\n";
                par1.Remove(maxChar, cort);          // si es mayor que maxChar caracteres, lo corta
            }
            else { parte1 = par1; }                      // **********
            max = (int)(maxChar - parte1.Length) / 2;         // saca la cantidad de espacios libres y divide entre dos
            for (int i = 0; i < max; i++)                // **********
            {
                parte1 = " " + parte1;                           // Agrega espacios antes del texto a centrar
            }                                            // **********
                                                         //ticket += parte1 ;
            return parte1;
        }

        /*PARA CONVERTIR A NEGRITA Y CENTRAR EL TEXTO*/
        public string centrarTextoNegrita(string texto)
        {
            string parte1;
            StringBuilder stb = new StringBuilder();
            parte1 = texto;
            int max = texto.Length;
            if (max > maxChar)                                 // **********
            {
                int cort = max - maxChar;
                //parte1 = par1.Substring(1, maxChar) + "\n";
                texto.Remove(maxChar, cort);          // si es mayor que maxChar caracteres, lo corta
            }
            else { parte1 = texto; }                      // **********
            max = (int)(maxChar - parte1.Length) / 2;         // saca la cantidad de espacios libres y divide entre dos
            for (int i = 0; i < max; i++)                // **********
            {
                parte1 = " " + parte1 + " ";                           // Agrega espacios antes del texto a centrar
            }                                            // **********
                                                         //ticket += parte1 ;
            stb.Append("{\rtf1\ansi");
            stb.Append("\b" + parte1 + "\b0}");
            //stb.Append("}");
            return parte1;
        }
        /*
        public void exportarPdf(string cfecha, string autoriz, string fact)
        {
            //bmp.Save(@"c:\xmlpos\imagen.jpg", ImageFormat.Jpeg);
            Paragraph paragraph = new Paragraph();

            Document document = new Document();
            PdfWriter.GetInstance(document, new FileStream(@"c:\xmlpos" + @"\\" + cfecha + @"\\" + autoriz.Trim() + "_" + fact.Trim() + ".PDF", FileMode.OpenOrCreate));
            Chunk productos = new Chunk();

            document.Open();
            paragraph.Clear();
            iTextSharp.text.Image jpg = iTextSharp.text.Image.GetInstance(@"C:\xmlpos\imagen.jpg");
            document.Add(jpg);
            document.Close();
            //document.Dispose();
            paragraph.Clear();
        }
        */
    }

    class Lines
    {
        public string? Linea { get; set; }
        public bool Negrita { get; set; }
    }
    public class TicketImpresionComanda
    {
        List<Lines> Cabecera = new List<Lines>();
        List<Lines> subHeaderLines = new List<Lines>();
        List<Lines> _items = new List<Lines>();
        List<Lines> totales = new List<Lines>();
        List<Lines> footerLines = new List<Lines>();
        List<Lines> sumaryLines = new List<Lines>();
        List<Lines> comentariosLines = new List<Lines>();

        ArrayList headerLines = new ArrayList();
        //ArrayList subHeaderLines = new ArrayList();
        //ArrayList _items = new ArrayList();
        //ArrayList totales = new ArrayList();
        //ArrayList footerLines = new ArrayList();
        //ArrayList sumaryLines = new ArrayList();

        //ArrayList comentariosLines = new ArrayList();

        private System.Drawing.Image? headerImage = null;

        int _count = 0;

        int maxChar = 40;
        int maxCharDescription = 19;

        int imageHeight = 10;

        float _leftMargin = 0;
        float leftMarginImage = 10;
        float topMargin = 1;

        string? fontName = "Lucida Console";
        int fontSize = 8;

        int fontSizePedido = 8;

        System.Drawing.Font? _printFont = null;
        System.Drawing.Font? printFontPedido = null;

        SolidBrush _myBrush = new SolidBrush(System.Drawing.Color.Black);

        Graphics? _Gfx;

        //Bitmap newImage;

        string? _line = null;

        public TicketImpresionComanda()
        {

        }

        public System.Drawing.Image HeaderImage
        {
            get { return headerImage!; }
            set { if (headerImage != value) headerImage = value; }
        }

        public int MaxChar
        {
            get { return maxChar; }
            set { if (value != maxChar) maxChar = value; }
        }

        public int MaxCharDescription
        {
            get { return maxCharDescription; }
            set { if (value != maxCharDescription) maxCharDescription = value; }
        }

        public int FontSize
        {
            get { return fontSize; }
            set { if (value != fontSize) fontSize = value; }
        }

        public int FontSizePedido
        {
            get { return fontSizePedido; }
            set { if (value != fontSizePedido) fontSizePedido = value; }
        }

        public string FontName
        {
            get { return fontName!; }
            set { if (value != fontName) fontName = value; }
        }

        public void AddHeaderLine(string _line, bool pNegrita = false)
        {
            headerLines.Add(this.centrarTexto(_line));
            var dato = new Lines();
            dato.Linea = _line;
            dato.Negrita = pNegrita;
            Cabecera.Add(dato);
        }

        public void AddSubHeaderLine(string _line, bool pNegrita = false)
        {
            headerLines.Add(this.centrarTexto(_line));
            var dato = new Lines();
            dato.Linea = _line;
            dato.Negrita = pNegrita;
            subHeaderLines.Add(dato);
        }

        public void AddItem(string cantidad, string item, string price, string unit, bool pNegrita = false)
        {
            OrderItem newItem = new OrderItem('?');

            headerLines.Add(this.centrarTexto(_line!));
            var dato = new Lines();
            dato.Linea = newItem.GenerateItem(cantidad, item, price, unit);
            dato.Negrita = pNegrita;

            _items.Add(dato);
        }

        public void AddTotal(string name, string price, bool pNegrita = false)
        {
            OrderTotal newTotal = new OrderTotal('?');
            headerLines.Add(this.centrarTexto(_line!));
            var dato = new Lines();
            dato.Linea = newTotal.GenerateTotal(name, price);
            dato.Negrita = pNegrita;

            totales.Add(dato);
        }

        public void AddFooterLine(string _line, bool pNegrita = false)
        {
            headerLines.Add(this.centrarTexto(_line));
            var dato = new Lines();
            dato.Linea = _line;
            dato.Negrita = pNegrita;
            footerLines.Add(dato);
        }

        public void AddSumaryLine(string _line, bool pNegrita = false)
        {
            headerLines.Add(this.centrarTexto(_line));
            var dato = new Lines();
            dato.Linea = _line;
            dato.Negrita = pNegrita;
            sumaryLines.Add(dato);
        }

        private string AlignRightText(int lenght)
        {
            string espacios = "";
            int spaces = maxChar - lenght;
            for (int x = 0; x < spaces; x++)
                espacios += " ";
            return espacios;
        }

        private string DottedLine()
        {
            string dotted = "";
            for (int x = 0; x < maxChar; x++)
                dotted += "-";
            return dotted;
        }

        public bool PrinterExists(string impresora)
        {
            foreach (String strPrinter in PrinterSettings.InstalledPrinters)
            {
                if (impresora == strPrinter)
                    return true;
            }
            return false;
        }

        public void PrintTicket(string impresora, bool pImpresoraPredeterminada = false)
        {
            if (impresora != string.Empty || pImpresoraPredeterminada)
            {
                try
                {
                    PrintDocument pr = new PrintDocument();

                    _printFont = new System.Drawing.Font(fontName!, fontSize, FontStyle.Regular);

                    printFontPedido = new System.Drawing.Font(fontName!, fontSizePedido, FontStyle.Bold);

                    if (impresora != string.Empty)
                        pr.PrinterSettings.PrinterName = impresora;

                    pr.PrintPage += new PrintPageEventHandler(pr_PrintPage);
                    pr.PrintController = new StandardPrintController();
                    pr.Print();
                }
                catch (Exception ex)
                {
                    var mensaje = ex.Message;
                }

            }

        }
        public string NombreImpresora()
        {
            PrintDocument pd = new PrintDocument();
            string name = pd.PrinterSettings.PrinterName;//RutaImpresora(pd.PrinterSettings.PrinterName);
            pd.Dispose();
            return name;
        }

        private void pr_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //_Gfx = Graphics.FromImage(bmp);

            e.Graphics!.PageUnit = GraphicsUnit.Millimeter;
            _Gfx = e.Graphics;
            DrawHeader();
            DrawSubHeader();
            if (_items.Count > 0)
                DrawItems();

            DrawTotales();
            DrawSumary();
            DrawImage();
            DrawFooter();
            //newImage = new Bitmap(e.PageSettings.PaperSize.Width, e.PageSettings.PaperSize.Height, _Gfx);
            if (headerImage != null)
            {
                HeaderImage.Dispose();
                headerImage.Dispose();
            }
            //IntPtr hdc = _Gfx!.GetHdc();
            //_Gfx!.ReleaseHdc(hdc);
        }

        private float YPosition()
        {
            return topMargin + (_count * _printFont!.GetHeight(_Gfx!) + imageHeight);
        }

        private void DrawImage()
        {
            if (headerImage != null)
            {
                try
                {
                    _Gfx!.DrawImage(headerImage, new System.Drawing.Point((int)leftMarginImage, (int)YPosition()));
                    double height = ((double)headerImage.Height / 58) * 15;
                    imageHeight = (int)Math.Round(height) + 3;
                }
                catch (Exception)
                {
                }
            }
        }

        private void DrawHeader()
        {
            #region Antes
            //foreach (string header in headerLines)
            //{
            //    if (header.Length > maxChar)
            //    {
            //        int currentChar = 0;
            //        int headerLenght = header.Length;

            //        while (headerLenght > maxChar)
            //        {
            //            _line = header.Substring(currentChar, maxChar);
            //            _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

            //            _count++;
            //            currentChar += maxChar;
            //            headerLenght -= maxChar;
            //        }
            //        _line = header;
            //        _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
            //        _count++;
            //    }
            //    else
            //    {
            //        _line = header;
            //        _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());


            //        _count++;
            //    }
            //}
            #endregion
            foreach (var header in Cabecera)
            {
                if (header.Linea!.Length > maxChar)
                {
                    int currentChar = 0;
                    int headerLenght = header.Linea.Length;

                    while (headerLenght > maxChar)
                    {
                        _line = header.Linea.Substring(currentChar, maxChar);
                        if (!header.Negrita)
                            _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                        else
                            _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxChar;
                        headerLenght -= maxChar;
                    }

                    _line = header.Linea;

                    if (!header.Negrita)
                        _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    else
                        _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
                else
                {
                    _line = header.Linea;

                    if (!header.Negrita)
                        _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    else
                        _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
            }
        }

        private void DrawHeaderPedido()
        {
            foreach (string header in headerLines)
            {
                if (header.Length > maxChar)
                {
                    int currentChar = 0;
                    int headerLenght = header.Length;

                    while (headerLenght > maxChar)
                    {
                        _line = header.Substring(currentChar, maxChar);
                        _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxChar;
                        headerLenght -= maxChar;
                    }
                    _line = header;
                    _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    _count++;
                }
                else
                {
                    _line = header;
                    _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());


                    _count++;
                }
            }
            //DrawEspacio();
        }

        private void DrawSubHeader()
        {
            foreach (var subHeader in subHeaderLines)
            {
                if (subHeader.Linea!.Length > maxChar)
                {
                    int currentChar = 0;
                    int subHeaderLenght = subHeader.Linea.Length;

                    while (subHeaderLenght > maxChar)
                    {
                        _line = subHeader.Linea;
                        if (!subHeader.Negrita)
                            _Gfx!.DrawString(_line.Substring(currentChar, maxChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                        else
                            _Gfx!.DrawString(_line.Substring(currentChar, maxChar), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxChar;
                        subHeaderLenght -= maxChar;
                    }
                    _line = subHeader.Linea;
                    if (!subHeader.Negrita)
                        _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    else
                        _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
                else
                {
                    _line = subHeader.Linea;

                    if (!subHeader.Negrita)
                        _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    else
                        _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
            }
        }

        private void DrawItems(bool pBold = false)
        {
            OrderItem ordIt = new OrderItem('?');

            if (_items.Count > 0)
                if (!pBold)
                    _Gfx!.DrawString("Cant Detalle             P.Unit SubTotal", _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                else
                    _Gfx!.DrawString("Cant Detalle             P.Unit SubTotal", printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

            _count++;
            //DrawEspacio();

            foreach (var item in _items)
            {
                _line = ordIt.GetItemCantidad(item.Linea!);

                if (!item.Negrita)
                    _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                else
                    _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                _line = ordIt.GetItemPriceUnit(item.Linea!);
                if (_line.Length < 6)
                    _line = _line.PadLeft(6);

                if (!item.Negrita)
                    _Gfx!.DrawString("                         " + _line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                else
                    _Gfx!.DrawString("                         " + _line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                _line = ordIt.GetItemPrice(item.Linea!);
                _line = AlignRightText(_line.Length) + _line;

                if (!item.Negrita)
                    _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                else
                    _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                string name = ordIt.GetItemName(item.Linea!);

                _leftMargin = 0;
                if (name.Length > maxCharDescription)
                {
                    int currentChar = 0;
                    int itemLenght = name.Length;

                    while (itemLenght > maxCharDescription)
                    {
                        _line = ordIt.GetItemName(item.Linea!);

                        if (!item.Negrita)
                            _Gfx!.DrawString("    " + _line.Substring(currentChar, maxCharDescription), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                        else
                            _Gfx!.DrawString("    " + _line.Substring(currentChar, maxCharDescription), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxCharDescription;
                        itemLenght -= maxCharDescription;
                    }
                }
                else
                {
                    if (!item.Negrita)
                        _Gfx!.DrawString("    " + ordIt.GetItemName(item.Linea!), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    else
                        _Gfx!.DrawString("    " + ordIt.GetItemName(item.Linea!), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
            }

            _leftMargin = 0;
            //DrawEspacio();
            _line = DottedLine();

            if (_items.Count > 0)
                if (!pBold)
                    _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                else
                    _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

            _count++;
            //DrawEspacio();
        }

        private void DrawTotales()
        {
            OrderTotal ordTot = new OrderTotal('?');

            foreach (var total in totales)
            {
                _line = ordTot.GetTotalCantidad(total.Linea!);
                _line = AlignRightText(_line.Length) + _line;

                if (!total.Negrita)
                    _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                else
                    _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                _leftMargin = 0;

                _line = "     " + ordTot.GetTotalName(total.Linea!);

                if (!total.Negrita)
                    _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                else
                    _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                _count++;
            }

            _leftMargin = 0;
        }

        private void DrawFooter()
        {
            foreach (var footer in footerLines)
            {
                if (footer.Linea!.Length > maxChar)
                {
                    int currentChar = 0;
                    int footerLenght = footer.Linea.Length;

                    while (footerLenght > maxChar)
                    {
                        _line = footer.Linea;

                        if (!footer.Negrita)
                            _Gfx!.DrawString(_line.Substring(currentChar, maxChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                        else
                            _Gfx!.DrawString(_line.Substring(currentChar, maxChar), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxChar;
                        footerLenght -= maxChar;
                    }
                    _line = footer.Linea;

                    if (!footer.Negrita)
                        _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    else
                        _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
                else
                {
                    _line = footer.Linea;

                    if (!footer.Negrita)
                        _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    else
                        _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
            }
            _leftMargin = 0;
            DrawEspacio();
        }

        private void DrawSumary()
        {
            foreach (var sumary in sumaryLines)
            {
                if (sumary.Linea!.Length > maxChar)
                {
                    int currentChar = 0;
                    int footerLenght = sumary.Linea.Length;

                    while (footerLenght > maxChar)
                    {
                        _line = sumary.Linea;

                        if (!sumary.Negrita)
                            _Gfx!.DrawString(_line.Substring(currentChar, maxChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                        else
                            _Gfx!.DrawString(_line.Substring(currentChar, maxChar), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                        _count++;
                        currentChar += maxChar;
                        footerLenght -= maxChar;
                    }
                    _line = sumary.Linea;

                    if (!sumary.Negrita)
                        _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    else
                        _Gfx!.DrawString(_line.Substring(currentChar, _line.Length - currentChar), printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    _count++;
                }
                else
                {
                    _line = sumary.Linea;

                    if (!sumary.Negrita)
                        _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());
                    else
                        _Gfx!.DrawString(_line, printFontPedido!, _myBrush, _leftMargin, YPosition(), new StringFormat());

                    _count++;
                }
            }
            _leftMargin = 0;
            //DrawEspacio();
        }
        private void DrawEspacio()
        {
            _line = "";

            _Gfx!.DrawString(_line, _printFont!, _myBrush, _leftMargin, YPosition(), new StringFormat());

            _count++;
        }
        public string RutaImpresora(string Ruta)
        {
            string aPath = "";//System.IO.Path.GetDirectoryName(modules[0].FullyQualifiedName);
            for (int i = 0; i < Ruta.Trim().Length; i++)
            {
                if ((Ruta != "") && (Ruta[i] == '\\'))//if ((aPath != "") && (aPath[aPath.Length - 1] != '\\'))
                    aPath += Ruta.Substring(i, 1) + '\\';
                else
                    if ((Ruta != "") && (Char.IsLetterOrDigit(Ruta[i]) || Char.IsPunctuation(Ruta[i])))
                    aPath += Ruta.Substring(i, 1);
                else
                {
                    if (Ruta[i] == '\a')
                        aPath += "\\a";
                    if (Ruta[i] == '\b')
                        aPath += "\\b";
                    if (Ruta[i] == '\f')
                        aPath += "\\f";
                    if (Ruta[i] == '\n')
                        aPath += "\\n";
                    if (Ruta[i] == '\t')
                        aPath += "\\t";
                    if (Ruta[i] == '\v')
                        aPath += "\\v";
                    if (Ruta[i] == '\r')
                        aPath += "\\r";
                }
            }
            return aPath.ToLower();
        }

        #region Formatear Texto
        public string textoDecimal(decimal valor)
        {
            string num = string.Format("{0:0.00}", decimal.Parse(valor.ToString()!, NumberStyles.Currency)).ToString();
            return num;
        }

        public string centrarTexto(string par1)
        {
            string parte1;
            parte1 = par1;
            int max = par1.Length;
            if (max > maxChar)                                 // **********
            {
                int cort = max - maxChar;
                //parte1 = par1.Substring(1, maxChar) + "\n";
                par1.Remove(maxChar, cort);          // si es mayor que maxChar caracteres, lo corta
            }
            else { parte1 = par1; }                      // **********
            max = (int)(maxChar - parte1.Length) / 2;         // saca la cantidad de espacios libres y divide entre dos
            for (int i = 0; i < max; i++)                // **********
            {
                parte1 = " " + parte1;                           // Agrega espacios antes del texto a centrar
            }                                            // **********
                                                         //ticket += parte1 ;
            return parte1;
        }

        public string LineasGuion()
        {
            string texto = "";

            texto = "----------------------------------------".Substring(0, maxChar);

            return texto;

        }

        public string ImpresionInicio(string Detalle)
        {
            string ticket = "";

            string Lit = "";

            if (Detalle.Length <= maxChar)
                ticket += Detalle + "\n";
            else
            {
                for (int i = 0; i < Detalle.Length; i++)
                {
                    Lit += Detalle.Substring(i, 1);
                    if ((i + 1) % maxChar == 0 && i != 0)
                    {
                        Lit += "\n";
                    }
                }
                if (Lit.Substring(Lit.Length - 2) == "\n")
                    ticket += Lit;
                else
                    ticket += Lit + "\n";
            }

            return ticket;
        }

        public string ImpresionInicioBold(string Detalle)
        {

            StringBuilder stb = new StringBuilder();

            string ticket = "";

            string Lit = "";

            if (Detalle.Length <= maxChar)
                ticket += Detalle + "\n";
            else
            {
                for (int i = 0; i < Detalle.Length; i++)
                {
                    Lit += Detalle.Substring(i, 1);
                    if ((i + 1) % maxChar == 0 && i != 0)
                    {
                        Lit += "\n";
                    }
                }
                if (Lit.Substring(Lit.Length - 2) == "\n")
                    ticket += Lit;
                else
                    ticket += Lit + "\n";
            }

            stb.Append("{\rtf1\ansi");
            stb.Append("\b" + ticket + "\b0}");

            return ticket;
        }

        #endregion

        /*PARA CONVERTIR A NEGRITA Y CENTRAR EL TEXTO*/
        public string centrarTextoNegrita(string texto)
        {
            string parte1;
            StringBuilder stb = new StringBuilder();
            parte1 = texto;
            int max = texto.Length;
            if (max > maxChar)                                 // **********
            {
                int cort = max - maxChar;
                //parte1 = par1.Substring(1, maxChar) + "\n";
                texto.Remove(maxChar, cort);          // si es mayor que maxChar caracteres, lo corta
            }
            else { parte1 = texto; }                      // **********
            max = (int)(maxChar - parte1.Length) / 2;         // saca la cantidad de espacios libres y divide entre dos
            for (int i = 0; i < max; i++)                // **********
            {
                parte1 = " " + parte1 + " ";                           // Agrega espacios antes del texto a centrar
            }                                            // **********
                                                         //ticket += parte1 ;
            stb.Append("{\rtf1\ansi");
            stb.Append("\b" + parte1 + "\b0}");
            //stb.Append("}");
            return parte1;
        }
        /*
        public void exportarPdf(string cfecha, string autoriz, string fact)
        {
            //bmp.Save(@"c:\xmlpos\imagen.jpg", ImageFormat.Jpeg);
            Paragraph paragraph = new Paragraph();

            Document document = new Document();
            PdfWriter.GetInstance(document, new FileStream(@"c:\xmlpos" + @"\\" + cfecha + @"\\" + autoriz.Trim() + "_" + fact.Trim() + ".PDF", FileMode.OpenOrCreate));
            Chunk productos = new Chunk();

            document.Open();
            paragraph.Clear();
            iTextSharp.text.Image jpg = iTextSharp.text.Image.GetInstance(@"C:\xmlpos\imagen.jpg");
            document.Add(jpg);
            document.Close();
            //document.Dispose();
            paragraph.Clear();
        }
        */
    }

    public class OrderItem
    {
        char[] delimitador = new char[] { '?' };

        public OrderItem(char delimit)
        {
            delimitador = new char[] { delimit };
        }

        public string GetItemCantidad(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[0];
        }

        public string GetItemName(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[1];
        }

        public string GetItemPriceUnit(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[2];
        }

        public string GetItemPrice(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[3];
        }

        public string GetItemDescuento(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[4];
        }

        public string GetItemCodigo(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[5];
        }

        public string GetItemIce(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[6];
        }

        public string GetItemUnidad(string orderItem)
        {
            string[] delimitado = orderItem.Split(delimitador);
            return delimitado[7];
        }

        public string GenerateItem(string cantidad, string itemName, string price, string unit)
        {
            return cantidad + delimitador[0] + itemName + delimitador[0] + unit + delimitador[0] + price;
        }

        public string GenerateItemSfe(string pCantidad, string pCodigo, string pDetalle, string pPrecioUnitario, string pDescuento,
        string pSubTotal, string pUnidad)
        {
            var cadena = pCantidad + delimitador[0] + pDetalle + delimitador[0] + pPrecioUnitario + delimitador[0] + pSubTotal
                + delimitador[0] + pDescuento + delimitador[0] + pCodigo + delimitador[0] + " " + delimitador[0] + pUnidad;

            return cadena;
        }

        public string GenerateItemSfeIce(string pCantidad, string pCodigo, string pDetalle, string pPrecioUnitario, string pDescuento,
       string pIce, string pSubTotal, string pUnidad)
        {
            var cadena = pCantidad + delimitador[0] + pDetalle + delimitador[0] + pPrecioUnitario + delimitador[0] + pSubTotal
                + delimitador[0] + pDescuento + delimitador[0] + pCodigo + delimitador[0] + pIce + delimitador[0] + pUnidad;

            return cadena;
        }
    }

    public class OrderTotal
    {
        char[] delimitador = new char[] { '?' };

        public OrderTotal(char delimit)
        {
            delimitador = new char[] { delimit };
        }

        public string GetTotalName(string totalItem)
        {
            string[] delimitado = totalItem.Split(delimitador);
            return delimitado[0];
        }

        public string GetTotalCantidad(string totalItem)
        {
            string[] delimitado = totalItem.Split(delimitador);
            return delimitado[1];
        }

        public string GenerateTotal(string totalName, string price)
        {
            return totalName + delimitador[0] + price;
        }
    }

    /// <summary>   Raw printer helper. </summary>
    ///
    /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
    public class RawPrinterHelper
    {
        // Structure and API declarions:

        /// <summary>   Docinfoa. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)] // 
        public class DOCINFOA
        {
            /// <summary>   Name of the document. </summary>
            [MarshalAs(UnmanagedType.LPStr)]
            public string? pDocName;
            /// <summary>   The output file. </summary>
            [MarshalAs(UnmanagedType.LPStr)]
            public string? pOutputFile;
            /// <summary>   Type of the data. </summary>
            [MarshalAs(UnmanagedType.LPStr)]
            public string? pDataType;
        }

        /// <summary>   Opens a printer. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="szPrinter">    The printer. </param>
        /// <param name="hPrinter">     [out] The printer. </param>
        /// <param name="pd">           The pd. </param>
        ///
        /// <returns>   true if it succeeds, false if it fails. </returns>

        [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool OpenPrinter([MarshalAs(UnmanagedType.LPStr)] string szPrinter, out IntPtr hPrinter, IntPtr pd);

        /// <summary>   Closes a printer. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="hPrinter"> [out] The printer. </param>
        ///
        /// <returns>   true if it succeeds, false if it fails. </returns>

        [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        /// <summary>   Starts a document printer. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="hPrinter"> [out] The printer. </param>
        /// <param name="level">    The level. </param>
        /// <param name="di">       The di. </param>
        ///
        /// <returns>   true if it succeeds, false if it fails. </returns>

        [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, Int32 level, [In, MarshalAs(UnmanagedType.LPStruct)] DOCINFOA di);

        /// <summary>   Ends a document printer. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="hPrinter"> [out] The printer. </param>
        ///
        /// <returns>   true if it succeeds, false if it fails. </returns>

        [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);

        /// <summary>   Starts a page printer. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="hPrinter"> [out] The printer. </param>
        ///
        /// <returns>   true if it succeeds, false if it fails. </returns>

        [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartPagePrinter(IntPtr hPrinter);

        /// <summary>   Ends a page printer. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="hPrinter"> [out] The printer. </param>
        ///
        /// <returns>   true if it succeeds, false if it fails. </returns>

        [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndPagePrinter(IntPtr hPrinter);

        /// <summary>   Writes a printer. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="hPrinter">     [out] The printer. </param>
        /// <param name="pBytes">       The bytes. </param>
        /// <param name="dwCount">      Number of. </param>
        /// <param name="dwWritten">    [out] The written. </param>
        ///
        /// <returns>   true if it succeeds, false if it fails. </returns>

        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, out Int32 dwWritten);

        // SendBytesToPrinter()
        // When the function is given a printer name and an unmanaged array
        // of bytes, the function sends those bytes to the print queue.
        // Returns true on success, false on failure.

        /// <summary>   Sends the bytes to printer. </summary>
        ///
        /// <remarks>   Virginia Andrade, 17/08/2012. </remarks>
        ///
        /// <param name="szPrinterName">    Name of the printer. </param>
        /// <param name="pBytes">           The bytes. </param>
        /// <param name="dwCount">          Number of. </param>
        ///
        /// <returns>   true if it succeeds, false if it fails. </returns>

        public static bool SendBytesToPrinter(string szPrinterName, IntPtr pBytes, Int32 dwCount)
        {
            Int32 dwError = 0, dwWritten = 0;
            IntPtr hPrinter = new IntPtr(0);
            DOCINFOA di = new DOCINFOA();
            bool bSuccess = false; // Assume failure unless you specifically succeed.

            di.pDocName = "My C#.NET RAW Document";
            di.pDataType = "RAW";

            // Open the printer.
            if (OpenPrinter(szPrinterName.Normalize(), out hPrinter, IntPtr.Zero))
            {
                // Start a document.
                if (StartDocPrinter(hPrinter, 1, di))
                {
                    // Start a page.
                    if (StartPagePrinter(hPrinter))
                    {
                        // Write your bytes.
                        bSuccess = WritePrinter(hPrinter, pBytes, dwCount, out dwWritten);
                        EndPagePrinter(hPrinter);
                    }
                    EndDocPrinter(hPrinter);
                }
                ClosePrinter(hPrinter);
            }
            // If you did not succeed, GetLastError may give more information
            // about why not.
            if (bSuccess == false)
            {
                dwError = Marshal.GetLastWin32Error();
            }
            return bSuccess;
        }

        public static bool SendStringToPrinter(string szPrinterName, string szString)
        {
            IntPtr pBytes;
            Int32 dwCount;
            // How many characters are in the string?
            dwCount = szString.Length;
            // Assume that the printer is expecting ANSI text, and then convert
            // the string to ANSI text.
            pBytes = Marshal.StringToCoTaskMemAnsi(szString);
            // Send the converted ANSI string to the printer.
            SendBytesToPrinter(szPrinterName, pBytes, dwCount);
            Marshal.FreeCoTaskMem(pBytes);
            return true;
        }
    }

    #endregion

}
