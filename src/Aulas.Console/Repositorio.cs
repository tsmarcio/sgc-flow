using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aulas;

// A aula utilizava StreamWriter e JsonConvert. Aqui, o JSON é salvo como
// documento único, evitando concatenar objetos e gerar JSON inválido.
public sealed class Repositorio
{
    private readonly string _arquivo;
    private static readonly JsonSerializerOptions Opcoes = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public Repositorio(string arquivo) => _arquivo = Path.GetFullPath(arquivo);

    public Banco Carregar()
    {
        if (!File.Exists(_arquivo)) return new Banco();
        return JsonSerializer.Deserialize<Banco>(File.ReadAllText(_arquivo), Opcoes)
            ?? throw new InvalidDataException("Arquivo de dados vazio ou inválido.");
    }

    public void Salvar(Banco banco)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_arquivo)!);
        var temporario = _arquivo + ".tmp";
        File.WriteAllText(temporario, JsonSerializer.Serialize(banco, Opcoes));
        File.Move(temporario, _arquivo, overwrite: true);
    }

    public void ExportarFuncionarios(Banco banco, string destino)
    {
        var caminho = Path.GetFullPath(destino);
        Directory.CreateDirectory(Path.GetDirectoryName(caminho)!);
        File.WriteAllText(caminho, JsonSerializer.Serialize(banco.Funcionarios, Opcoes));
    }
}
