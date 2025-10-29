using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TermoLib
{
    public class Placar
    {
        private const string ARQUIVO_PLACAR = "placar.json";

        public int JogosJogados { get; set; }
        public int Vitorias { get; set; }
        public Dictionary<int, int> DistribuicaoTentativas { get; set; }

        public int Derrotas
        {
            get { return JogosJogados - Vitorias; }
        }

        // --- MUDANÇA 1: O CONSTRUTOR ---
        // Este construtor agora é mais "burro".
        // Ele SÓ inicializa os valores padrão.
        // Ele NÃO chama Carregar(). O JsonSerializer vai usar este construtor.
        public Placar()
        {
            DistribuicaoTentativas = new Dictionary<int, int>();
            for (int i = 1; i <= 6; i++)
            {
                DistribuicaoTentativas.Add(i, 0);
            }
        }

        // --- MUDANÇA 2: MÉTODO "FACTORY" ESTÁTICO ---
        // O Termo.cs vai chamar ESTE método em vez de "new Placar()"
        public static Placar CriarECarregar()
        {
            // 1. Cria um placar novo com valores padrão
            Placar novoPlacar = new Placar();

            // 2. Tenta carregar os dados salvos por cima
            novoPlacar.Carregar();

            // 3. Retorna o placar (novo ou carregado)
            return novoPlacar;
        }

        // O método Carregar agora é seguro, pois não está no construtor
        public void Carregar()
        {
            if (File.Exists(ARQUIVO_PLACAR))
            {
                try
                {
                    string json = File.ReadAllText(ARQUIVO_PLACAR);

                    // Esta linha NÃO causa mais um loop!
                    var placarCarregado = JsonSerializer.Deserialize<Placar>(json);

                    if (placarCarregado != null)
                    {
                        this.JogosJogados = placarCarregado.JogosJogados;
                        this.Vitorias = placarCarregado.Vitorias;
                        this.DistribuicaoTentativas = placarCarregado.DistribuicaoTentativas;
                    }
                }
                catch (Exception)
                {
                    // Se o arquivo estiver corrompido, começa um novo.
                }
            }
        }

        // O resto dos seus métodos (Salvar, RegistrarVitoria, etc.)
        // continuam exatamente iguais.

        public void Salvar()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(ARQUIVO_PLACAR, json);
        }

        public void RegistrarVitoria(int tentativa)
        {
            JogosJogados++;
            Vitorias++;
            if (DistribuicaoTentativas.ContainsKey(tentativa))
            {
                DistribuicaoTentativas[tentativa]++;
            }
            Salvar();
        }

        public void RegistrarDerrota()
        {
            JogosJogados++;
            Salvar();
        }

        public string GerarTextoPlacar()
        {
            double pctVitorias = (JogosJogados > 0) ? (double)Vitorias / JogosJogados * 100 : 0;
            string saida = $"Jogos Jogados: {JogosJogados}\n";
            saida += $"Vitórias: {Vitorias} ({pctVitorias:F1}%)\n";
            saida += $"Derrotas: {Derrotas}\n\n";
            saida += "DISTRIBUIÇÃO DE TENTATIVAS:\n";
            for (int i = 1; i <= 6; i++)
            {
                saida += $" {i}ª Tentativa: {DistribuicaoTentativas[i]}\n";
            }
            return saida;
        }
    }
}