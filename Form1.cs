namespace PracticosTaller
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // concatenar apellido y nombre
            string apellido = textBox1.Text;
            string nombre = textBox2.Text;
            textBox3.Text = apellido + " " + nombre;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Lapellido_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void BEliminar_Click(object sender, EventArgs e)
        {
            textBox3.Clear();
        }

        private void BSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys KeyData)
        {
            if (KeyData == (Keys.Control | Keys.S))
            {
                Application.Exit();
                return true;
            }
            return base.ProcessCmdKey(ref msg, KeyData);
        }
    }
}
