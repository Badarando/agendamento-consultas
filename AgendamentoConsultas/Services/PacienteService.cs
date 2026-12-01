using System.Globalization;
using AgendamentoConsultas.Models;


namespace AgendamentoConsultas.Services
{
    public class PacienteService
    {
        private readonly List<Paciente> _pacientes = new();
        private readonly string _caminhoArquivo;

        public PacienteService(IWebHostEnvironment ambiente)
        {
            _caminhoArquivo = Path.Combine(
                ambiente.ContentRootPath, "pacientes.csv");

            if (!File.Exists(_caminhoArquivo))
            {
                File.WriteAllText(_caminhoArquivo,
                    "IdPaciente;NomeCompleto;Email;Telefone;DataNascimento"
                    + Environment.NewLine);
            }
            CarregarPacientes();
        }
        public void Cadastrar(Paciente paciente)
        {
            string linha = $"{paciente.IdPaciente};" +
                           $"{paciente.NomeCompleto};" +
                           $"{paciente.Email};" +
                           $"{paciente.Telefone};" +
                           $"{paciente.DataNascimento:yyyy-MM-dd}";

            File.AppendAllText(_caminhoArquivo,
                linha + Environment.NewLine);

            _pacientes.Add(paciente);
        }

        public List<Paciente> ListarTodos()
        {
            return _pacientes.ToList();
        }

        private void CarregarPacientes()
        {
            var linhas = File.ReadAllLines(_caminhoArquivo);

            foreach (var linha in linhas.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(linha))
                {
                    continue;
                }

                var dados = linha.Split(';');

                var paciente = new Paciente
                {
                    IdPaciente = Guid.Parse(dados[0]),
                    NomeCompleto = dados[1],
                    Email = dados[2],
                    Telefone = dados[3],

                    DataNascimento = string.IsNullOrWhiteSpace(dados[4])
                        ? null
                        : DateOnly.ParseExact(dados[4],
                            "yyyy-MM-dd", CultureInfo.InvariantCulture)
                };

                _pacientes.Add(paciente);
            }
        }
    }
}
