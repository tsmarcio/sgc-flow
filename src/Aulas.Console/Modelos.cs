namespace Aulas;

public enum TipoCliente { PessoaFisica = 1, PessoaJuridica = 2 }
public enum TipoContrato { Projeto = 1, Manutencao = 2 }
public enum StatusContrato { Minuta, Fechado, Cancelado }

public sealed class Cliente
{
    private string _nome = "";
    private string _email = "";
    public int Id { get; set; }
    public TipoCliente Tipo { get; set; } = TipoCliente.PessoaFisica;
    public string Documento { get; set; } = "";
    public string Nome { get => _nome; set => _nome = value.Trim(); }
    public string Email { get => _email; set => _email = value.Trim(); }
    public string Telefone { get; set; } = "";
    public string Endereco { get; set; } = "";
    public string Contato { get; set; } = "";
    public bool Potencial { get; set; }
}

public sealed class Funcionario
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Cargo { get; set; } = "";
}

public sealed record Equipamento(string Marca, string Modelo, string NumeroSerie);
public sealed record Nota(string Texto, DateTime CriadaEm, DateTime? LembreteEm);

public sealed class Contrato
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int GerenteId { get; set; }
    public TipoContrato Tipo { get; set; }
    public StatusContrato Status { get; set; }
    public DateOnly Inicio { get; set; }
    public int DuracaoMeses { get; set; }
    public decimal Valor { get; set; }
    public string Escopo { get; set; } = "";
    public string Descricao { get; set; } = "";
    public string LocalServico { get; set; } = "";
    public string? MotivoCancelamento { get; set; }
    public List<Equipamento> Equipamentos { get; set; } = [];
    public List<Nota> Notas { get; set; } = [];
    public DateOnly Vencimento => Inicio.AddMonths(DuracaoMeses);
}

public sealed class Banco
{
    public List<Cliente> Clientes { get; set; } = [];
    public List<Funcionario> Funcionarios { get; set; } = [];
    public List<Contrato> Contratos { get; set; } = [];
    public int ProximoClienteId { get; set; } = 1;
    public int ProximoFuncionarioId { get; set; } = 1;
    public int ProximoContratoId { get; set; } = 1;
}
