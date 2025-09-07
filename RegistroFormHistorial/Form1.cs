using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RegistroFormHistorial
{
    public partial class Form1 : Form
    {
        HistoryService history;
        string csvPath;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            csvPath = System.IO.Path.Combine(Application.StartupPath, "historial.csv");
            history = new HistoryService(csvPath);
            LoadHistory();

            this.BackColor = Color.FromArgb(20, 20, 35);
            foreach (Control c in this.Controls)
            {
                if (c is Label) ((Label)c).ForeColor = Color.White;
            }
            groupGenero.BackColor = Color.FromArgb(90, 40, 140);
            groupGenero.ForeColor = Color.White;
            btnGuardar.BackColor = Color.DarkGreen;
            btnGuardar.ForeColor = Color.White;
            btnBorrar.BackColor = Color.Maroon;
            btnBorrar.ForeColor = Color.White;
        }

        void LoadHistory()
        {
            gridHist.DataSource = history.LoadAll();
        }

        bool IsNumber(string s)
        {
            double d;
            return double.TryParse(s.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out d);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNombre.Text) ||
                string.IsNullOrWhiteSpace(tbApellidos.Text))
            {
                MessageBox.Show("Nombre y Apellidos son requeridos.", "Validacion");
                return;
            }
            if (!string.IsNullOrWhiteSpace(tbEdad.Text) && !IsNumber(tbEdad.Text))
            {
                MessageBox.Show("Edad debe ser numero.", "Validacion");
                return;
            }
            if (!string.IsNullOrWhiteSpace(tbEstatura.Text) && !IsNumber(tbEstatura.Text))
            {
                MessageBox.Show("Estatura debe ser numero.", "Validacion");
                return;
            }
            if (!string.IsNullOrWhiteSpace(tbTelefono.Text) && !IsNumber(tbTelefono.Text))
            {
                MessageBox.Show("Telefono debe ser numero.", "Validacion");
                return;
            }

            string genero = rbMasculino.Checked ? "Masculino" :
                            rbFemenino.Checked ? "Femenino" : "NA";

            string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            history.Append(fecha,
                tbNombre.Text.Trim(),
                tbApellidos.Text.Trim(),
                tbTelefono.Text.Trim(),
                tbEstatura.Text.Trim(),
                tbEdad.Text.Trim(),
                genero);

            LoadHistory();
            Limpiar();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        void Limpiar()
        {
            tbNombre.Text = "";
            tbApellidos.Text = "";
            tbTelefono.Text = "";
            tbEstatura.Text = "";
            tbEdad.Text = "";
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
            tbNombre.Focus();
        }
    }
}
