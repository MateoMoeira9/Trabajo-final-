namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                double Numero = Convert.ToDouble(numero.Text);


                if (radioButton1.Checked)
                {

                    label2.Text = "Resultado : " + (Numero % 2 == 0);
                }
                else if (radioButton2.Checked)
                {
                    label2.Text = "Resultado : " + (Numero % 2 != 0);
                }
                else if (radioButton3.Checked)
                {
                    if (Numero < 2) label2.Text = "Resultado : " + false;

                    int sumaDivisores = 1;
                    for (int i = 2; i <= Numero / 2; i++)
                    {
                        if (Numero % i == 0)
                        {
                            sumaDivisores += i;
                        }
                    }

                    label2.Text = "Resulatado : " + (sumaDivisores == Numero);
                }
                else
                {
                    MessageBox.Show("Hay que seleccionar un valor");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label2.Text = ": ";
            numero.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
