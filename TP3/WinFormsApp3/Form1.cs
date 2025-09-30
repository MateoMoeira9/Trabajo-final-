namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double total = 0;

            try
            {
                if (AccesB.Checked)
                {
                    total += 200;
                }
                if (plsqlB.Checked)
                {
                    total += 2000;
                }
                if (tranctB.Checked)
                {
                    total += 2500;
                }
                if (vsnB.Checked)
                {
                    total += 15000;
                }
                if (sqlserverB.Checked)
                {
                    total += 20000;
                }
                if (oracleB.Checked)
                {
                    total += 30000;
                }
                if (mysqlB.Checked)
                {
                    total += 10000;
                }
                if (phpB.Checked)
                {
                    total += 8500;
                }

                if (rbSabado.Checked)
                {
                    total = total + ((total * 15) / 100);
                }

                total = total + ((total * 21) / 100);

                _total.Text = total.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Deves seleccionar una opcion");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AccesB.Checked = false;
            plsqlB.Checked = false;
            tranctB.Checked = false;
            vsnB.Checked = false;
            sqlserverB.Checked = false;
            oracleB.Checked = false;
            mysqlB.Checked = false;
            phpB.Checked = false;
            rbSabado.Checked = false;
            _total.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
