namespace TwiceAA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtSenha.PasswordChar = '*';
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEntra_Click(object sender, EventArgs e)
        {
            string usuario = txtLogin.Text;
            string senha = txtSenha.Text;

            if (usuario == "momo" && senha == "more")
            {
                this.Hide();
                Sistema_T menu = new Sistema_T();
                menu.ShowDialog();
                this.Hide();
            }

            else

            {
                MessageBox.Show("Algo esta errado, favor confira os seus dados");
            }

            Sistema_T  telaPrincipal = new();
            telaPrincipal.Show();
            this.Hide();
        }
    }
}
