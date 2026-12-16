using SchoolAPI.Models.Enum;

namespace SchoolAPI.Models;

public class DiaLetivo
{
    public int Id { get; set; }
    public DateOnly Data { get; set; }
    public SegmentoEnum Segmento { get; set; }

    // Dia de recuperação: aceita chamada e relato, mas não conta como dia letivo,
    // não gera falta e não entra no percentual de frequência.
    public bool Recuperacao { get; set; }

    public int AnoLetivoId { get; set; }
    public AnoLetivo AnoLetivo { get; set; } = null!;

    public ICollection<RelatoAula> Relatos { get; set; } = [];
}
