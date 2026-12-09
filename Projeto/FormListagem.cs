using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto
{
    public partial class FormListagem : Form
    {
        private readonly LivroRepositorio repo = new LivroRepositorio();

        public FormListagem()
        {
            InitializeComponent();
        }

        private void FormListagem_Activated(object sender, EventArgs e)
        {
            dgvLivros.DataSource = null;
            dgvLivros.DataSource = repo.Carregar();
            dgvLivros.Columns["Codigo"].HeaderText = "Código";
            dgvLivros.Columns["Titulo"].HeaderText = "Título";
            dgvLivros.Columns["Genero"].HeaderText = "Gênero";
        }

        private void dgvLivros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
