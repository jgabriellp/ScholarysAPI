namespace SchoolAPI.DTOs.Frequencia;

public record FrequenciaAlunoResponseDto(
    int AlunoId,
    string AlunoNome,
    bool Presente,
    string? Observacao,
    bool Justificada
);

public record FrequenciaResponseDto(
    int Id,
    int TurmaId,
    DateOnly Data,
    List<FrequenciaAlunoResponseDto> Alunos
);