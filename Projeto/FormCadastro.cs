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
    public partial class FormCadastro : Form
    {
        private readonly LivroRepositorio repo = new LivroRepositorio();
        private bool editando = false;
        public FormCadastro()
        {
            InitializeComponent();
        }

        // ---------- BUSCAR ----------
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCodigo.Text, out int codigo))
            {
                MessageBox.Show("Digite um código numérico.");
                return;
            }

            Livro livro = repo.Buscar(codigo);
            if (livro == null)
            {
                MessageBox.Show("Livro não encontrado.");
                return;
            }

            txtTitulo.Text = livro.Titulo;
            txtAutor.Text = livro.Autor;
            txtAno.Text = livro.Ano.ToString();
            cmbGenero.Text = livro.Genero;
            editando = true;
            txtCodigo.ReadOnly = true;
        }

        // ---------- SALVAR ----------
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            // 1) Campos vazios
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtTitulo.Text) ||
                string.IsNullOrWhiteSpace(txtAutor.Text) ||
                string.IsNullOrWhiteSpace(txtAno.Text) ||
                string.IsNullOrWhiteSpace(cmbGenero.Text))
            {
                MessageBox.Show("Preencha todos os campos.");
                return;
            }

            // 2) Código numérico
            if (!int.TryParse(txtCodigo.Text, out int codigo))
            {
                MessageBox.Show("O Código deve ser um número.");
                txtCodigo.Focus();
                return;
            }

            // 3) Ano no formato 0000
            string textoAno = txtAno.Text.Trim();
            if (textoAno.Length != 4 || !textoAno.All(char.IsDigit))
            {
                MessageBox.Show("Ano inválido. Use 4 dígitos, no formato 0000 (exemplo: 2006).");
                txtAno.Focus();
                return;
            }

            int ano = int.Parse(textoAno);

            // 4) Ano não pode ser zero nem maior que o ano atual
            if (ano < 1 || ano > DateTime.Now.Year)
            {
                MessageBox.Show("O ano deve estar entre 0001 e " + DateTime.Now.Year + ".");
                txtAno.Focus();
                return;
            }

            // 5) Evita sobrescrever um livro existente sem ter usado o Buscar
            if (!editando && repo.Buscar(codigo) != null)
            {
                MessageBox.Show("Já existe um livro com este código.\n" +
                                "Use o Buscar para editá-lo ou escolha outro código.");
                txtCodigo.Focus();
                return;
            }

            // 6) Cria o objeto e persiste no disco
            var livro = new Livro
            {
                Codigo = codigo,
                Titulo = txtTitulo.Text.Trim(),
                Autor = txtAutor.Text.Trim(),
                Ano = ano,
                Genero = cmbGenero.Text
            };

            repo.Salvar(livro);
            MessageBox.Show("Livro salvo com sucesso!");
            LimparCampos();
        }

        // ---------- EXCLUIR ----------
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCodigo.Text, out int codigo))
            {
                MessageBox.Show("Digite o código do livro a excluir.");
                return;
            }

            var resposta = MessageBox.Show("Deseja realmente excluir?",
                "Confirmação", MessageBoxButtons.YesNo);
            if (resposta != DialogResult.Yes) return;

            if (repo.Excluir(codigo))
            {
                MessageBox.Show("Livro excluído.");
                LimparCampos();
            }
            else
            {
                MessageBox.Show("Código não encontrado.");
            }
        }

        // ---------- LIMPAR ----------
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            txtCodigo.Clear();
            txtTitulo.Clear();
            txtAutor.Clear();
            txtAno.Clear();
            cmbGenero.SelectedIndex = -1;
            editando = false;
            txtCodigo.ReadOnly = false;
            txtCodigo.Focus();
        }

        // ---------- Métodos vazios criados pelo designer (não apagar) ----------
        private void label1_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void cmbGenero_SelectedIndexChanged(object sender, EventArgs e) { }
        private void FormCadastro_Load(object sender, EventArgs e) { }
        private void txtCodigo_TextChanged(object sender, EventArgs e) { }
    }
}