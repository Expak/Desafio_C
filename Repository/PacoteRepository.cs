using Models;
using System.Linq;
using System.Net.NetworkInformation;

namespace Repository
{
    public class PacoteRepository
    {
        private List<Pacote> pacotes;

        public PacoteRepository()
        {
            pacotes = new List<Pacote>();
        }

        public void AdicionarPacotes(Pacote pacote)
        {
            pacotes.Add(pacote);
        }

        public void AtualizaPacotes(int id, int status)
        {
            var pacote = pacotes.FirstOrDefault(p => p.ID == id);

            if (pacote == null)
                throw new Exception("Pacote não encontrado.");

            if (pacote.Status < (StatusEnum)status)
                pacote.Status = (StatusEnum)status;
        }
        public List<Pacote> ConsultaPacotes()
        {
            return pacotes;
        }

        public Pacote ConsultaUmPacote(int id)
        {
            var pacote = pacotes.FirstOrDefault(p => p.ID == id);

            if (pacote == null)
                throw new Exception("Pacote não encontrado.");
            else
                return pacote;
        }
        public int QuantidadePacotes()
        {
            return pacotes.Count;
        }
        public string StatusReal(int status)
        {
            switch (status)
            {
                case 1:
                    return "Pedente";
                case 2:
                    return "Em trânsito";
                case 3:
                    return "Entregue";
                default:
                    return "Opção inválida!";
            }
        }

        public decimal CalculaTotalFrete()
        {
            return pacotes.Sum(p => p.ValorFrete);
        }

    }
}
