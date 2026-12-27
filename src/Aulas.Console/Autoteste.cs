namespace Aulas;

public static class Autoteste
{
    private static void Check(bool condicao, string mensagem)
    {
        if (!condicao) throw new Exception("FALHA: " + mensagem);
        Console.WriteLine("OK: " + mensagem);
    }

    private static bool Rejeita(Action operacao)
    {
        try { operacao(); return false; }
        catch (InvalidOperationException) { return true; }
    }

    public static void Executar()
    {
        var pasta = Path.Combine(Path.GetTempPath(), "aulas-" + Guid.NewGuid().ToString("N"));
        try
        {
            var repo = new Repositorio(Path.Combine(pasta, "banco.json"));
            var s = new Servico(repo.Carregar());
            var cliente = new Cliente { Nome = "Cliente fictício", Documento = "00000000001", Email = "cliente@example.test" };
            s.SalvarCliente(cliente);
            Check(cliente.Nome == "Cliente fictício", "Getter retorna nome, não e-mail");
            Check(s.BuscarDocumento("000.000.000-01")?.Id == cliente.Id, "Busca normaliza documento");
            Check(Rejeita(() => s.SalvarCliente(new Cliente { Nome = "Duplicado", Documento = cliente.Documento })), "Documento duplicado rejeitado");
            s.SalvarCliente(new Cliente { Id = cliente.Id, Nome = "Editado", Documento = cliente.Documento });
            Check(s.ClientePorId(cliente.Id).Nome == "Editado", "Atualização do cliente");
            var gerente = new Funcionario { Nome = "Gerente fictício", Cargo = "Gerente" };
            s.SalvarFuncionario(gerente);
            var c = new Contrato
            {
                ClienteId = cliente.Id, GerenteId = gerente.Id, Escopo = "Projeto de teste",
                Tipo = TipoContrato.Projeto, Descricao = "Exemplo", Valor = 900,
                Inicio = new DateOnly(2025, 1, 1), DuracaoMeses = 3
            };
            s.SalvarMinuta(c);
            Check(Rejeita(() => s.Fechar(c.Id, gerente.Id + 1)), "Gerente incorreto não fecha");
            s.Fechar(c.Id, gerente.Id);
            Check(c.Status == StatusContrato.Fechado, "Fechamento de minuta");
            Check(Rejeita(() => s.SalvarMinuta(new Contrato
            {
                Id = c.Id, ClienteId = cliente.Id, GerenteId = gerente.Id, Escopo = "Alteração",
                Tipo = TipoContrato.Projeto, Descricao = "Exemplo", Valor = 1,
                Inicio = c.Inicio, DuracaoMeses = 1
            })), "Contrato fechado não pode ser editado");
            Check(Rejeita(() => s.ExcluirCliente(cliente.Id)), "Cliente vinculado protegido");
            s.AdicionarNota(c.Id, gerente.Id, "Testar lembrete", DateTime.Now.AddMinutes(-1));
            Check(s.Lembretes(DateTime.Now).Count() == 1, "Lembrete pendente");
            Check(s.Vencidos(new DateOnly(2025, 4, 2)).Count() == 1, "Contrato vencido");
            repo.Salvar(s.Dados);
            var recarregado = repo.Carregar();
            Check(recarregado.Contratos.Single().Notas.Count == 1 &&
                recarregado.Contratos.Single().Status == StatusContrato.Fechado, "Persistência JSON");
            s.Cancelar(c.Id, gerente.Id, "Teste");
            Check(c.Status == StatusContrato.Cancelado, "Cancelamento com motivo");
            var temporario = new Cliente { Nome = "Excluir", Documento = "00000000002" };
            s.SalvarCliente(temporario);
            s.ExcluirCliente(temporario.Id);
            Check(s.Dados.Clientes.All(x => x.Id != temporario.Id), "Exclusão de cliente sem vínculos");
            repo.ExportarFuncionarios(s.Dados, Path.Combine(pasta, "funcionarios.json"));
            Check(File.Exists(Path.Combine(pasta, "funcionarios.json")), "Exportação JSON");
        }
        finally { if (Directory.Exists(pasta)) Directory.Delete(pasta, true); }
    }
}
