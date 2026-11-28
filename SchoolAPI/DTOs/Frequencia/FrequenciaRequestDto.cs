namespace SchoolAPI.DTOs.Frequencia;

// Justificada é opcional: se não for enviada, mantém o valor já salvo (para não apagar
// uma justificativa feita pela coordenação quando o professor reenviar a chamada).
public record FrequenciaAlunoItemDto(int AlunoId, bool Presente, string? Observacao = null, bool? Justificada = null);

public record JustificarFaltaRequestDto(
    int TurmaId,
    DateOnly Data,
    int AlunoId,
    bool Justificada,
    string? Observacao = null
);

public record FrequenciaRequestDto(
    int TurmaId,
    int AnoLetivoId,
    DateOnly Data,
    List<FrequenciaAlunoItemDto> Alunos
);