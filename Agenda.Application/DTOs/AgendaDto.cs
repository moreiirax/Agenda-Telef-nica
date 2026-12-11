namespace Agenda.Application.DTOs;
// O que a API DEVOLVE (tem Id)
public class AgendaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Email { get; set; }
}

