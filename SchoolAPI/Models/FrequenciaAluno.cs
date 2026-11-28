namespace SchoolAPI.Models;

public class FrequenciaAluno
{
    public int Id { get; set; }
    public bool Presente { get; set; }
    public string? Observacao { get; set; }

    // Falta justificada: continua registrada como ausência (Presente = false),
    // mas não conta como falta e vale como presença no percentual de frequência.
    public bool Justificada { get; set; }

    // FKs
    public int FrequenciaId { get; set; }
    public Frequencia Frequencia { get; set; } = null!;

    public int AlunoId { get; set; }
    public Aluno Aluno { get; set; } = null!;
}