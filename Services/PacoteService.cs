using Models;
using Repository;
using System.Linq.Expressions;
using System.Text;

namespace Services
{
    public class PacoteService
    {
        private PacoteRepository pacoteRepository;

        public PacoteService(PacoteRepository pacoteRepository)
        {
            this.pacoteRepository = pacoteRepository;
        }

        public void CadastraPacote(int id, int tipoService, decimal peso)
        {
            var pacote = new Pacote()
            {
                ID = id,
                TipoServico = (TipoService)tipoService,
                Peso = peso,
                Status = (StatusEnum)1,
                ValorFrete = Frete((TipoService)tipoService, peso)
            };

            pacoteRepository.AdicionarPacotes(pacote);

        }

        public decimal Frete(TipoService tipoService, decimal peso)
        {

            var servico = FactoryPacote.Build(tipoService);

            decimal valor = servico.CalcularFrete(peso);

            return valor;
        }
        public void GerenciaStatus(int id, int status)
        {

            /*
                1 - Pedente
                2 - Em trânsito
                3 - Entregue
            */

            pacoteRepository.AtualizaPacotes(id, status);

        }
        public Pacote GerenciaPacote(int id)
        {
            return pacoteRepository.ConsultaUmPacote(id);
        }

        public string GerarRelatorio()
        {
            var pacotes = pacoteRepository.ConsultaPacotes();

            var builder = new StringBuilder();

            foreach (var pacote in pacotes)
            {

                var linha = $"Identificação Pacote: {pacote.ID}; Valor Frete: R$ {pacote.ValorFrete}; Status: {pacote.Status.GetDescription()} ";

                builder.AppendLine(linha);

            }

            builder.AppendLine("Total Frete: R$" + pacoteRepository.CalculaTotalFrete());

            return builder.ToString();

        }

    }
}
