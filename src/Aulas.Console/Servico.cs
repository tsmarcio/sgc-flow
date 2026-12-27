using System.Net.Mail;

namespace Aulas;

public sealed class Servico(Banco banco)
{
    public Banco Dados { get; } = banco;

    private static void Exigir(bool condicao, string mensagem)
    {
        if (!condicao) throw new InvalidOperationException(mensagem);
    }

    public Cliente ClientePorId(int id) =>
        Dados.Clientes.SingleOrDefault(c => c.Id == id)
        ?? throw new InvalidOperationException("Cliente não encontrado.");

    public Funcionario FuncionarioPorId(int id) =>
        Dados.Funcionarios.SingleOrDefault(f => f.Id == id)
        ?? throw new InvalidOperationException("Funcionário não encontrado.");

    public Contrato ContratoPorId(int id) =>
        Dados.Contratos.SingleOrDefault(c => c.Id == id)
        ?? throw new InvalidOperationException("Contrato não encontrado.");

    public Cliente? BuscarDocumento(string documento) =>
        Dados.Clientes.SingleOrDefault(c => c.Documento == NormalizarDocumento(documento));

    private static string NormalizarDocumento(string documento) =>
        new(documento.Where(c => c is >= '0' and <= '9').ToArray());

    public void SalvarCliente(Cliente cliente)
    {
        cliente.Documento = NormalizarDocumento(cliente.Documento);
        Exigir(Enum.IsDefined(cliente.Tipo), "Tipo de cliente inválido.");
        Exigir(cliente.Documento.Length == (cliente.Tipo == TipoCliente.PessoaFisica ? 11 : 14),
            "Informe 11 dígitos para CPF ou 14 para CNPJ.");
        Exigir(!string.IsNullOrWhiteSpace(cliente.Nome), "Nome/razão social é obrigatório.");
        Exigir(cliente.Email.Length == 0 || (MailAddress.TryCreate(cliente.Email, out var email) &&
            email.Address == cliente.Email), "E-mail inválido.");
        Exigir(!Dados.Clientes.Any(c => c.Documento == cliente.Documento && c.Id != cliente.Id),
            "Documento já cadastrado.");
        if (cliente.Id == 0)
        {
            cliente.Id = Dados.ProximoClienteId++;
            Dados.Clientes.Add(cliente);
        }
        else
        {
            var anterior = ClientePorId(cliente.Id);
            Dados.Clientes[Dados.Clientes.IndexOf(anterior)] = cliente;
        }
    }

    public void ExcluirCliente(int id)
    {
        Exigir(!Dados.Contratos.Any(c => c.ClienteId == id), "Cliente vinculado a contrato.");
        Dados.Clientes.Remove(ClientePorId(id));
    }

    public void SalvarFuncionario(Funcionario funcionario)
    {
        Exigir(!string.IsNullOrWhiteSpace(funcionario.Nome), "Nome obrigatório.");
        Exigir(!string.IsNullOrWhiteSpace(funcionario.Cargo), "Cargo obrigatório.");
        if (funcionario.Id == 0)
        {
            funcionario.Id = Dados.ProximoFuncionarioId++;
            Dados.Funcionarios.Add(funcionario);
        }
        else
        {
            var anterior = FuncionarioPorId(funcionario.Id);
            Dados.Funcionarios[Dados.Funcionarios.IndexOf(anterior)] = funcionario;
        }
    }

    public void ExcluirFuncionario(int id)
    {
        Exigir(!Dados.Contratos.Any(c => c.GerenteId == id), "Funcionário vinculado a contrato.");
        Dados.Funcionarios.Remove(FuncionarioPorId(id));
    }

    public void SalvarMinuta(Contrato contrato)
    {
        _ = ClientePorId(contrato.ClienteId);
        _ = FuncionarioPorId(contrato.GerenteId);
        Exigir(Enum.IsDefined(contrato.Tipo), "Tipo de contrato inválido.");
        Exigir(contrato.Status == StatusContrato.Minuta, "Somente minutas podem ser salvas.");
        Exigir(contrato.DuracaoMeses is > 0 and <= 1200 && contrato.Valor > 0, "Duração ou valor inválido.");
        _ = contrato.Vencimento; // rejeita datas cujo vencimento extrapole DateOnly
        Exigir(!string.IsNullOrWhiteSpace(contrato.Escopo), "Escopo obrigatório.");
        if (contrato.Tipo == TipoContrato.Projeto)
        {
            Exigir(!string.IsNullOrWhiteSpace(contrato.Descricao), "Descrição obrigatória.");
            Exigir(contrato.Equipamentos.Count == 0, "Projeto não deve ter equipamentos de manutenção.");
        }
        else
        {
            Exigir(!string.IsNullOrWhiteSpace(contrato.LocalServico), "Local de manutenção obrigatório.");
            Exigir(contrato.Equipamentos.Count > 0 && contrato.Equipamentos.All(e =>
                !string.IsNullOrWhiteSpace(e.Marca) && !string.IsNullOrWhiteSpace(e.Modelo) &&
                !string.IsNullOrWhiteSpace(e.NumeroSerie)), "Informe ao menos um equipamento completo.");
        }
        if (contrato.Id == 0)
        {
            contrato.Id = Dados.ProximoContratoId++;
            Dados.Contratos.Add(contrato);
        }
        else
        {
            var anterior = ContratoPorId(contrato.Id);
            Exigir(anterior.Status == StatusContrato.Minuta, "Contrato fechado/cancelado não pode ser editado.");
            contrato.Notas = [.. anterior.Notas];
            Dados.Contratos[Dados.Contratos.IndexOf(anterior)] = contrato;
        }
    }

    // O gerente selecionado é uma simulação de papel; não é autenticação.
    public void Fechar(int id, int gerenteId)
    {
        var contrato = ContratoPorId(id);
        Exigir(contrato.GerenteId == gerenteId, "Somente o gerente vinculado pode fechar.");
        Exigir(contrato.Status == StatusContrato.Minuta, "Somente minutas podem ser fechadas.");
        contrato.Status = StatusContrato.Fechado;
    }

    public void Cancelar(int id, int gerenteId, string motivo)
    {
        var contrato = ContratoPorId(id);
        Exigir(contrato.GerenteId == gerenteId, "Gerente não vinculado.");
        Exigir(contrato.Status != StatusContrato.Cancelado, "Contrato já cancelado.");
        Exigir(!string.IsNullOrWhiteSpace(motivo), "Motivo obrigatório.");
        contrato.Status = StatusContrato.Cancelado;
        contrato.MotivoCancelamento = motivo;
    }

    public void AdicionarNota(int id, int gerenteId, string texto, DateTime? lembrete)
    {
        var contrato = ContratoPorId(id);
        Exigir(contrato.GerenteId == gerenteId, "Gerente não vinculado.");
        Exigir(!string.IsNullOrWhiteSpace(texto), "Nota obrigatória.");
        contrato.Notas.Add(new Nota(texto, DateTime.Now, lembrete));
    }

    public IEnumerable<Contrato> RelatorioGerente(int gerenteId)
    {
        _ = FuncionarioPorId(gerenteId);
        return Dados.Contratos.Where(c => c.GerenteId == gerenteId).OrderBy(c => c.Vencimento);
    }

    public IEnumerable<Contrato> Vencidos(DateOnly hoje) =>
        Dados.Contratos.Where(c => c.Status == StatusContrato.Fechado && c.Vencimento < hoje);

    public IEnumerable<(Contrato Contrato, Nota Nota)> Lembretes(DateTime agora) =>
        Dados.Contratos.Where(c => c.Status != StatusContrato.Cancelado)
            .SelectMany(c => c.Notas.Where(n => n.LembreteEm.HasValue && n.LembreteEm.Value <= agora)
            .Select(n => (c, n)));
}
