namespace SistemaMecanicaACQ
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }



        private void bntEntrar_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text == "Jailson" && txtSenha.Text == "Mendes")
            {
                this.Hide();
                TelaInicial menu = new TelaInicial();
                menu.ShowDialog();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Algo esta errado, favor confira os seus dados");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
                
        }
    }
}
