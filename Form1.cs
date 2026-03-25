using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SistemaClinica
{
    public partial class Form1 : Form
    {
        // 1. Lista central de pacientes (Armazena os dados em memória)
        List<Paciente> listaPacientes = new List<Paciente>();

        public Form1()
        {
            InitializeComponent();
            ConfigurarListView();
        }

        // 2. Configura o visual do ListView para o modo "Detalhes"
        private void ConfigurarListView()
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("Nome", 200);
                listView1.Columns.Add("Pulseira", 100);
                listView1.Columns.Add("Dor", 60);
                listView1.Columns.Add("Idade", 60);
            }
        }

        // 3. Método unificado para abrir o cadastro e receber o paciente
        private void button1_Click(object sender, EventArgs e)
        {
            // 'using' garante que a tela de cadastro seja removida da memória após o uso
            using (var telaCadastro = new cadastraPaciente())
            {
                // Abre a tela e aguarda o clique no botão "Salvar" (DialogResult.OK)
                var resultado = telaCadastro.ShowDialog();

                if (resultado == DialogResult.OK && telaCadastro.Novo != null)
                {
                    // Adiciona o paciente retornado pela tela de cadastro
                    listaPacientes.Add(telaCadastro.Novo);

                    // Reordena e atualiza a exibição no ListView
                    AtualizarTabela();
                }
            }
        }

        // 4. Lógica de ordenação e atualização visual (O coração do sistema)
        private void AtualizarTabela()
        {
            listView1.Items.Clear();

            // 1. Separamos os pacientes por prioridade (mantendo a ordem interna de dor/idade)
            var vermelhos = listaPacientes.Where(p => p.CorPulseira == "VERMELHA")
                .OrderByDescending(p => p.NivelDor).ThenByDescending(p => p.Idade).ToList();

            var amarelos = listaPacientes.Where(p => p.CorPulseira == "AMARELA")
                .OrderByDescending(p => p.NivelDor).ThenByDescending(p => p.Idade).ToList();

            var verdes = listaPacientes.Where(p => p.CorPulseira == "VERDE")
                .OrderByDescending(p => p.NivelDor).ThenByDescending(p => p.Idade).ToList();

            // 2. Criamos a lista final de exibição
            List<Paciente> listaExibicao = new List<Paciente>();

            // Vermelhos sempre têm prioridade máxima (emergência)
            listaExibicao.AddRange(vermelhos);

            // 3. Lógica: 2 Amarelos para 1 Verde
            int indexAmarelo = 0;
            int indexVerde = 0;

            while (indexAmarelo < amarelos.Count || indexVerde < verdes.Count)
            {
                // Adiciona até 2 amarelos
                for (int i = 0; i < 2 && indexAmarelo < amarelos.Count; i++)
                {
                    listaExibicao.Add(amarelos[indexAmarelo]);
                    indexAmarelo++;
                }

                // Adiciona 1 verde
                if (indexVerde < verdes.Count)
                {
                    listaExibicao.Add(verdes[indexVerde]);
                    indexVerde++;
                }
            }

            // 4. Preenche o ListView com a nova ordem intercalada
            foreach (var p in listaExibicao)
            {
                ListViewItem item = new ListViewItem(p.Nome);
                item.SubItems.Add(p.CorPulseira);
                item.SubItems.Add(p.NivelDor.ToString());
                item.SubItems.Add(p.Idade.ToString());

                if (p.CorPulseira == "VERMELHA") item.BackColor = Color.LightCoral;
                else if (p.CorPulseira == "AMARELA") item.BackColor = Color.LightYellow;
                else item.BackColor = Color.LightGreen;

                listView1.Items.Add(item);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}