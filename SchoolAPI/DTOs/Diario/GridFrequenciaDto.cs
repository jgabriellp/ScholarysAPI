namespace SchoolAPI.DTOs.Diario;

public record GridFrequenciaDto(
    IEnumerable<FrequenciaMesDto> Meses,
    int TotalFaltas,           // não inclui as justificadas
    decimal Frequencia,        // justificadas contam como presença
    int TotalJustificadas
);

public record FrequenciaMesDto(
    int Mes,
    string MesNome,
    IDictionary<int, bool?> Dias, // dia -> presente/ausente/null (sem aula); justificada aparece como false
    int TotalFaltas,              // não inclui as justificadas
    IEnumerable<int> DiasJustificados,
    int TotalJustificadas
);