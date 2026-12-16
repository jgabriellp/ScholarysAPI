using SchoolAPI.DTOs.Frequencia;
using SchoolAPI.Models;
using SchoolAPI.Repositories.Interfaces;

namespace SchoolAPI.Services;

public class FrequenciaService
{
    private readonly IFrequenciaRepository _repository;
    private readonly IDiaLetivoRepository _diaLetivoRepository;

    public FrequenciaService(IFrequenciaRepository repository, IDiaLetivoRepository diaLetivoRepository)
    {
        _repository = repository;
        _diaLetivoRepository = diaLetivoRepository;
    }

    public async Task<IEnumerable<FrequenciaResponseDto>> GetByTurmaAsync(int turmaId, int anoLetivoId)
    {
        var frequencias = await _repository.GetByTurmaAsync(turmaId, anoLetivoId);
        return frequencias.Select(Map);
    }

    public async Task<FrequenciaResponseDto?> GetByTurmaEDataAsync(int turmaId, DateOnly data)
    {
        var frequencia = await _repository.GetByTurmaEDataAsync(turmaId, data);
        if (frequencia == null) return null;
        return Map(frequencia);
    }

    public async Task<FrequenciaResponseDto?> GetByIdAsync(int id)
    {
        var frequencia = await _repository.GetByIdAsync(id);
        if (frequencia == null) return null;
        return Map(frequencia);
    }

    public async Task<FrequenciaResponseDto> LancarAsync(FrequenciaRequestDto dto)
    {
        // Se já existe frequência para essa turma/data, atualiza
        var existente = await _repository.GetByTurmaEDataAsync(dto.TurmaId, dto.Data);

        if (existente != null)
        {
            foreach (var item in dto.Alunos)
            {
                var fa = existente.FrequenciaAlunos.FirstOrDefault(x => x.AlunoId == item.AlunoId);
                if (fa != null)
                {
                    fa.Presente = item.Presente;
                    fa.Observacao = item.Observacao;
                    fa.Justificada = !item.Presente && (item.Justificada ?? fa.Justificada);
                }
                else
                    existente.FrequenciaAlunos.Add(new FrequenciaAluno
                    {
                        AlunoId = item.AlunoId,
                        Presente = item.Presente,
                        Observacao = item.Observacao,
                        Justificada = !item.Presente && (item.Justificada ?? false)
                    });
            }

            var updated = await _repository.UpdateAsync(existente);
            return Map(updated);
        }

        // Cria nova frequência
        var frequencia = new Frequencia
        {
            TurmaId = dto.TurmaId,
            AnoLetivoId = dto.AnoLetivoId,
            Data = dto.Data,
            FrequenciaAlunos = dto.Alunos.Select(a => new FrequenciaAluno
            {
                AlunoId = a.AlunoId,
                Presente = a.Presente,
                Observacao = a.Observacao,
                Justificada = !a.Presente && (a.Justificada ?? false)
            }).ToList()
        };

        var created = await _repository.CreateAsync(frequencia);
        return Map(created);
    }

    // Justifica (ou desfaz a justificativa de) uma falta já lançada.
    public async Task<FrequenciaResponseDto> JustificarFaltaAsync(JustificarFaltaRequestDto dto)
    {
        var frequencia = await _repository.GetByTurmaEDataAsync(dto.TurmaId, dto.Data)
            ?? throw new ArgumentException("Não há chamada lançada para essa turma nessa data.");

        var fa = frequencia.FrequenciaAlunos.FirstOrDefault(x => x.AlunoId == dto.AlunoId)
            ?? throw new ArgumentException("Aluno não encontrado na chamada dessa data.");

        if (fa.Presente)
            throw new ArgumentException("O aluno está marcado como presente nessa data.");

        fa.Justificada = dto.Justificada;
        if (dto.Observacao != null)
            fa.Observacao = dto.Observacao;

        var updated = await _repository.UpdateAsync(frequencia);
        return Map(updated);
    }

    // Calcula frequência de um aluno em uma turma/ano
    public async Task<decimal> CalcularFrequenciaAsync(int alunoId, int turmaId, int anoLetivoId)
    {
        var datasRecuperacao = await _diaLetivoRepository.GetDatasRecuperacaoAsync(turmaId, anoLetivoId);
        var frequencias = (await _repository.GetByTurmaAsync(turmaId, anoLetivoId))
            .Where(f => !datasRecuperacao.Contains(f.Data))
            .ToList();
        var totalDias = frequencias.Count;
        if (totalDias == 0) return 0;

        var diasPresente = frequencias
            .SelectMany(f => f.FrequenciaAlunos)
            .Count(fa => fa.AlunoId == alunoId && (fa.Presente || fa.Justificada));

        return Math.Round((decimal)diasPresente / totalDias * 100, 2);
    }

    private static FrequenciaResponseDto Map(Frequencia f) => new(
        f.Id,
        f.TurmaId,
        f.Data,
        f.FrequenciaAlunos.Select(fa => new FrequenciaAlunoResponseDto(
            fa.AlunoId,
            fa.Aluno?.Nome ?? "",
            fa.Presente,
            fa.Observacao,
            fa.Justificada
        )).ToList()
    );
}