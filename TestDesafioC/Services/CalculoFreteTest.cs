using Repository;
using Services;
using System.Security.Principal;
using Models;

namespace TestDesafioC
{
    [TestFixture]
    public class CalculoFreteTest
    {
        private PacoteService calculoFrete;
        private PacoteRepository pacoteRepository;
        private Pacote pacote;

        [SetUp]
        public void Setup()
        {

            pacoteRepository = new PacoteRepository();
            pacote = new Pacote();
            calculoFrete = new PacoteService(pacoteRepository);
        }

        [Test]
        public void DeveCadastrarUmPacoteComSucesso()
        {
            calculoFrete.CadastraPacote(1, 1, 20);
            var quantidadePacotes = pacoteRepository.QuantidadePacotes();
            var quantidadeEsperada = 1;

            Assert.That(quantidadeEsperada, Is.EqualTo(quantidadePacotes));
        }
        [Test]
        public void DeveDarErroParaCadastrarPacoteComExpressPesoAlto()
        {
            Assert.Throws<ArgumentException>(() => calculoFrete.CadastraPacote(1, 2, 50));
        }
        [Test]
        public void DeveAlterarStatusPacotes()
        {
            calculoFrete.CadastraPacote(2, 1, 20);
            calculoFrete.GerenciaStatus(2, 2);
            var statusPacote = ((int)calculoFrete.GerenciaPacote(2).Status);
            var statusEsperada = 2;

            Assert.That(statusEsperada, Is.EqualTo(statusPacote));
        }
        [Test]

        public void DeveTestarRelatorioTotal()
        {
            calculoFrete.CadastraPacote(1, 1, 20);
            calculoFrete.CadastraPacote(2, 2, 30);

            var testeRelatorioTotal = calculoFrete.GerarRelatorio();

            Assert.Pass();

        }
    }
}
