using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Editor_de_Grafos
{
    public partial class Editor : Form
    {
        public Editor()
        {
            InitializeComponent();
        }

        #region Botoes de Algoritmo do Menu
        private void BtParesOrd_Click(object sender, EventArgs e)
        {
            string pares = g.ParesOrdenados();
            MessageBox.Show(pares, "Pares Ordenados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtGrafoEuleriano_Click(object sender, EventArgs e)
        {
            if (g.IsEuleriano())
                MessageBox.Show("O grafo é Euleriano!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("O grafo não é Euleriano!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtGrafoUnicursal_Click(object sender, EventArgs e)
        {
            if (g.IsUnicursal())
                MessageBox.Show("O grafo é Unicursal!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("O grafo não é Unicursal!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtBuscaProfundidade_Click(object sender, EventArgs e)
        {
            g.Profundidade(g.getVerticeMarcado().getNum());
        }

        #endregion --------------------------------------------------------------------------------------------------

        #region botoes restantes do menu

        private void BtNovo_Click(object sender, EventArgs e)
        {
            g.limpar();
        }

        private void BtAbrir_Click(object sender, EventArgs e)
        {
            if (OPFile.ShowDialog() == DialogResult.OK)
            {
                g.abrirArquivo(OPFile.FileName);
                g.Refresh();
            }
        }

        private void BtSalvar_Click(object sender, EventArgs e)
        {
            if (SVFile.ShowDialog() == DialogResult.OK)
            {
                g.SalvarArquivo(SVFile.FileName);
            }
        }

        private void BtSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtPeso_Click(object sender, EventArgs e)
        {
            if (BtPeso.Checked)
            {
                BtPeso.Checked = false;
                g.setExibirPesos(false);

            }
            else
            {
                BtPeso.Checked = true;
                g.setExibirPesos(true);
            }
            g.Refresh();
        }

        private void BtPesoAleatorio_Click(object sender, EventArgs e)
        {
            if (BtPesoAleatorio.Checked)
            {
                BtPesoAleatorio.Checked = false;
                g.setPesosAleatorios(false);
            }
            else
            {
                BtPesoAleatorio.Checked = true;
                g.setPesosAleatorios(true);
            }
        }

        private void BtSobre_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Editor de Grafos - 2026/1\n\n" +
                "Desenvolvido por:\nNatan Macedo de Magalhaes\n" +
                "Prof. Virgilio Borges de Oliveira\n" +
                "72500964 Otávio Tadeu Magalhães Ferreira (co-autor)\n\n" +
                "Algoritmos e Estruturas de Dados II\nFaculdade COTEMIG\nSomente para fins didáticos.", "Sobre o Editor de Grafos...", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion --------------------------------------------------------------------------------------------------

        private void completarGrafoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.CompletarGrafo();
            g.setVerticeMarcado(null);
        }

        private void profundidadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (g.getVerticeMarcado() != null)
            {
                g.Profundidade(g.getVerticeMarcado().getNum());
            }
            else
            {
                g.Profundidade(0);
            }

        }

        private void excluirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Vertice v = g.getVerticeMarcado();
            if (v != null)
            {
                g.setVerticeMarcado(null);
                g.removerVertice(v);
            }
            else
            {
                MessageBox.Show("Clique em um vértice para selecioná-lo antes de excluir.");
            }
        }

        private void larguraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (g.getVerticeMarcado() != null)
            {
                g.Largura(g.getVerticeMarcado().getNum());
            }
            else
            {
                g.Largura(0);
            }
        }

        private void limparCoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.LimparCores();
        }

        private void EarvoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (g.getVerticeMarcado() != null)
            {
                if (g.IsArvore(g.getVerticeMarcado().getNum()))
                {
                    MessageBox.Show("O grafo é uma árvore");
                }
                else
                    MessageBox.Show("O grafo não é uma árvore");
            }
            else
            {
                if (g.IsArvore(0))
                {
                    MessageBox.Show("O grafo é uma árvore");
                }
                else
                    MessageBox.Show("O grafo não é uma árvore");
            }
        }

        private void aGMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.LimparCores();

            if (g.getVerticeMarcado() != null)
            {
                g.AGM(g.getVerticeMarcado().getNum());
            }
            else
            {
                g.AGM(0);
            }
        }

        private void custoMinimoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            g.ExecutarCaminhoMinimo();
        }

        private void numeroCromaticoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.NumeroCromatico();
        }
    }
}
