using ScheduleAPI.Application.DTOs.Response;
using ScheduleAPI.Application.Repositories;

namespace ScheduleAPI.Application.UseCases.Solicitacoes
{
    public class BuscarSolicitacoesPorClienteId(ISolicitacaoRepository repository)
    {
        public async Task<IEnumerable<SolicitacaoOutPut>> ExecuteAsync(Guid clienteId)
        {
            var solicitacoes = await repository.BuscarSolicitacoesPorClienteId(clienteId);

            return solicitacoes.Select(s => new SolicitacaoOutPut(s.Id, new DateTime(s.Horario.Dia, s.Horario.Hora), s.Cliente.Nome, s.Status.ToString(), s.Observacao));
        }
    }
}