using TermoLib;
using System.Linq;
using System.Drawing;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Termo termo;
        int coluna = 1;
        private bool jogoFinalizado = false;
        public Form1()
        {
            InitializeComponent();
            termo = new Termo();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (jogoFinalizado) return base.ProcessCmdKey(ref msg, keyData);
            Keys key = keyData & Keys.KeyCode;
            if (key >= Keys.A && key <= Keys.Z)
            {
                string nomeBotao = "btn" + key.ToString();
                Button botaoLetra = (Button)Controls.Find(nomeBotao, true).FirstOrDefault();

                if (botaoLetra != null)
                {
                    btnTeclado_Click(botaoLetra, EventArgs.Empty);
                    return true;
                }
            }

            if (key == Keys.Enter)
            {
                Button botaoEnter = (Button)Controls.Find("btnENTER", true).FirstOrDefault();
                if (botaoEnter != null)
                {
                    btnENTER_Click(botaoEnter, EventArgs.Empty);
                    return true;
                }
            }

            if (key == Keys.Back)
            {
                Button botaoBackspace = (Button)Controls.Find("btnBACKSPACE", true).FirstOrDefault();
                if (botaoBackspace != null)
                {
                    btnBACKSPACE_Click(botaoBackspace, EventArgs.Empty);
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnTeclado_Click(object sender, EventArgs e)
        {
            if (jogoFinalizado) return;
            if (coluna > 5) return;
            var button = (Button)sender;
            var linha = termo.palavraAtual;
            var nomeButton = $"btn{linha}{coluna}";
            var buttonTabuleiro = RetornaBotao(nomeButton);

            if (buttonTabuleiro != null)
            {
                buttonTabuleiro.Text = button.Text;
                coluna++;
            }
        }
        private void btnTabuleiro_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            string nomeButton = button.Name;
            int linhaClicada = int.Parse(nomeButton.Substring(3, 1));
            int colunaClicada = int.Parse(nomeButton.Substring(4, 1));

            if (linhaClicada == termo.palavraAtual)
            {
                this.coluna = colunaClicada;
            }
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = "Termo (Carregando palavras...)";
                string url = "https://www.ime.usp.br/~pf/dicios/br-utf8.txt";
                await termo.CarregaPalavrasOnlineAsync(url);
                this.Text = "Termo";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao carregar lista online", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Text = "Termo (Usando lista local)";
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnENTER_Click(object sender, EventArgs e)
        {
            if (jogoFinalizado) return;
            if (coluna <= 5)
            {
                MessageBox.Show("A palavra deve ter 5 letras.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string palavra = "";
            for (int i = 1; i <= 5; i++)
            {
                var nomeBotao = $"btn{termo.palavraAtual}{i}";
                var botao = RetornaBotao(nomeBotao);
                palavra += botao.Text;
            }

            try
            {
                TermoLib.EstadoJogo estadoAtual = termo.ChecaPalavra(palavra);
                AtualizaTabuleiro();
                AtualizaTeclado();
                if (estadoAtual == TermoLib.EstadoJogo.Vitoria)
                {
                    jogoFinalizado = true;
                    MessageBox.Show("Parabéns, você acertou!", "Vitória!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (estadoAtual == TermoLib.EstadoJogo.Derrota)
                {
                    jogoFinalizado = true;
                    MessageBox.Show($"Que pena! A palavra era {termo.palavraSorteada}", "Derrota!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    coluna = 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private Button RetornaBotao(string name)
        {
            var botao = Controls.Find(name, true).FirstOrDefault();
            return (Button)botao;
        }

        private void AtualizaTabuleiro()
        {
            for (int col = 1; col <= 5; col++)
            {
                var letra = termo.tabuleiro[termo.palavraAtual - 2][col - 1];
                var nomeBotao = $"btn{termo.palavraAtual - 1}{col}";
                var botao = RetornaBotao(nomeBotao);
                if (letra.Cor == 'A')
                    botao.BackColor = Color.Yellow;
                else if (letra.Cor == 'V')
                    botao.BackColor = Color.Green;
                else
                    botao.BackColor = Color.Gray;
            }

        }

        private void AtualizaTeclado()
        {
            foreach (var item in termo.teclado)
            {
                char letra = item.Key;
                char cor = item.Value;
                string nomeBotao = "btn" + letra.ToString();
                Button botao = (Button)Controls.Find(nomeBotao, true).FirstOrDefault();
                if (botao != null)
                {
                    if (cor == 'V')
                    {
                        botao.BackColor = Color.Green;
                    }
                    else if (cor == 'A')
                    {
                        botao.BackColor = Color.Yellow;
                    }
                    else if (cor == 'P')
                    {
                        botao.BackColor = Color.Gray;
                    }
                    else if (cor == 'C')
                    {
                        botao.BackColor = SystemColors.ControlLight;
                    }
                }
            }
        }

        private void btnBACKSPACE_Click(object sender, EventArgs e)
        {
            if (jogoFinalizado) return;

            if (coluna <= 1) return;
            coluna--;
            var linha = termo.palavraAtual;
            var nomeButton = $"btn{linha}{coluna}";
            var buttonTabuleiro = RetornaBotao(nomeButton);

            if (buttonTabuleiro != null)
            {
                buttonTabuleiro.Text = "";
            }
        }

        private void LimparTabuleiroUI()
        {
            for (int linha = 1; linha <= 6; linha++)
            {
                for (int col = 1; col <= 5; col++)
                {
                    var nomeBotao = $"btn{linha}{col}";
                    var botao = RetornaBotao(nomeBotao);
                    if (botao != null)
                    {
                        botao.Text = "";
                        botao.BackColor = SystemColors.ControlLight;
                    }
                }
            }
        }
        private void picReiniciar_Click(object sender, EventArgs e)
        {
            termo.ReiniciarJogo();
            LimparTabuleiroUI();
            AtualizaTeclado();
            coluna = 1;
            jogoFinalizado = false;
        }

        private void picPlacar_Click(object sender, EventArgs e)
        {
            string estatisticas = termo.placar.GerarTextoPlacar();
            MessageBox.Show(estatisticas, "Seu Placar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}