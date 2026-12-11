using Agendas.Domain.Entities;
namespace Agendas.Application.Interfaces;

public interface IAgendaService
{
    Task<List<Agenda>> ObterTodosAsync();
    Task<Agenda?> ObterPorIdAsync(int id);
    Task<Agenda> CriarAsync(Agenda Agenda);
    Task AtualizarAsync(Agenda Agenda);
    Task DeletarAsync(int id);
}
