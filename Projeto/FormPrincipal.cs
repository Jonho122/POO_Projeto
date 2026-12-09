using System;
using System.Windows.Forms;

namespace Projeto
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void cadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFilho<FormCadastro>();
        }

        private void listagemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFilho<FormListagem>();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void AbrirFilho<T>() where T : Form, new()
        {
            foreach (Form f in MdiChildren)
            {
                if (f is T)
                {
                    f.Activate();
                    return;
                }
            }

            var novo = new T();
            novo.MdiParent = this;   // isso é o que faz ser "MDI"
            novo.Show();
        }
    }
}