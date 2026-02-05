using ControlActivosFijosCec.Formularios;
using iText.IO.Image;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using Models;
using Models.Themes;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Net.Mail;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ThoughtWorks.QRCode.Codec;
using Tools;

namespace ControlActivosFijosCec.Utils
{
    internal class UtilFunciones
    {
        #region Mensajes

        /// <summary>
        /// Muestra un cuadro de mensaje
        /// </summary>
        /// <param name="pMensaje">VentanaMessageBox que mostrara</param>
        /// <param name="pOpciones">
        /// 1 = VentanaMessageBox de Error
        /// 2 = VentanaMessageBox de proceso satisfactorio
        /// 3 = VentanaMessageBox de Warning</param>
        public static void VentanaMessageBox(string pMensaje, byte pOpciones, string pTitulo = "")
        {
            var form = new FormMessageBox
            {
                MensajeTexto = pMensaje,
                Colores = pOpciones,
                Titulo = pTitulo
            };

            form.ShowDialog();

        }
        #endregion Mensajes

        #region Colores
        public static void FondoSolido(PaintEventArgs e, Form Form, string tipoEmpresa = "1")
        {
            GraphicsPath path = new GraphicsPath();
            System.Drawing.Rectangle gr = new System.Drawing.Rectangle(0, 0, Form.Width, Form.Height);
            path.AddRectangle(gr);
            PathGradientBrush pthGrBrush = new PathGradientBrush(path);

            // Set the color along the entire boundary to blue.
            if (tipoEmpresa == "2")// Principal.EmpComercial
            {
                System.Drawing.Color[] color = { System.Drawing.Color.FromArgb(57, 117, 153) };
                pthGrBrush.SurroundColors = color;
            }

            else
            {
                System.Drawing.Color[] color = { System.Drawing.Color.DarkBlue };
                pthGrBrush.SurroundColors = color;
            }
            pthGrBrush.CenterColor = System.Drawing.Color.Red;//System.Drawing.Color.FromArgb(198, 191, 164);//Color.Yellow;
            e.Graphics.FillPath(pthGrBrush, path);
            // Set the focus scales for the path gradient brush.
            pthGrBrush.FocusScales = new PointF(0.3f, 0.8f);
        }

        public static void GuardarColorThedme(string backColor, string foreColor)
        {
            // 1. Ruta del archivo JSON
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ThemeActual.json");

            // 2. Deserializar el JSON a un objeto
            ThemeActual data = ConvertirJson_a_ThemeActual()!;

            // 3. Modificar el objeto
            data.BackColor = backColor;
            data.ForeColor = foreColor;

            // 4. Serializar el objeto de vuelta a JSON
            string updatedJsonString = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

            // 5. Sobrescribir el archivo con el JSON modificado
            File.WriteAllText(filePath, updatedJsonString);
        }

        public static ThemeActual ConvertirJson_a_ThemeActual()
        {
            // 1. Ruta del archivo JSON
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ThemeActual.json");

            // 2. Leer el contenido del archivo
            string jsonString = File.ReadAllText(filePath);

            // 3. Deserializar el JSON a un objeto
            ThemeActual data = JsonSerializer.Deserialize<ThemeActual>(jsonString)!;

            return data;
        }

        public static ThemesDto ConvertirJson_a_ThemesDto()
        {
            // 1. Ruta del archivo JSON
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Themes.json");
            // 2. Leer el contenido del archivo
            string jsonString = File.ReadAllText(filePath);
            // 3. Deserializar el JSON a un objeto
            ThemesDto data = JsonSerializer.Deserialize<ThemesDto>(jsonString)!;
            return data;
        }

        public static void AsignarTheme()
        {
            var themes = ConvertirJson_a_ThemesDto();

            var theme = ConvertirJson_a_ThemeActual();

            var colorTheme = theme!.BackColor!;

            if (themes != null)
            {
                switch (colorTheme)
                {
                    case "Azul":
                        Program.BackColorDto = themes.Azul.BackColor;
                        Program.ForeColorDto = themes.Azul.ForeColor;
                        break;
                    case "Rojo":
                        Program.BackColorDto = themes.Rojo.BackColor;
                        Program.ForeColorDto = themes.Rojo.ForeColor;
                        break;
                    case "Verde":
                        Program.BackColorDto = themes.Verde.BackColor;
                        Program.ForeColorDto = themes.Verde.ForeColor;
                        break;
                    case "Naranja":
                        Program.BackColorDto = themes.Naranja.BackColor;
                        Program.ForeColorDto = themes.Naranja.ForeColor;
                        break;
                    case "Violeta":
                        Program.BackColorDto = themes.Violeta.BackColor;
                        Program.ForeColorDto = themes.Violeta.ForeColor;
                        break;
                    default:
                        Program.BackColorDto = new BackColor { colorR = 0, colorG = 55, colorB = 82 };
                        Program.ForeColorDto = new ForeColor { colorR = 255, colorG = 255, colorB = 255 };
                        break;
                }
            }
        }
        #endregion Colores

        #region Menus
        public static void CrearNodosMenuArbol(string indicePadre, TreeNode nodePadre, TreeView TreeView2, List<MenuOpcionesDto> pMenuOpcionesDtos)
        {

            var filtro = pMenuOpcionesDtos.Where(x => x.CodigoPadre == indicePadre).ToList();

            foreach (var fila in filtro)
            {
                TreeNode nuevoNodo = new TreeNode
                {
                    Text = fila.Nombre, // TEXTO A MOSTRAR EN ELNODO
                    Name = fila.CodigoHijo, // VALOR DEL NODO
                    Tag = fila.Evento
                };
                // si el parámetro nodoPadre es nulo es porque es la primera llamada, son los Nodos
                // del primer nivel que no dependen de otro nodo.
                if (nodePadre == null)
                {
                    TreeView2.Nodes.Add(nuevoNodo);
                    TreeView2.ExpandAll();
                }
                // se añade el nuevo nodo al nodo padre.
                else
                {
                    nodePadre.Nodes.Add(nuevoNodo);
                    //TreeView2.ExpandAll();
                }

                // Llamada recurrente al mismo método para agregar los Hijos del Nodo recién agregado.
                CrearNodosMenuArbol(fila.CodigoHijo!.ToString(), nuevoNodo, TreeView2, pMenuOpcionesDtos);
            }
        }
        public static void CrearNodosMenuArbolAll(string indicePadre, TreeNode nodePadre, TreeView TreeView2, List<MenuOpcionesDto> pMenuOpcionesDtos)
        {
            var filtro = pMenuOpcionesDtos.Where(x => x.CodigoPadre == indicePadre).ToList();

            foreach (var fila in filtro)
            {
                // Modifica el texto del nodo si Evento no es null
                string textoNodo = fila.Nombre!;
                if (!string.IsNullOrEmpty(fila.Evento))
                {
                    textoNodo += " *";
                }

                TreeNode nuevoNodo = new TreeNode
                {
                    Text = textoNodo, // TEXTO A MOSTRAR EN EL NODO
                    Name = fila.CodigoHijo, // VALOR DEL NODO
                    Tag = fila.Evento
                };

                // Si el nodo padre es nulo, es la primera llamada, los nodos del primer nivel
                if (nodePadre == null)
                {
                    TreeView2.Nodes.Add(nuevoNodo);
                    TreeView2.ExpandAll();
                }
                else
                {
                    // Se añade el nuevo nodo al nodo padre
                    nodePadre.Nodes.Add(nuevoNodo);
                }

                // Llamada recursiva para agregar los hijos del nodo recién agregado
                CrearNodosMenuArbolAll(fila.CodigoHijo!.ToString(), nuevoNodo, TreeView2, pMenuOpcionesDtos);
            }
        }

        public static void CrearNodosStockProductoFamilias(string indicePadre, TreeNode nodePadre, TreeView TreeView2, List<StockProductoFamiliasDto> pMenuOpcionesDtos)
        {

            var filtro = pMenuOpcionesDtos.Where(x => x.FamPadreId == indicePadre).ToList();

            foreach (var fila in filtro)
            {
                TreeNode nuevoNodo = new TreeNode
                {
                    Text = fila.Nombre, // TEXTO A MOSTRAR EN ELNODO
                    Name = fila.FamHijoId, // VALOR DEL NODO
                    Tag = fila.FamPadreId
                };
                // si el parámetro nodoPadre es nulo es porque es la primera llamada, son los Nodos
                // del primer nivel que no dependen de otro nodo.
                if (nodePadre == null)
                {
                    TreeView2.Nodes.Add(nuevoNodo);
                    TreeView2.ExpandAll();
                }
                // se añade el nuevo nodo al nodo padre.
                else
                {
                    nodePadre.Nodes.Add(nuevoNodo);
                    //TreeView2.ExpandAll();
                }

                // Llamada recurrente al mismo método para agregar los Hijos del Nodo recién agregado.
                CrearNodosStockProductoFamilias(fila.FamHijoId!.ToString(), nuevoNodo, TreeView2, pMenuOpcionesDtos);
            }
        }

        public static void CrearNodosMenuVentas(string indicePadre, TreeNode nodePadre, TreeView TreeView2, List<MenuVentasDto> pMenuOpcionesDtos)
        {
            var filtro = pMenuOpcionesDtos.Where(x => x.CodigoPadre == indicePadre).ToList();

            foreach (var fila in filtro)
            {
                // Modifica el texto del nodo si Evento no es null
                string textoNodo = fila.Nombre!;
                if (!string.IsNullOrEmpty(fila.ProductoId))
                {
                    textoNodo += " *";
                }

                TreeNode nuevoNodo = new TreeNode
                {
                    Text = textoNodo, // TEXTO A MOSTRAR EN EL NODO
                    Name = fila.CodigoHijo, // VALOR DEL NODO
                    Tag = fila.ProductoId
                };

                // Si el nodo padre es nulo, es la primera llamada, los nodos del primer nivel
                if (nodePadre == null)
                {
                    TreeView2.Nodes.Add(nuevoNodo);
                    TreeView2.ExpandAll();
                }
                else
                {
                    // Se añade el nuevo nodo al nodo padre
                    nodePadre.Nodes.Add(nuevoNodo);
                }

                // Llamada recursiva para agregar los hijos del nodo recién agregado
                CrearNodosMenuVentas(fila.CodigoHijo!.ToString(), nuevoNodo, TreeView2, pMenuOpcionesDtos);
            }
        }
        #endregion Menus

        #region AbrirFormularios
        public static void OpenForm(Type formType, string pTitulo = "")
        {
            //Si el formualrio existe loActiva
            foreach (Form form in Principal.FMain.MdiChildren)
            {
                if (form.GetType() == formType)
                {
                    form.Visible = true;
                    form.BringToFront();
                    form.Activate();
                    return;
                }
            }

            //open new form, it's not already opened
            Form? newForm = Activator.CreateInstance(formType) as Form;

            newForm!.MdiParent = Principal.FMain;

            if (newForm.Name == "Login")
            {
                newForm.Dock = DockStyle.Fill;
            }

            newForm.Tag = pTitulo;

            newForm.Show();
            newForm.Activate();
        }

        public static void AbrirFormulario<T>(Form pMdiParent) where T : Form, new()
        {
            object sender = new object();

            //Principal.FMain.OcultarMostrarMenuLateral();

            Form formulario = Principal.FMain.MdiChildren.Where(c => c.GetType() == typeof(T)).FirstOrDefault()!;

            if (formulario != null)
            {
                //Si la instancia esta minimizada la dejamos en su estado normal
                if (formulario.WindowState == FormWindowState.Minimized)
                {
                    formulario.WindowState = FormWindowState.Normal;
                }

                //Si la instancia existe la pongo en primer plano
                formulario.BringToFront();
                return;
            }
            //Se abre el form
            formulario = new T
            {
                MdiParent = pMdiParent
            };
            formulario.Show();

        }

        public static void AbrirformularioReflexion(string cadena, Form MdiParent, System.Reflection.Assembly ass)
        {
            try
            {
                // el nombre de la clase que queremos instanciar
                string nombreFormulario = cadena;//System.String.Empty;

                foreach (Type u in ass.GetTypes())
                {
                    if (u.Name == cadena)
                    {
                        nombreFormulario = u.FullName!;
                        break;
                    }
                }

                // creamos un tipo a partir del nombre
                Type t = ass.GetType(nombreFormulario)!;
                // instanciamos un nuevo objeto en la memoria
                object o;
                // por si hemos seleccionado algo que no es una clase
                try
                {
                    o = Activator.CreateInstance(t)!;

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message, ex);
                }
                // si no es un formulario, mostramos un aviso y salimos
                if (o is not Form form)
                {
                    //aqui colocamos el codigo para ejecutar el objeto si no es formulario
                    throw new Exception("no es un formulario, por favor revise.");
                }
                else
                {
                    // convertimos el objeto en un formulario
                    // como sabemos que si llega aquí es un formulario,
                    // usamos DirectCast que hace menos trabajo que CType.
                    Form f = form;
                    Form tempChild = MdiParent.ActiveMdiChild!;

                    if (tempChild == null || tempChild.Name != f.Name)
                    {
                        f.MdiParent = MdiParent;
                        // si el nombre es el de este formulario,
                        // lo cerramos y salimos.
                        if (f.Name == MdiParent.Name)
                        {
                            // no volver a crear este formulario
                            f.Close();
                            MdiParent.BringToFront();
                            return;
                        }
                        // mostramos el formulario.

                        f.Show();
                    }
                    else
                    {
                        f.Activate();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

        }

        public static void AbrirformularioReflexionParameters(string cadena, Form MdiParent, System.Reflection.Assembly ass, params object[] parametros)
        {
            try
            {
                // el nombre de la clase que queremos instanciar
                string nombreFormulario = cadena;//System.String.Empty;

                foreach (Type u in ass.GetTypes())
                {
                    if (u.Name == cadena)
                    {
                        nombreFormulario = u.FullName!;
                        break;
                    }
                }

                // creamos un tipo a partir del nombre
                Type t = ass.GetType(nombreFormulario)!;
                // instanciamos un nuevo objeto en la memoria
                object o;
                // por si hemos seleccionado algo que no es una clase
                try
                {
                    o = parametros != null && parametros.Length > 0 ? Activator.CreateInstance(t, parametros)! : Activator.CreateInstance(t)!;

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message, ex);
                }
                // si no es un formulario, mostramos un aviso y salimos
                if (o is not Form form)
                {
                    //aqui colocamos el codigo para ejecutar el objeto si no es formulario
                    throw new Exception("no es un formulario, por favor revise.");
                }
                else
                {
                    // convertimos el objeto en un formulario
                    // como sabemos que si llega aquí es un formulario,
                    // usamos DirectCast que hace menos trabajo que CType.
                    Form f = form;
                    Form tempChild = MdiParent.ActiveMdiChild!;

                    if (tempChild == null || tempChild.Name != f.Name)
                    {
                        f.MdiParent = MdiParent;
                        // si el nombre es el de este formulario,
                        // lo cerramos y salimos.
                        if (f.Name == MdiParent.Name)
                        {
                            // no volver a crear este formulario
                            f.Close();
                            MdiParent.BringToFront();
                            return;
                        }
                        // mostramos el formulario.

                        f.Show();
                    }
                    else
                    {
                        f.Activate();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

        }


        public static void AbrirFormularioReflexionGlobal(string nombreFormulario, Form MdiParent, System.Reflection.Assembly ass, params object[] parametros)
        {
            try
            {
                // Buscar el tipo completo en el ensamblado
                Type tipoFormulario = ass.GetTypes().FirstOrDefault(t => t.Name == nombreFormulario)!;
                if (tipoFormulario == null)
                    throw new Exception($"No se encontró el formulario {nombreFormulario} en el ensamblado.");

                object instancia;

                // Obtener todos los constructores del formulario
                var constructores = tipoFormulario.GetConstructors();

                ConstructorInfo? ctorElegido = null;
                object[] parametrosFinales = Array.Empty<object>();

                if (parametros != null && parametros.Length > 0)
                {
                    // Buscar constructor que pueda aceptar la cantidad de parámetros enviados
                    ctorElegido = constructores.FirstOrDefault(c =>
                    {
                        var ps = c.GetParameters();
                        // Comprobar si el número de parámetros enviados coincide o es menor que la cantidad de parámetros opcionales
                        int opcionales = ps.Count(p => p.IsOptional);
                        return parametros.Length <= ps.Length && parametros.Length >= ps.Length - opcionales;
                    });

                    if (ctorElegido != null)
                    {
                        var ps = ctorElegido.GetParameters();
                        parametrosFinales = new object[ps.Length];
                        for (int i = 0; i < ps.Length; i++)
                        {
                            if (i < parametros.Length)
                                parametrosFinales[i] = parametros[i]!;
                            else
                                parametrosFinales[i] = Type.Missing; // valor por defecto
                        }
                    }
                }

                // Si no se encontró ningún constructor adecuado, usar el de menor cantidad de parámetros (con valores por defecto)
                if (ctorElegido == null)
                {
                    ctorElegido = constructores.OrderBy(c => c.GetParameters().Length).First();
                    parametrosFinales = ctorElegido.GetParameters().Select(p => Type.Missing).ToArray();
                }

                // Instanciar el formulario
                instancia = ctorElegido.Invoke(parametrosFinales);

                if (instancia is not Form formulario)
                    throw new Exception("El objeto instanciado no es un formulario.");

                // Manejo MDI: evitar duplicados
                Form tempChild = MdiParent.ActiveMdiChild!;
                if (tempChild == null || tempChild.Name != formulario.Name)
                {
                    formulario.MdiParent = MdiParent;

                    if (formulario.Name == MdiParent.Name)
                    {
                        formulario.Close();
                        MdiParent.BringToFront();
                        return;
                    }

                    formulario.Show();
                }
                else
                {
                    formulario.Activate();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }



        public static void EjecutarFormHijo(Form MdiParent, Form formhijo, bool formdialogo = false)
        {
            Form tempChild = MdiParent.ActiveMdiChild!;

            if (tempChild == null || tempChild.Name != formhijo.Name)
            {
                formhijo.MdiParent = MdiParent;
                // si el nombre es el de este formulario,
                // lo cerramos y salimos.
                if (formhijo.Name == MdiParent.Name)
                {
                    // no volver a crear este formulario
                    formhijo.Close();
                    MdiParent.BringToFront();
                    return;
                }
                // mostramos el formulario.
                if (!formdialogo)
                    formhijo.Show();
                else
                    formhijo.ShowDialog();
            }
            else
            {
                formhijo.Activate();
            }
        }

        #endregion AbrirFormularios

        #region LlenarDtos
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pActivo">true solo activos caso conrario todos</param>
        /// <param name="pId">cualquier valor que identifique el id de entidad</param>
        /// <param name="pBusqueda">cualquier valor para filtro</param>
        /// <returns></returns>
        public static EntidadParamRequestDto LlenarEntidadParamRequestDto(bool pActivo, string pId, string pBusqueda)
        {
            var param = new EntidadParamRequestDto()
            {
                Activo = pActivo,
                Id = pId,
                Busqueda = pBusqueda
            };

            return param;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pSucursalId">Codigo de sucursal</param>
        /// <param name="pFechaDesde">Fecha formato yyyy-MM-dd ó yyyy-MM-ddTHH:mm:ss.fff ó yyyyMMdd ó yyyyMMddHHmmss</param>
        /// <param name="pFechaHasta">Fecha formato yyyy-MM-dd ó yyyy-MM-ddTHH:mm:ss.fff ó yyyyMMdd ó yyyyMMddHHmmss</param>
        /// <param name="pFiltro1">parametros adicionales para filtro</param>
        /// <param name="pFiltro2">parametros adicionales para filtro</param>
        /// <param name="pFiltro3">parametros adicionales para filtro</param>
        /// <returns></returns>
        public static ParametrosReportesDto LlenarParametrosReportesDto(int pSucursalId, string pFechaDesde, string pFechaHasta, string pFiltro1, string pFiltro2, string pFiltro3)
        {
            var param = new ParametrosReportesDto()
            {
                SucursalId = pSucursalId,
                FechaDesde = pFechaDesde,
                FechaHasta = pFechaHasta,
                Filtro1 = pFiltro1,
                Filtro2 = pFiltro2,
                Filtro3 = pFiltro3
            };

            return param;
        }
        #endregion LlenarDtos

        #region Imagenes


        public static string LogoEmpresa(int pWcoi, bool pFactura = true)
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Resources\");

            string? logo = path + "logo_" + pWcoi.ToString().Trim() + ".png";

            if (!File.Exists(logo))
            {
                if (pFactura)
                    logo = path + "logo_0.png";
                else
                    logo = path + "logo_Coi.png";
            }


            return logo;

            #region Antes
            //var switch_on = pWcoi;
            //switch (switch_on)
            //{
            //    case 136: // Cobotur
            //        logo = path + "cobotur.png";
            //        if (File.Exists(logo))
            //            return logo;
            //        else
            //            return null!;   //@"Logotipos\cobotur.png";

            //    case 112:
            //        logo = path + "Casadelcamba.png";
            //        if (File.Exists(logo))
            //            return logo;
            //        else
            //            return null!;   

            //    case 134:
            //        logo = path + "logo_faba.png";
            //        if (File.Exists(logo))
            //            return logo;
            //        else
            //            return null!;

            //    case 107:
            //        logo = path + "logo_toby.png";
            //        if (File.Exists(logo))
            //            return logo;
            //        else
            //            return null!;

            //    case 143:
            //        logo = path + "logo_Pamodis.png";
            //        if (File.Exists(logo))
            //            return logo;
            //        else
            //            return null!;

            //    case 155:
            //        logo = path + "logo_VidRojas.png";
            //        if (File.Exists(logo))
            //            return logo;
            //        else
            //            return null!;

            //    default:

            //    return null!;
            //}

            #endregion Antes
        }
        public static string LogoAnulado()
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Resources\");
            string? logo = path + "Anulado.png";
            return logo;
        }
        #endregion Imagenes

        #region CopiDigtal

        /// <summary>
        /// Genera la copia digital de factuar emitida hoja tamaño carta
        /// </summary>
        /// <param name="pFacturaDto">datos de factura Cabecera y Detalle</param>
        /// <param name="pDatosCopiaDigitalDto">datos complementarios para generar la copia digital</param>
        /// <param name="pLogo">logo de la empresa en el resource debe estar como formato png</param>
        /// <returns></returns>


        #region App

        /// <summary>
        /// Verificar si está en ejecucíón la aplicación
        /// </summary>
        /// <returns>Verdadero si está en ejecución y Falso si no está en ejecución</returns>
        public static bool AppEjecucion()
        {
            try
            {
                // verificar si está en ejecución la aplicación
                if (Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).GetUpperBound(0) > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception Ex)
            {
                // heredar
                throw new Exception(Ex.Message, Ex);
            }
        }

        /// <summary>
        /// Obtener la ruta desde donde se está ejecutando la aplicación
        /// </summary>
        /// <returns>Ruta desde donde se está ejecutando la aplicación</returns>
        public static string AppRuta()
        {
            // obtener la ruta donde se esta ejecutando la aplicación
            string sRuta = Application.StartupPath;
            try
            {
                // verificar
                if (sRuta.LastIndexOf("bin") > 0)
                {
                    // recortar ruta
                    sRuta = sRuta[..sRuta.LastIndexOf("bin")];// Reemplaza a sRuta.Substring(0, sRuta.LastIndexOf("bin"));
                }
                else
                {
                    // adicionar diagonal final
                    sRuta += @"\";
                }
                // final
                return sRuta;
            }
            catch (Exception Ex)
            {
                // heredar
                throw new Exception(Ex.Message, Ex);
            }
        }

        public static string GenerarQR(string pTextoQR, int pEscala, int pNivelCorreccion, string pRutaXmlPos = "c:\\xmlpos")
        {
            try
            {
                if (!Directory.Exists(pRutaXmlPos))
                {
                    Directory.CreateDirectory(pRutaXmlPos);
                }

                int colorFondoQR = System.Drawing.Color.FromArgb(255, 255, 255, 255).ToArgb();
                int colorQR = System.Drawing.Color.FromArgb(255, 0, 0, 0).ToArgb();

                if (pEscala == 0)
                {
                    pEscala = 3;
                }

                QRCodeEncoder generarCodigoQR = new()
                {
                    QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE,
                    QRCodeScale = pEscala
                };

                switch (pNivelCorreccion)
                {
                    case 7://"Bajo (7%)":
                        generarCodigoQR.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.L;
                        break;
                    case 15://"Medio (15%)":
                        generarCodigoQR.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M;
                        break;
                    case 25://"Alto (25%)":
                        generarCodigoQR.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.Q;
                        break;
                    case 30://"Muy alto (30%)":
                        generarCodigoQR.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.H;
                        break;
                }

                //' --------- Forzar una determinada version -----------
                //'En caso de querer forzar una determinada version 
                //(tamaño) el siguiente código devuelve la
                //'versión mínima para el texto que se quiere códificar:
                //int iVersion = AdjustQRVersion(TextoQR, generarCodigoQR.QRCodeErrorCorrect);
                //if (iVersion == -1)
                //{
                //    generarCodigoQR.QRCodeVersion = 0;
                //    //MessageBox.Show("El texto es demasiado grande o el " + "Correction Level (ERROR_CORRECTION) no es el apropiado");
                //    //return;
                //}
                //else
                //{
                //    generarCodigoQR.QRCodeVersion = iVersion;
                //}
                // -----------------------------------------------------

                //La versión "0" calcula automáticamente el tamaño
                generarCodigoQR.QRCodeVersion = 0;

                generarCodigoQR.QRCodeBackgroundColor = System.Drawing.Color.FromArgb(colorFondoQR);
                generarCodigoQR.QRCodeForegroundColor = System.Drawing.Color.FromArgb(colorQR);

                using (System.Drawing.Image imgQR2 = generarCodigoQR.Encode(pTextoQR, System.Text.Encoding.UTF8))
                {
                    imgQR2.Save(pRutaXmlPos + "\\codigoqr.jpg", System.Drawing.Imaging.ImageFormat.Jpeg);

                    return pRutaXmlPos + "\\codigoqr.jpg";
                }
                ;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            //return imgQR;
        }

        public static string GenerarQRAnulado(string pTextoQR, int pEscala, int pNivelCorreccion, string pRutaXmlPos = "c:\\xmlpos")
        {
            try
            {
                if (!Directory.Exists(pRutaXmlPos))
                {
                    Directory.CreateDirectory(pRutaXmlPos);
                }

                int colorFondoQR = System.Drawing.Color.FromArgb(255, 255, 255, 255).ToArgb();
                int colorQR = System.Drawing.Color.FromArgb(255, 0, 0, 0).ToArgb();

                if (pEscala == 0)
                {
                    pEscala = 3;
                }

                QRCodeEncoder generarCodigoQR = new()
                {
                    QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE,
                    QRCodeScale = pEscala
                };

                switch (pNivelCorreccion)
                {
                    case 7://"Bajo (7%)":
                        generarCodigoQR.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.L;
                        break;
                    case 15://"Medio (15%)":
                        generarCodigoQR.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M;
                        break;
                    case 25://"Alto (25%)":
                        generarCodigoQR.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.Q;
                        break;
                    case 30://"Muy alto (30%)":
                        generarCodigoQR.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.H;
                        break;
                }

                //' --------- Forzar una determinada version -----------
                //'En caso de querer forzar una determinada version 
                //(tamaño) el siguiente código devuelve la
                //'versión mínima para el texto que se quiere códificar:
                //int iVersion = AdjustQRVersion(TextoQR, generarCodigoQR.QRCodeErrorCorrect);
                //if (iVersion == -1)
                //{
                //    generarCodigoQR.QRCodeVersion = 0;
                //    //MessageBox.Show("El texto es demasiado grande o el " + "Correction Level (ERROR_CORRECTION) no es el apropiado");
                //    //return;
                //}
                //else
                //{
                //    generarCodigoQR.QRCodeVersion = iVersion;
                //}
                // -----------------------------------------------------

                //La versión "0" calcula automáticamente el tamaño
                generarCodigoQR.QRCodeVersion = 0;

                generarCodigoQR.QRCodeBackgroundColor = System.Drawing.Color.FromArgb(colorFondoQR);
                generarCodigoQR.QRCodeForegroundColor = System.Drawing.Color.FromArgb(colorQR);

                using (System.Drawing.Image imgQR2 = generarCodigoQR.Encode(pTextoQR, System.Text.Encoding.UTF8))
                {
                    imgQR2.Save(pRutaXmlPos + "\\codigoqrAnulado.jpg", System.Drawing.Imaging.ImageFormat.Jpeg);

                    return pRutaXmlPos + "\\codigoqrAnulado.jpg";
                }
                ;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            //return imgQR;
        }

        public static string CrearArchivoxmlParaEmailFactura(string pFullPathFileXml, string pXml)
        {
            StreamWriter fichero; //Clase que representa un fichero

            fichero = File.CreateText(pFullPathFileXml); //Creamos un fichero fichero.WriteLine("esto es una línea"); Lo mismo que cuando escribimos por consola

            fichero.Write(pXml);

            fichero.Close(); // Al cerrar el fichero nos aseguramos que no queda ningún dato por

            return pXml;
        }

        public static string EnviaMailSfe(DatosEnvioEmailDto pDatosEnvioEmailDto, Sfe_FacturaCabeceraDto pSfe_FacturaCabeceraDto)
        {
            string resp = "";

            try
            {
                StringBuilder Mensaje = new();

                Mensaje.Append(string.Format("Estimado Cliente:  " + pSfe_FacturaCabeceraDto.nombreRazonSocial));

                var mensaje = $@"{char.ConvertFromUtf32(13)} {char.ConvertFromUtf32(10)} La empresa {pSfe_FacturaCabeceraDto.razonSocialEmisor} ha generado su factura. {char.ConvertFromUtf32(13)} {char.ConvertFromUtf32(10)} 
                               Razón Social: {pSfe_FacturaCabeceraDto.nombreRazonSocial} {char.ConvertFromUtf32(13)} {char.ConvertFromUtf32(10)} 
                               Nro. Factura: {pSfe_FacturaCabeceraDto.numeroFactura.ToString()} {char.ConvertFromUtf32(13)} {char.ConvertFromUtf32(10)}
                               Fecha Emisión: {pSfe_FacturaCabeceraDto.fechaEmision}";

                Mensaje.Append(mensaje);

                Mensaje.Append(char.ConvertFromUtf32(13) + char.ConvertFromUtf32(10));

                Mensaje.Append(string.Format("\n" + pDatosEnvioEmailDto.Empresa + "\n" + pSfe_FacturaCabeceraDto.direccion +
                                             "\nEste Correo fue enviado {0:dd/MM/yyyy} a las {0:HH:mm:ss} horas \nGracias.", pDatosEnvioEmailDto.FechaEnvio));
                Mensaje.Append(string.Format("\n\nEste correo puede contener información que es confidencial y privilegiada legalmente. Si usted no es el destinatario, le solicitamos no copiar, imprimir o retransmitir este correo. Si recibio este correo por error por favor notifique al remitente de inmediato y borre este mensaje y/o cualquier adjunto."));

                Mensaje.Append(char.ConvertFromUtf32(13) + char.ConvertFromUtf32(10));

                Mensaje.Append(char.ConvertFromUtf32(13) + char.ConvertFromUtf32(10));

                Mensaje.Append("SIADCO S.R.L. - www.siadcosrl.com");

                Mensaje.Append(char.ConvertFromUtf32(13) + char.ConvertFromUtf32(10));

                MailMessage mail = new()
                {
                    From = new MailAddress(pDatosEnvioEmailDto.DeEmail!)  // mail.From = new MailAddress(de);
                };

                mail.To.Add(pDatosEnvioEmailDto.ParaEmail!);
                mail.Subject = pDatosEnvioEmailDto.Asunto;
                mail.SubjectEncoding = System.Text.Encoding.UTF8;
                mail.Body = Mensaje.ToString();
                mail.BodyEncoding = System.Text.Encoding.UTF8;
                //mail.IsBodyHtml = true;
                if (pDatosEnvioEmailDto.ArchivoAdjunto1 != "")
                    mail.Attachments.Add(new Attachment(pDatosEnvioEmailDto.ArchivoAdjunto1!));
                if (pDatosEnvioEmailDto.ArchivoAdjunto2 != "")
                    mail.Attachments.Add(new Attachment(pDatosEnvioEmailDto.ArchivoAdjunto2!));

                var pass = Seguridad.Decrypt(pDatosEnvioEmailDto.Password!);

                SmtpClient smtp = new()
                {
                    Port = pDatosEnvioEmailDto.Puerto,
                    Host = pDatosEnvioEmailDto.HostSmtp!,    //"mail.siadcosrl.com"; //mail.dominio.com
                    UseDefaultCredentials = false,
                    Credentials = new System.Net.NetworkCredential(pDatosEnvioEmailDto.DeEmail, pass),
                    //habilita ssl
                    EnableSsl = true
                };

                smtp.Send(mail);

                resp = "Correo Electronico enviado satisfactoriamente!";
            }
            catch (Exception ex)
            {
                resp = "Error : " + ex.Message;

            }
            return resp;
        }

        public static string EnviaMailAnulacionSfe(DatosEnvioEmailDto pDatosEnvioEmailDto, Sfe_FacturaEmitidaAnulacionDto pSfe_FacturaCabeceraDto)
        {
            string resp = "";

            try
            {
                StringBuilder Mensaje = new();

                Mensaje.Append(string.Format("Estimado Cliente:  " + pSfe_FacturaCabeceraDto.NombreRazonSocial));

                var mensaje = $@"{char.ConvertFromUtf32(13)} {char.ConvertFromUtf32(10)} La empresa {pDatosEnvioEmailDto.Empresa} ha generado la anulación de su factura. {char.ConvertFromUtf32(13)} {char.ConvertFromUtf32(10)} 
                        Razón Social: {pSfe_FacturaCabeceraDto.NombreRazonSocial} {char.ConvertFromUtf32(13)} {char.ConvertFromUtf32(10)} 
                        Nro. Factura: {pSfe_FacturaCabeceraDto.NumeroFactura.ToString()} {char.ConvertFromUtf32(13)} {char.ConvertFromUtf32(10)}
                        Fecha Emisión: {pSfe_FacturaCabeceraDto.FechaEmision}
                        Cuf: {pSfe_FacturaCabeceraDto.Cuf} {char.ConvertFromUtf32(13)} {char.ConvertFromUtf32(10)}";

                Mensaje.Append(mensaje);

                Mensaje.Append(char.ConvertFromUtf32(13) + char.ConvertFromUtf32(10));

                Mensaje.Append(string.Format("\n" + pDatosEnvioEmailDto.Empresa + "\n" +
                                             "\nEste Correo fue enviado {0:dd/MM/yyyy} a las {0:HH:mm:ss} horas \nGracias.", pDatosEnvioEmailDto.FechaEnvio));
                Mensaje.Append(string.Format("\n\nEste correo puede contener información que es confidencial y privilegiada legalmente. Si usted no es el destinatario, le solicitamos no copiar, imprimir o retransmitir este correo. Si recibio este correo por error por favor notifique al remitente de inmediato y borre este mensaje y/o cualquier adjunto."));

                Mensaje.Append(char.ConvertFromUtf32(13) + char.ConvertFromUtf32(10));

                Mensaje.Append(char.ConvertFromUtf32(13) + char.ConvertFromUtf32(10));

                Mensaje.Append("SIADCO S.R.L. - www.siadcosrl.com");

                Mensaje.Append(char.ConvertFromUtf32(13) + char.ConvertFromUtf32(10));

                MailMessage mail = new()
                {
                    From = new MailAddress(pDatosEnvioEmailDto.DeEmail!)  // mail.From = new MailAddress(de);
                };

                mail.To.Add(pDatosEnvioEmailDto.ParaEmail!);
                mail.Subject = pDatosEnvioEmailDto.Asunto;
                mail.SubjectEncoding = System.Text.Encoding.UTF8;
                mail.Body = Mensaje.ToString();
                mail.BodyEncoding = System.Text.Encoding.UTF8;
                //mail.IsBodyHtml = true;
                if (pDatosEnvioEmailDto.ArchivoAdjunto1 != "")
                    mail.Attachments.Add(new Attachment(pDatosEnvioEmailDto.ArchivoAdjunto1!));
                if (pDatosEnvioEmailDto.ArchivoAdjunto2 != "")
                    mail.Attachments.Add(new Attachment(pDatosEnvioEmailDto.ArchivoAdjunto2!));

                var pass = Seguridad.Decrypt(pDatosEnvioEmailDto.Password!);

                SmtpClient smtp = new()
                {
                    Port = pDatosEnvioEmailDto.Puerto,
                    Host = pDatosEnvioEmailDto.HostSmtp!,    //"mail.siadcosrl.com"; //mail.dominio.com
                    UseDefaultCredentials = false,
                    Credentials = new System.Net.NetworkCredential(pDatosEnvioEmailDto.DeEmail, pass),
                    //habilita ssl
                    EnableSsl = true
                };

                smtp.Send(mail);

                resp = "Correo Electronico enviado satisfactoriamente!";
            }
            catch (Exception ex)
            {
                resp = "Error : " + ex.Message;

            }
            return resp;
        }

        public static string FormatoNumeroDecimalString(string pNumero)
        {
            return string.Format("{0:0.00}", decimal.Parse(pNumero, NumberStyles.Currency)).ToString();
        }
        public static string FormatoNumeroDecimalIceString(string pNumero)
        {
            return string.Format("{0:0.00000}", decimal.Parse(pNumero, NumberStyles.Currency)).ToString();
        }

        public static void ImprimirPDF(string pFilepath)
        {
            Spire.Pdf.PdfDocument doc = new();

            //Load a PDF file

            doc.LoadFromFile(pFilepath);

            //Print with default printer

            doc.Print();

        }

        public static string ObtenerImpresoraPredeterminada()
        {
            try
            {
                var impresora = string.Empty;

                ObjectQuery query = new(
                "Select * From Win32_Printer " +
                "Where Default = True");

                ManagementObjectSearcher searcher = new(query);

                foreach (ManagementObject mo in searcher.Get().Cast<ManagementObject>())
                {
                    if (((bool?)mo["Default"]) ?? false)
                    {
                        impresora = mo["Name"] as string;
                    }
                }

                return impresora!;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

        }

        public static void RunExecutable(string executable, string arguments)
        {
            ProcessStartInfo starter = new(executable, arguments)
            {
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                UseShellExecute = false
            };

            Process process = new()
            {
                StartInfo = starter
            };

            process.Start();

            StringBuilder buffer = new();

            using (StreamReader reader = process.StandardOutput)
            {
                string line = reader.ReadLine()!;
                while (line != null)
                {
                    buffer.Append(line);
                    buffer.Append(Environment.NewLine);
                    line = reader.ReadLine()!;
                    Thread.Sleep(100);
                }
            }
            if (process.ExitCode != 0)
            {
                throw new Exception(string.Format(@"""{0}"" exited with ExitCode {1}. Output: {2}", executable, process.ExitCode, buffer.ToString()));
            }
        }

        public static string AsignarInicioUrlSin(int pCodigoDocumentoSector)
        {
            switch (pCodigoDocumentoSector)
            {
                case 1:
                    return "api/CompraVenta/";
                case 2:
                    return "api/Alquiler/";
                case 14:
                    return "api/FacturaAlcanzadaIce/";
                case 6:
                    return "api/ServiciosTuristicos/";
                case 16:
                    return "api/Hoteles/";
                case 24:
                    return "NotasCreditoDebito/";
                case 35:
                    return "api/CompraVentaBonificaciones/";
                case 48:
                    return "NotasCreditoDebito/";
                default:
                    return "";
            }
        }

        /// <summary>
        /// retorna el valor en funcion al campo ConfigId de la tabla Config <br/>
        /// Campo Tipo de la tabla Config: C = String, I = int, L = Bolean, N = Decimal, si no extiste null
        /// </summary>
        /// <param name="pConfigId">Campo ConfigId de la tabla Config</param>
        /// <returns>tipo dynamic en funcion al tipo</returns>
        public static dynamic ObtenrValorConfig(string pConfigId)
        {
            try
            {
                var switch_on = Principal.ConfigListDtos!.Where(x => x.ConfigId == pConfigId).First().Tipo;

                switch (switch_on)
                {
                    case "C": // Cadena
                        return Convert.ToString(Principal.ConfigListDtos!.Where(x => x.ConfigId == pConfigId).First().Valor)!;
                    case "I": // Entero
                        return Convert.ToInt32(Principal.ConfigListDtos!.Where(x => x.ConfigId == pConfigId).First().Valor);
                    case "L": // Booleano
                        return Convert.ToBoolean(Principal.ConfigListDtos!.Where(x => x.ConfigId == pConfigId).First().Valor);
                    case "N": // Decimal
                        return Convert.ToDecimal(Principal.ConfigListDtos!.Where(x => x.ConfigId == pConfigId).First().Valor);
                    default:
                        return null!;

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
        #endregion App

        #region Dgw
        public static void AgregarFilaCombos(DataGridView pDgw, int pIndice, string pNombreCombo)
        {
            try
            {
                DataGridViewComboBoxCell comboBoxCell = (DataGridViewComboBoxCell)pDgw.Rows[pIndice].Cells[pNombreCombo];

                comboBoxCell.DisplayMember = "Nombre";
                comboBoxCell.ValueMember = "Codigo";

                if (comboBoxCell.Items.Count > 0)
                {
                    var firstItem = ((AyudaBusquedaDto)comboBoxCell.Items[0]!).Codigo;

                    comboBoxCell.Value = firstItem; // Asignar el primer ítem
                }
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }
        #endregion Dgw
        #endregion 
    }
}

