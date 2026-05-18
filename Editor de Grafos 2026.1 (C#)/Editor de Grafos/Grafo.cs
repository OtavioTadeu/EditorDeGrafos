using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Editor_de_Grafos
{
    public class Grafo : GrafoBase, iGrafo
    {
        Random randNum = new Random();

        public bool[] visitado;


        public void AGM(int v)
        {
            Fila f = new Fila(getN());
            visitado = new bool[getN()];
            visitado[v] = true;
            int[] custo = new int[getN()];
            int[] pai = new int[getN()];

            for (int i = 0; i < getN(); i++) // defini todos os pesos como infinito
            {
                custo[i] = int.MaxValue;
                pai[i] = -1; // -1 indica que não tem pai ainda
                visitado[i] = false;
            }
            custo[v] = 0; // defini o peso do vértice inicial como 0

            for (int count = 0; count < getN(); count++)
            {
                int u = -1;
                int min = int.MaxValue;

                for (int i = 0; i < getN(); i++) // busca qual o vértice mais barato
                {
                    if (!visitado[i] && custo[i] < min)
                    {
                        min = custo[i];
                        u = i;
                    }
                }

                if (u == -1) break; // caso o grafo não tenha conexões

                visitado[u] = true;
                getVertice(u).setCor(Color.Chartreuse);

                if (pai[u] != -1)
                {
                    getAresta(pai[u], u).setCor(Color.LightGreen);
                }

                this.Refresh();
                Thread.Sleep(300);

                for (int i = 0; i < getN(); i++)
                {
                    var aresta = getAresta(u, i);

                    if (aresta != null && !visitado[i])
                    {
                        int pesoAresta = aresta.getPeso();

                        if (pesoAresta < custo[i])
                        {
                            custo[i] = pesoAresta;
                            pai[i] = u;
                        }
                    }
                }
            }
        }

        public void ExecutarCaminhoMinimo()
        {
            Form prompt = new Form()
            {
                Width = 320,
                Height = 220,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Escolha os Vértices",
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblInstrucao = new Label() { Left = 20, Top = 15, Text = "Selecione os vértices de origem e destino:", Width = 260 };

            Label lblOrigem = new Label() { Left = 20, Top = 55, Text = "Origem:", Width = 60 };
            ComboBox cbOrigem = new ComboBox() { Left = 90, Top = 52, Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblDestino = new Label() { Left = 20, Top = 95, Text = "Destino:", Width = 60 };
            ComboBox cbDestino = new ComboBox() { Left = 90, Top = 92, Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };

            for (int i = 1; i <= getN(); i++)
            {
                cbOrigem.Items.Add($"Vértice {i}");
                cbDestino.Items.Add($"Vértice {i}");
            }

            if (getN() > 0) cbOrigem.SelectedIndex = 0;
            if (getN() > 1) cbDestino.SelectedIndex = 1; else if (getN() > 0) cbDestino.SelectedIndex = 0;

            Button btnConfirmar = new Button() { Text = "Iniciar Dijkstra", Left = 90, Top = 140, Width = 170, DialogResult = DialogResult.OK };

            prompt.Controls.Add(lblInstrucao);
            prompt.Controls.Add(lblOrigem);
            prompt.Controls.Add(cbOrigem);
            prompt.Controls.Add(lblDestino);
            prompt.Controls.Add(cbDestino);
            prompt.Controls.Add(btnConfirmar);
            prompt.AcceptButton = btnConfirmar;

            if (prompt.ShowDialog() == DialogResult.OK)
            {
                int origem = cbOrigem.SelectedIndex;
                int destino = cbDestino.SelectedIndex;

                CaminhoMinimo(origem, destino);
            }
        }

        public void CaminhoMinimo(int origem, int destino)
        {

            visitado = new bool[getN()];
            int[] distancia = new int[getN()];
            int[] pai = new int[getN()];

            for (int i = 0; i < getN(); i++)
            {
                distancia[i] = int.MaxValue;
                pai[i] = -1;
                visitado[i] = false;
            }

            distancia[origem] = 0;

            for (int count = 0; count < getN(); count++)
            {
                int u = -1;
                int min = int.MaxValue;

                for (int i = 0; i < getN(); i++)
                {
                    if (!visitado[i] && distancia[i] < min)
                    {
                        min = distancia[i];
                        u = i;
                    }
                }

                if (u == -1) break;

                visitado[u] = true;

                if (u == destino) break;

                for (int i = 0; i < getN(); i++)
                {
                    var aresta = getAresta(u, i);

                    if (aresta != null && !visitado[i])
                    {
                        int pesoAresta = aresta.getPeso();

                        if (distancia[u] + pesoAresta < distancia[i])
                        {
                            distancia[i] = distancia[u] + pesoAresta;
                            pai[i] = u;
                        }
                    }
                }
            }

            if (pai[destino] != -1 || destino == origem)
            {
                int tamanhoCaminho = 0;
                int atual = destino;
                while (atual != -1)
                {
                    tamanhoCaminho++;
                    atual = pai[atual];
                }

                Fila filaCaminho = new Fila(tamanhoCaminho + 1);

                int[] sequencia = new int[tamanhoCaminho];
                atual = destino;
                for (int i = tamanhoCaminho - 1; i >= 0; i--)
                {
                    sequencia[i] = atual;
                    atual = pai[atual];
                }

                for (int i = 0; i < tamanhoCaminho; i++)
                {
                    filaCaminho.enfileirar(sequencia[i]);
                }

                int noAnterior = filaCaminho.desenfileirar();

                getVertice(noAnterior).setCor(Color.Chartreuse);
                this.Refresh();
                Thread.Sleep(300);

                while (!filaCaminho.vazia())
                {
                    int noAtual = filaCaminho.desenfileirar();

                    var aresta = getAresta(noAnterior, noAtual);
                    if (aresta != null)
                    {
                        aresta.setCor(Color.LightGreen);
                        this.Refresh();
                        Thread.Sleep(300);
                    }

                    getVertice(noAtual).setCor(Color.Chartreuse);
                    this.Refresh();
                    Thread.Sleep(300);

                    noAnterior = noAtual;
                }
            }
        }

        public void NumeroCromatico()
        {
            int[] corVertice = new int[getN()];
            for (int i = 0; i < getN(); i++)
            {
                corVertice[i] = -1;
            }

            bool[] disponivel = new bool[getN()];

            Color[] paletaCores = new Color[]
            {
                Color.Chartreuse, Color.LightBlue, Color.Orange, Color.Pink,
                Color.Yellow, Color.Orchid, Color.MediumTurquoise, Color.Tomato,
                Color.Aquamarine, Color.SandyBrown, Color.LightCoral, Color.Violet
            };

            corVertice[0] = 0;

            getVertice(0).setCor(paletaCores[0 % paletaCores.Length]);
            this.Refresh();
            Thread.Sleep(300);

            for (int u = 1; u < getN(); u++)
            {
                for (int c = 0; c < getN(); c++)
                {
                    disponivel[c] = true;
                }

                for (int i = 0; i < getN(); i++)
                {
                    if (getAresta(u, i) != null || getAresta(i, u) != null)
                    {
                        if (corVertice[i] != -1)
                        {
                            disponivel[corVertice[i]] = false;
                        }
                    }
                }

                int corEscolhida;
                for (corEscolhida = 0; corEscolhida < getN(); corEscolhida++)
                {
                    if (disponivel[corEscolhida])
                    {
                        break;
                    }
                }

                corVertice[u] = corEscolhida;

                getVertice(u).setCor(paletaCores[corEscolhida % paletaCores.Length]);
                this.Refresh();
                Thread.Sleep(300);
            }

            int maxCor = -1;
            for (int i = 0; i < getN(); i++)
            {
                if (corVertice[i] > maxCor)
                {
                    maxCor = corVertice[i];
                }
            }
            int numeroCromatico = maxCor + 1;

            MessageBox.Show($"O número cromático estimado para este grafo é: {numeroCromatico}",
                            "Resultado da Coloração", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void CompletarGrafo()
        {
            int peso = 1;
            for (int i = 0; i < getN(); i++)
            {
                for (int j = 0; j < getN(); j++)
                {

                    if (getAresta(i, j) == null && i != j)
                    {
                        if (getPesosAleatorios())
                        {

                            if (getPesosAleatorios())
                                peso = (int)(randNum.Next(1, 100));

                        }
                        setAresta(i, j, peso);

                    }

                }
            }
        }

        public bool IsEuleriano()
        {
            for (int i = 0; i < this.getN(); i++)
            {
                if ((this.grau(i) % 2) != 0)
                {
                    return false;
                }
            }
            return true;
        }

        public bool IsUnicursal()
        {
            int cont = 0;

            for (int i = 0; i < this.getN(); i++)
            {
                if ((this.grau(i) % 2) != 0)
                {
                    cont++;
                }
            }
            return (cont == 2);
        }

        public bool IsArvore(int v)
        {
            Fila f = new Fila(getN());
            visitado = new bool[getN()];
            visitado[v] = true;
            int visitados = 0;
            f.enfileirar(v);

            if (getN() == 1 && getA() == 0)
                return true;

            if (getA() != getN() - 1)
                return false;

            while (!f.vazia())
            {
                v = f.desenfileirar();
                visitados++;

                for (int i = 0; i < getN(); i++)
                {
                    if (getAresta(v, i) != null && !visitado[i])
                    {
                        visitado[i] = true;
                        f.enfileirar(i);
                    }
                }
            }
            return visitados == getN();
        }
        public void Largura(int v)
        {
            List<string> ordemVisita = new List<string>();
            Fila f = new Fila(getN());
            visitado = new bool[getN()];
            visitado[v] = true; // marca V como visitado
            f.enfileirar(v);
            while (!f.vazia())
            {
                getVertice(v).setCor(Color.Red);
                v = f.desenfileirar(); // retira o próximo vértice da fila
                ordemVisita.Add(getVertice(v).getRotulo());

                for (int i = 0; i < getN(); i++)
                {
                    // se I é adjacente a V e I ainda não foi visitado
                    if (getAresta(v, i) != null && !visitado[i])
                    {
                        visitado[i] = true; // marca i como visitado

                        getVertice(i).setCor(Color.Chartreuse);
                        getAresta(v, i).setCor(Color.LightGreen);
                        Thread.Sleep(300);
                        f.enfileirar(i); // enfileira i
                    }
                }
            }

            string caminho = string.Join(" -> ", ordemVisita.ToArray());
            MessageBox.Show("Ordem da exploração por níveis:\n" + caminho);
        }

        public String ParesOrdenados()
        {
            string respota = "E={ ";

            for (int i = 0; i < this.getN(); i++)
            {
                for (int j = 0; j < this.getN(); j++)
                {
                    if (getAresta(i, j) != null)
                    {

                        respota += $"[{i},{j}],";

                    }
                }
            }
            respota = respota.Substring(0, respota.Length - 1);
            respota += " }";
            return respota;

            // getAresta(vi, vj) == null => aresta não existe
            // getVertice(v) => object "Vertice"
            //getVertice(0).setCor(Color.Red);
            //getVertice(0).setRotulo("BH");
            //getAresta(0, 1).setPeso(5);
        }
        public void Profundidade(int v)
        {
            visitado = new bool[getN()];

            List<string> caminho = new List<string>();

            DFS_Recursiva(v, caminho);

            string resultado = string.Join(" -> ", caminho.ToArray());
            System.Windows.Forms.MessageBox.Show("Caminho percorrido: " + resultado);
        }

        private void DFS_Recursiva(int v, List<string> caminho)
        {
            visitado[v] = true;
            caminho.Add(getVertice(v).getRotulo());


            getVertice(v).setCor(Color.Chartreuse);
            for (int i = 0; i < getN(); i++)
            {
                if (getAresta(v, i) != null && !visitado[i])
                {
                    getAresta(v, i).setCor(Color.LightGreen);
                    Thread.Sleep(300);
                    DFS_Recursiva(i, caminho);
                }
            }
        }

        public void LimparCores()
        {
            for (int i = 0; i < getN(); i++)
            {
                getVertice(i).setCor(Color.DarkViolet);

                for (int j = 0; j < getN(); j++)
                {
                    if (getAresta(i, j) != null)
                        getAresta(i, j).setCor(Color.DeepPink);
                }
            }
            Refresh();
        }
    }
}
