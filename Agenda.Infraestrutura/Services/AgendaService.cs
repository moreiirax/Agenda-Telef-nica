using Agenda.Infrastructure.Services;
using Agenda.Application.DTOs;
using Agenda.Application.Interfaces;
using Agenda.Domain.Entities;
namespace Agenda.Infrastructure.Services;

public class Agendaervice : IAgendaervice
{
    private const string Rota = "api/Agenda";
    private readonly ApiClient _api;
    public Agendaervice(ApiClient api)
    {
        _api = api;
    }
    public async Task<List<Agenda>> ObterTodosAsync()
    {
        var dtos = await _api.GetAsync<List<AgendaDto>>(Rota);
        return dtos?.Select(ParaEntidade).ToList() ?? new List<Agenda>();
    }
    public async Task<Agenda?> ObterPorIdAsync(int id)
    {
        var dto = await _api.GetOuNuloAsync<AgendaDto>($"{Rota}/{id}");
        return dto == null ? null : ParaEntidade(dto);
    }
    public async Task<Agenda> CriarAsync(Agenda Agenda)
    {
        var corpo = ParaRequest(Agenda);
        var dto = await _api.PostAsync<AgendaDto>(Rota, corpo);
        return ParaEntidade(dto);
    }
    public async Task AtualizarAsync(Agenda Agenda)
    {
        await _api.PutAsync($"{Rota}/{Agenda.Id}", ParaRequest(Agenda));
    }
    public async Task DeletarAsync(int id)
    {
        await _api.DeleteAsync($"{Rota}/{id}");
    }
    // ---------- Conversões(DTO<-> Entidade) ----------
 private static Agenda ParaEntidade(AgendaDto dto)
    {
        return new Agenda
        {
            Id = dto.Id,
            Nome = dto.Nome,
            Telefone = dto.Telefone,
            Email = dto.Email
        };
    }
    private static AgendaRequestDto ParaRequest(Agenda c)
    {
        return new AgendaRequestDto
        {
            Nome = c.Nome,
            Telefone = c.Telefone,
            Email = c.Email
        };
    }
}
