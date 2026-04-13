using MySql.Data.MySqlClient;
using System.Data;
using System.Windows.Forms;
namespace CadastroAlunos
{
    public partial class Form1 : Form
    {
        string conexao = "server=localhost;user=root;password=;database=escola;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(conexao);

            string sqldatagrid = "SELECT id_aluno, nome_aluno, email FROM Alunos";

            MySqlDataAdapter da = new MySqlDataAdapter(sqldatagrid, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dtgCadastro.DataSource = dt;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(conexao);

            try
            {
                con.Open();

                string sql = "INSERT INTO alunos (nome_aluno, email) VALUES (@nome, @email)";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Aluno cadastrado!");


            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dtgCadastro_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

