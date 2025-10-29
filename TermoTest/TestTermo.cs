using Microsoft.VisualStudio.TestTools.UnitTesting;
using TermoLib;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace TermoTest
{
    [TestClass]
    public sealed class TestTermo
    {
        [TestMethod]
        public async Task TestCarregarPalavrasOnline()
        {
            Termo termo = new Termo();
            string url = "https://www.ime.usp.br/~pf/dicios/br-utf8.txt";
            await termo.CarregaPalavrasOnlineAsync(url);
            Assert.IsTrue(termo.palavras.Count > 0, "A lista de palavras carregada da internet não deveria estar vazia.");
            Assert.IsTrue(termo.palavras.All(p => p.Length == 5), "Nem todas as palavras carregadas têm 5 letras.");
            Console.WriteLine($"✅ Sucesso! Carregadas {termo.palavras.Count} palavras de 5 letras da URL.");
            Console.WriteLine("Nova palavra sorteada: " + termo.palavraSorteada);
        }

        [TestMethod]
        public void TestJogo()
        {
            Termo termo = new Termo();
            termo.palavraSorteada = "RAPAZ";
        }
    }
}