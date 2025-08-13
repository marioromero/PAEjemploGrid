using System;
using System.Windows.Forms;

namespace PAEjemploGrid
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Configurar el DataGridView con columnas desde el inicio
            datos.AutoGenerateColumns = false;
            datos.AllowUserToAddRows = false;
            datos.ReadOnly = true;

            datos.Columns.Clear();
            datos.Columns.Add("Nombre", "Nombre");            // string (Persona)
            datos.Columns.Add("Codigo", "Código");            // int (Cliente)
            datos.Columns.Add("Edad", "Edad");                // int (Persona)
            datos.Columns.Add("ClienteDesde", "Cliente desde"); // DateTime (Cliente)
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validar Nombre
            string nombre = (textBox1.Text ?? "").Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("El nombre (TextBox1) es obligatorio.");
                textBox1.Focus();
                return;
            }

            // Validar Código
            int codigo;
            if (!int.TryParse((textBox2.Text ?? "").Trim(), out codigo))
            {
                MessageBox.Show("El código (TextBox2) debe ser un número entero.");
                textBox2.Focus();
                return;
            }

            // Validar Edad
            int edad;
            if (!int.TryParse((textBox3.Text ?? "").Trim(), out edad))
            {
                MessageBox.Show("La edad (TextBox3) debe ser un número entero.");
                textBox3.Focus();
                return;
            }

            // Obtener fecha desde DateTimePicker
            DateTime clienteDesde = dateTimePicker1.Value;

            // Crear objeto Cliente (hijo de Persona)
            Cliente cli = new Cliente(nombre, edad, codigo, clienteDesde);

            Cliente cli2 = new Cliente();

            // Agregar al grid
            datos.Rows.Add(cli.Nombre, cli.Codigo, cli.Edad, cli.ClienteDesde.ToShortDateString());

            // Limpiar entradas
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            dateTimePicker1.Value = DateTime.Today;
            textBox1.Focus();
        }
    }

    // Clase padre
    public class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public Persona() { }

        public Persona(string nombre, int edad)
        {
            this.Nombre = nombre;
            this.Edad = edad;
        }
    }

    // Clase hija
    public class Cliente : Persona
    {
        public int Codigo { get; set; }
        public DateTime ClienteDesde { get; set; }

        public Cliente() { }

        public Cliente(string nombre, int edad, int codigo, DateTime clienteDesde)
            : base(nombre, edad)
        {
            this.Codigo = codigo;
            this.ClienteDesde = clienteDesde;
        }
    }
}
