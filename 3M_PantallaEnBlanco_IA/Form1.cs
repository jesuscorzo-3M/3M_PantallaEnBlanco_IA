using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3M_PantallaEnBlanco_IA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ConfigurarFormulario()
        {
            // Cambiar el título del formulario (lo que dice arriba)
            this.Text = "Sistema de Registro - Bienvenido";

            // Cambiar el color de fondo (Background)
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Cambiar el icono del formulario por código (opcional si ya se asignó en propiedades)
            // try 
            // {
            //     this.Icon = new Icon("ruta_de_tu_icono.ico");
            // }
            // catch { /* En caso de no encontrar el archivo, mantiene el predeterminado */ }

            // Estado inicial del Label de resultado
            lblResultado.Text = "Por favor, ingresa tus datos y presiona Aceptar.";
            lblResultado.ForeColor = Color.DarkSlateGray;
        }


        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Obtener texto y limpiar espacios en blanco al inicio o final
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();

            // Validación: Verificar que los campos no estén vacíos
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido))
            {
                lblResultado.Text = "⚠️ Error: Debes llenar ambos campos (Nombre y Apellido).";
                lblResultado.ForeColor = Color.Crimson;

                // Enfocar el campo vacío
                if (string.IsNullOrEmpty(nombre))
                    txtNombre.Focus();
                else
                    txtApellido.Focus();

                return;
            }

            // Mostrar el resultado concatenado en el Label
            lblResultado.Text = $"✅ ¡Bienvenido, {nombre} {apellido}! Registro completado.";
            lblResultado.ForeColor = Color.DarkGreen;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            lblResultado.Text = "Formulario reiniciado.";
            lblResultado.ForeColor = Color.DarkSlateGray;
            txtNombre.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
