using System;
using System.Drawing;
using System.Windows.Forms;
using Capa_Controlador_Navegador;
using Capa_Vista_Navegador;

namespace Mantenimiento_Examen
{
    public partial class Frm_Mantenimiento_Secciones : Form
    {
        public Frm_Mantenimiento_Secciones()
        {
            InitializeComponent();

            Cls_ConfiguracionDataGridView config =
                new Cls_ConfiguracionDataGridView
                {
                    Ancho = 1100,
                    Alto = 200,
                    PosX = 10,
                    PosY = 300,
                    ColorFondo = Color.AliceBlue,
                    TipoScrollBars = ScrollBars.Both,
                    Nombre = "dgv_Secciones"
                };

            string[] columnas =
            {
                "tbl_secciones",
                "codigo_seccion",
                "nombre_seccion",
                "estatus_seccion"
            };

            string[] etiquetas =
            {
                "Código",
                "Nombre",
                "Estado"
            };

            navegador1.configurarDataGridView(config);

            navegador1.SNombreTabla = columnas[0];
            navegador1.SAlias = columnas;
            navegador1.SEtiquetas = etiquetas;

            navegador1.mostrarDatos();
        }
    }
}