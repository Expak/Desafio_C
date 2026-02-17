using Models;
using Repository;
using System.Linq.Expressions;
using System.Text;

namespace Services
{
    public class CalculoFrete
    {
        private PacoteRepository pacoteRepository;

        public CalculoFrete(PacoteRepository pacoteRepository)
        {
            this.pacoteRepository = pacoteRepository;
        }

        public void CadastraPacote(int id,int tipoService, decimal peso)
        {
            var pacote = new Pacote()
            {
                ID = id,
                TipoServico = tipoService,
                Peso = peso,
                Status = 1,
                ValorFrete = Frete(tipoService, peso)
            };

            pacoteRepository.AdicionarPacotes(pacote);

        }

        public decimal Frete(int tipoService, decimal peso)
        {

            decimal valor;
            if (peso > 30 & tipoService == 2)
            {
                throw new ArgumentException("Peso execede o maximo do modelo Express");
            }

            if (tipoService == 1)
            {
                valor = 10 + 2 * peso;
            }
            else
            {
                valor = 25 + 5 * peso;
            }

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

            decimal totalFrete = 0;

            foreach (var pacote in pacotes)
            {

                var linha = $"Identificação Pacote: {pacote.ID}; Valor Frete: R$ {pacote.ValorFrete}; Status: {pacoteRepository.statusReal(pacote.Status)} ";

                builder.AppendLine(linha);

                totalFrete = totalFrete + pacote.ValorFrete;

            }

            builder.AppendLine("Total Frente: R$" + totalFrete);

            return builder.ToString();

        }

    }
}
