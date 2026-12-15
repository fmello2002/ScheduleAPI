using ScheduleAPI.Application.Exceptions;
using ScheduleAPI.Application.Repositories;
using ScheduleAPI.Domain.Services;

namespace ScheduleAPI.Application.UseCases.Solicitacoes
{
    public class AprovarSolicitacao(ISolicitacaoRepository solicitacaoRepository, IAgendamentoRepository agendamentoRepository, IHorarioRepository horarioRepository, AprovacaoSolicitacaoService aprovacaoSolicitacaoService)
    {
        public async Task ExecuteAsync(Guid solicitacaoId)
        {
            var solicitacao = await solicitacaoRepository.BuscarPorId(solicitacaoId)
                   ?? throw new NaoEncontradoException("Solicitação não encontrada.");

            // Agregados (agregado e agregado raiz)
            // Serviço de domínio coordena os dois agregados: reserva o horário e aprova a solicitação
            // Aprovar a solicitação reserva o horário: regra entre dois agregados, coordenada pelo serviço de domínio
            var agendamento = aprovacaoSolicitacaoService.Aprovar(solicitacao, solicitacao.Horario);

            await horarioRepository.AtualizarHorario(solicitacao.Horario);
            await solicitacaoRepository.AtualizarSolicitacao(solicitacao);
            await agendamentoRepository.NovoAgendamento(agendamento);
        }
    }
}