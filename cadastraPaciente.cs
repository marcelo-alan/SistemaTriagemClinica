using System;
using System.Windows.Forms;

namespace SistemaClinica
{
    public partial class cadastraPaciente : Form
    {
        // Propriedade para o Form1 ler o paciente criado (Mantenha com P maiúsculo se a classe for Paciente)
        public Paciente Novo { get; private set; }

        public cadastraPaciente()
        {
            InitializeComponent();
        }

        private void bntCadastrar_Click(object sender, EventArgs e)
        {
            // 1. Validação do Nome: Impede cadastro vazio
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Por favor, preencha o nome do paciente!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Conversão Segura (TryParse):
            // Se o campo estiver vazio ou tiver letras, o programa assume 0 em vez de dar erro (Crash)
            int.TryParse(txtIdade.Text, out int idade);
            int.TryParse(txtDor.Text, out int dor);

            // 3. Sua lógica de triagem automática (Regra de Negócio)
            string pulseira;
            if (dor >= 9 || idade >= 80) pulseira = "VERMELHA";
            else if (dor >= 5) pulseira = "AMARELA";
            else pulseira = "VERDE";

            // 4. Criação do Objeto
            Novo = new Paciente
            {
                Nome = txtNome.Text,
                Idade = idade,
                NivelDor = dor,
                CorPulseira = pulseira
            };

            // 5. Finalização: Informa sucesso e fecha
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}