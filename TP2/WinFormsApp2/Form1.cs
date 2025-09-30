namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (duo.Checked)
            {
                cantidadPaqueteDuo.Enabled = true;
            }
            else
            {
                cantidadPaqueteDuo.Enabled = false;
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void infantil_CheckedChanged(object sender, EventArgs e)
        {
            if (infantil.Checked)
            {
                cantidadPaqueteInfantil.Enabled = true;
            }
            else
            {
                cantidadPaqueteInfantil.Enabled = false;
            }
        }

        private void familiar_CheckedChanged(object sender, EventArgs e)
        {
            if (familiar.Checked)
            {
                cantidadPaqueteFamiliar.Enabled = true;
            }
            else
            {
                cantidadPaqueteFamiliar.Enabled = false;
            }
        }

        private void trio_CheckedChanged(object sender, EventArgs e)
        {
            if (trio.Checked)
            {
                cantidadElTrio.Enabled = true;
            }
            else
            {
                cantidadElTrio.Enabled = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double Subtotal = 0;

                if (infantil.Checked)
                {
                    Subtotal += Convert.ToDouble(cantidadPaqueteInfantil.Text) * 85.50;
                }
                if (familiar.Checked)
                {
                    Subtotal += Convert.ToDouble(cantidadPaqueteFamiliar.Text) * 90;
                }
                if (duo.Checked)
                {
                    Subtotal += Convert.ToDouble(cantidadPaqueteDuo.Text) * 105;
                }
                if (trio.Checked)
                {
                    Subtotal += Convert.ToDouble(cantidadElTrio.Text) * 95.50;
                }

                _sutotal.Text = Subtotal.ToString();

                _iva.Text = ((20 * Subtotal) / 100).ToString();

                _total_a_pagar.Text = (Subtotal + ((20 * Subtotal) / 100)).ToString();

            }catch(Exception er)
            {
                MessageBox.Show("Seleccione un valor");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _sutotal.Text = "";
            _iva.Text = "";
            _total_a_pagar.Text = "";
            cantidadElTrio.Text = "";
            cantidadPaqueteDuo.Text = "";
            cantidadPaqueteFamiliar.Text = "";
            cantidadPaqueteInfantil.Text = "";

        }
    }
}
