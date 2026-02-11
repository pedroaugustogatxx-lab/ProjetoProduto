using ProjetoProduto;
using System;
using System.Windows.Forms;

namespace ProjetoProduto
{
    public partial class Form1 : Form
    {
        private readonly GerenciadorTarefas _ger = new GerenciadorTarefas();

        public Form1()
        {
            InitializeComponent();
            AtualizarLista();
        }

        private void AtualizarLista()
        {
            lstTarefas.Items.Clear();
            foreach (var t in _ger.Tarefas)
                lstTarefas.Items.Add(t);

            btnDesfazer.Enabled = true; // opcional: você pode validar pelo histórico se quiser
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            try
            {
                _ger.Adicionar(txtTitulo.Text);
                txtTitulo.Clear();
                txtTitulo.Focus();
                AtualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            int idx = lstTarefas.SelectedIndex;
            if (idx < 0)
            {
                MessageBox.Show("Selecione uma tarefa.", "Aviso");
                return;
            }

            try
            {
                _ger.Remover(idx);
                AtualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro");
            }
        }

        private void btnConcluir_Click(object sender, EventArgs e)
        {
            int idx = lstTarefas.SelectedIndex;
            if (idx < 0)
            {
                MessageBox.Show("Selecione uma tarefa.", "Aviso");
                return;
            }

            try
            {
                _ger.Concluir(idx);
                AtualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro");
            }
        }

        private void btnDesfazer_Click(object sender, EventArgs e)
        {
            bool ok = _ger.Desfazer();
            if (!ok)
                MessageBox.Show("Nada para desfazer.", "Info");

            AtualizarLista();
        }

        private void txtTitulo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
