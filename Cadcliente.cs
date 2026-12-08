
using System;
using System.Windows.Forms;

namespace SistemaMecanicaACQ
{
    public partial class Cadcliente : Form
    {
        public Cadcliente()
        {
            InitializeComponent();
        }

        // Botão limpar
        private void button1_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            TxtNome.Clear();
            txtEmail.Clear();
            txtTele.Clear();
            TxtCep.Clear();
            TxtRua.Clear();
            TxtNum.Clear();
            TXtBairro.Clear();
            TxtCidade.Clear();
            TxtPais.Clear();
            txtcom.Clear();

            dateTimePicker1.Value = DateTime.Today;

            rbMasculino.Checked = false;
            rbFeminino.Checked = false;
            rbNaoinf.Checked = false;

            Cbestado.SelectedIndex = -1;
        }

        // Botão cadastrar
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNome.Text))
            {
                MessageBox.Show(
                    "O campo Nome é obrigatório!",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                TxtNome.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTele.Text))
            {
                MessageBox.Show(
                    "Informe o telefone !",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTele.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show(
                    "Informe o E-mial!",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTele.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtCep.Text))
            {
                MessageBox.Show(
                    "Informe o seu CEP!",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTele.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtRua.Text))
            {
                MessageBox.Show(
                    "Informe sua rua!",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTele.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtNum.Text))
            {
                MessageBox.Show(
                    "Informe o numero!",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTele.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtcom.Text))
            {
                MessageBox.Show(
                    "Informe o complemento!",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTele.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TXtBairro.Text))
            {
                MessageBox.Show(
                    "Informe o bairro!",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTele.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtCidade.Text))
            {
                MessageBox.Show(
                    "Informe sua cidade!",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTele.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtPais.Text))
            {
                MessageBox.Show(
                    "Informe o seu pais!",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtTele.Focus();
                return;
            }


            MessageBox.Show(
                "Cliente preenchido com sucesso!",
                "Cadastro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // validação da opçao genero
            if (!rbMasculino.Checked && !rbFeminino.Checked && !rbNaoinf.Checked)
            {
                MessageBox.Show("Selecionew uma opção de gênero", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //validação do estado

            if (Cbestado.SelectedIndex == -1 || string.IsNullOrWhiteSpace(Cbestado.Text)) ;
            {
                MessageBox.Show("Selecione um estado", "validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            } 

        }

         

        // Botão cancelar
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult resposta = MessageBox.Show(
                "Deseja realmente cancelar?",
                "Cancelar cadastro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
