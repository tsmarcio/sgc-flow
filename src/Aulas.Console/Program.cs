using System.Globalization;
using Aulas;

if (args.Contains("--self-test"))
{
    Autoteste.Executar();
    return;
}

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-BR");
var repositorio = new Repositorio(Path.Combine("dados", "cadastros.json"));
Banco banco;
try { banco = repositorio.Carregar(); }
catch (Exception e) { Console.Error.WriteLine($"Não foi possível carregar os dados: {e.Message}"); return; }
var servico = new Servico(banco);

while (true)
{
    Console.WriteLine("""
        
        === LABORATÓRIO C# E SQL SERVER ===
        1. Cadastrar cliente       2. Listar clientes
        3. Editar cliente          4. Excluir cliente
        5. Cadastrar funcionário   6. Listar funcionários
        7. Editar funcionário      8. Excluir funcionário
        9. Exportar funcionários  10. Buscar cliente por documento
        === SISTEMA DE GERENCIAMENTO DE CONTRATOS (SGC) ===
        11. Criar minuta          12. Listar contratos
        13. Editar minuta         14. Fechar contrato
        15. Cancelar contrato     16. Adicionar nota e lembrete
        17. Relatório por gerente 18. Contratos vencidos
        19. Consultar lembretes   20. Consultar detalhes do contrato
        21. Exportar contrato e demonstrativo de parcelas
        0. Sair
        """);
    try
    {
        var opcao = Ler("Opção");
        switch (opcao)
        {
            case "0": return;
            case "1": servico.SalvarCliente(LerCliente(0)); Salvar(); break;
            case "2": ListarClientes(); break;
            case "3":
                var cliente = servico.ClientePorId(Inteiro("ID do cliente"));
                servico.SalvarCliente(LerCliente(cliente.Id)); Salvar(); break;
            case "4": servico.ExcluirCliente(Inteiro("ID do cliente")); Salvar(); break;
            case "5": servico.SalvarFuncionario(LerFuncionario(0)); Salvar(); break;
            case "6": ListarFuncionarios(); break;
            case "7":
                var funcionario = servico.FuncionarioPorId(Inteiro("ID do funcionário"));
                servico.SalvarFuncionario(LerFuncionario(funcionario.Id)); Salvar(); break;
            case "8": servico.ExcluirFuncionario(Inteiro("ID do funcionário")); Salvar(); break;
            case "9":
                repositorio.ExportarFuncionarios(banco, Path.Combine("dados", "funcionarios.json"));
                Console.WriteLine("Exportado: dados/funcionarios.json"); break;
            case "10":
                var encontrado = servico.BuscarDocumento(Ler("CPF/CNPJ"));
                Console.WriteLine(encontrado is null ? "Cliente não localizado." : $"#{encontrado.Id} | {encontrado.Nome} | {encontrado.Email}");
                break;
            case "11": servico.SalvarMinuta(LerContrato(0)); Salvar(); break;
            case "12": ListarContratos(banco.Contratos); break;
            case "13":
                var anterior = servico.ContratoPorId(Inteiro("ID do contrato"));
                if (anterior.Status != StatusContrato.Minuta) throw new InvalidOperationException("Somente minutas podem ser editadas.");
                servico.SalvarMinuta(LerContrato(anterior.Id)); Salvar(); break;
            case "14": servico.Fechar(Inteiro("Contrato"), Inteiro("Gerente (ID simulado)")); Salvar(); break;
            case "15": servico.Cancelar(Inteiro("Contrato"), Inteiro("Gerente (ID simulado)"), Ler("Motivo")); Salvar(); break;
            case "16":
                int contratoId = Inteiro("Contrato"), gerenteId = Inteiro("Gerente (ID simulado)");
                string nota = Ler("Nota"), lembrete = Ler("Lembrete (dd/MM/yyyy HH:mm ou vazio)");
                servico.AdicionarNota(contratoId, gerenteId, nota, string.IsNullOrWhiteSpace(lembrete) ? null :
                    DateTime.ParseExact(lembrete, "dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture));
                Salvar(); break;
            case "17": ListarContratos(servico.RelatorioGerente(Inteiro("Gerente"))); break;
            case "18": ListarContratos(servico.Vencidos(DateOnly.FromDateTime(DateTime.Today))); break;
            case "19":
                foreach (var (c,n) in servico.Lembretes(DateTime.Now))
                    Console.WriteLine($"Contrato #{c.Id} | {n.LembreteEm:dd/MM/yyyy HH:mm} | {n.Texto}");
                break;
            case "20":
                var detalhes = servico.ContratoPorId(Inteiro("Contrato"));
                Console.WriteLine(Documento(detalhes));
                foreach (var n in detalhes.Notas) Console.WriteLine($"Nota: {n.Texto} | {n.CriadaEm:g} | Lembrete: {n.LembreteEm:g}");
                break;
            case "21": Exportar(servico.ContratoPorId(Inteiro("Contrato"))); break;
            default: Console.WriteLine("Opção inválida."); break;
        }
    }
    catch (EndOfStreamException) { return; }
    catch (Exception e) when (e is InvalidOperationException or FormatException or IOException or ArgumentException or OverflowException or UnauthorizedAccessException)
    {
        Console.WriteLine($"Erro: {e.Message}");
    }
}

string Ler(string rotulo)
{
    Console.Write(rotulo + ": ");
    return (Console.ReadLine() ?? throw new EndOfStreamException()).Trim();
}
int Inteiro(string rotulo) => int.Parse(Ler(rotulo), CultureInfo.CurrentCulture);
decimal Dinheiro(string rotulo) => decimal.Parse(Ler(rotulo), CultureInfo.CurrentCulture);
bool Sim(string rotulo) => Ler(rotulo + " (s/n)").Equals("s", StringComparison.OrdinalIgnoreCase);
void Salvar()
{
    repositorio.Salvar(banco);
    Console.WriteLine("Operação concluída.");
}
Cliente LerCliente(int id) => new()
{
    Id = id, Tipo = (TipoCliente)Inteiro("Tipo (1 PF, 2 PJ)"), Documento = Ler("CPF/CNPJ"),
    Nome = Ler("Nome/razão social"), Email = Ler("E-mail"), Telefone = Ler("Telefone"),
    Endereco = Ler("Endereço"), Contato = Ler("Contato (se PJ)"), Potencial = Sim("Cliente potencial")
};
Funcionario LerFuncionario(int id) => new() { Id = id, Nome = Ler("Nome"), Cargo = Ler("Cargo") };
void ListarClientes()
{
    foreach (var c in banco.Clientes) Console.WriteLine($"#{c.Id} | {c.Nome} | {c.Email} | {c.Tipo} | Potencial: {c.Potencial}");
}
void ListarFuncionarios()
{
    foreach (var f in banco.Funcionarios) Console.WriteLine($"#{f.Id} | {f.Nome} | {f.Cargo}");
}
Contrato LerContrato(int id)
{
    ListarClientes(); ListarFuncionarios();
    var c = new Contrato
    {
        Id = id, ClienteId = Inteiro("Cliente (ID)"), GerenteId = Inteiro("Gerente (ID)"),
        Tipo = (TipoContrato)Inteiro("Tipo (1 Projeto, 2 Manutenção)"),
        Inicio = DateOnly.ParseExact(Ler("Início (dd/MM/yyyy)"), "dd/MM/yyyy", CultureInfo.CurrentCulture),
        DuracaoMeses = Inteiro("Duração em meses"), Valor = Dinheiro("Valor total"), Escopo = Ler("Escopo")
    };
    if (c.Tipo == TipoContrato.Projeto) c.Descricao = Ler("Descrição");
    else if (c.Tipo == TipoContrato.Manutencao)
    {
        c.LocalServico = Ler("Local do serviço");
        int quantidade = Inteiro("Quantidade de equipamentos (1-100)");
        if (quantidade is < 1 or > 100) throw new InvalidOperationException("Quantidade inválida.");
        for (int i = 0; i < quantidade; i++)
            c.Equipamentos.Add(new Equipamento(Ler("Marca"), Ler("Modelo"), Ler("Número de série")));
    }
    return c;
}
void ListarContratos(IEnumerable<Contrato> contratos)
{
    foreach (var c in contratos)
        Console.WriteLine($"#{c.Id} | Cliente {c.ClienteId} | Gerente {c.GerenteId} | {c.Tipo} | {c.Status} | {c.Valor:C} | vence {c.Vencimento:dd/MM/yyyy}");
}
string Documento(Contrato c)
{
    var cliente = servico.ClientePorId(c.ClienteId);
    var gerente = servico.FuncionarioPorId(c.GerenteId);
    return $"""
        SGC - DEMONSTRAÇÃO ACADÊMICA
        Contrato #{c.Id} | {c.Status} | {c.Tipo}
        Cliente: {cliente.Nome}
        Gerente: {gerente.Nome}
        Início: {c.Inicio:dd/MM/yyyy} | Vencimento: {c.Vencimento:dd/MM/yyyy}
        Valor: {c.Valor:C} | Duração: {c.DuracaoMeses} meses
        Escopo: {c.Escopo}
        Descrição: {c.Descricao}
        Local: {c.LocalServico}
        Equipamentos: {string.Join("; ", c.Equipamentos.Select(e => $"{e.Marca} {e.Modelo} / {e.NumeroSerie}"))}
        Motivo de cancelamento: {c.MotivoCancelamento}
        """;
}
void Exportar(Contrato c)
{
    if (c.Status != StatusContrato.Fechado) throw new InvalidOperationException("Exporte somente contratos fechados.");
    var pasta = Path.Combine("dados", "exportacoes");
    Directory.CreateDirectory(pasta);
    var documento = Documento(c);
    File.WriteAllText(Path.Combine(pasta, $"contrato-{c.Id}-via1.txt"), documento);
    File.WriteAllText(Path.Combine(pasta, $"contrato-{c.Id}-via2.txt"), documento);
    var parcela = decimal.Round(c.Valor / c.DuracaoMeses, 2, MidpointRounding.ToZero);
    var linhas = new List<string> { "Demonstrativo acadêmico - não é boleto nem documento de cobrança." };
    for (var i = 1; i <= c.DuracaoMeses; i++)
    {
        var valor = i == c.DuracaoMeses ? c.Valor - parcela * (i - 1) : parcela;
        linhas.Add($"{i:000} | {c.Inicio.AddMonths(i):dd/MM/yyyy} | {valor:C}");
    }
    File.WriteAllLines(Path.Combine(pasta, $"contrato-{c.Id}-parcelas.txt"), linhas);
    Console.WriteLine("Duas vias e demonstrativo de parcelas gerados em dados/exportacoes.");
}
