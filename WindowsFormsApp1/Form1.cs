using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
         

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbApe.Clear();
            tbNom.Clear();
            tbEst.Clear();
            tbTel.Clear();
            tbEdad.Clear();
            rbFem.Checked = false;
            rbMasculino.Checked = false;
        }
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            string nombre = tbNom.Text;
            string apellidos = tbApe.Text;
            string tel = tbTel.Text;
            string edad = tbEdad.Text;
            string estatura = tbEst.Text;
            string genero = "";
            if (rbFem.Checked)
            {
                genero = "Femenino";
            }
            else if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            string datos = $"Nombre : {nombre}\r\nApellido : {apellidos}\r\n" + $"Telefono : {tel}\r\nEstatura : {estatura}\r\n" + $"Edad : {edad}\r\nGenero : {genero}\r\n";
            MessageBox.Show(datos, "Valores ingresados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            string ruta = "C: \\Users\\DELL\\source\\repost\\3OLIDTS2025.txt";
            string ruta = "C: \\Users\\DELL\\source\\repost\\3OLIDTS2025.txt";
            bool archivoExistente = File.Exists(ruta);
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                if (archivoExistente)
                {
                    writer.WriteLine();
                }
                writer.WriteLine(datos);
            }

        }

    }
}
