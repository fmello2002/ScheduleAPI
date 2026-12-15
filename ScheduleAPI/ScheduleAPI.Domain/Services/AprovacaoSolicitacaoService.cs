using ScheduleAPI.Domain.Entities;

namespace ScheduleAPI.Domain.Services
{
    public class AprovacaoSolicitacaoService
    {
        public Agendamento Aprovar(Solicitacao solicitacao, Horario horario)
        {
            horario.Reservar();
            var agendamento = solicitacao.Aprovar();

            return agendamento;
        }
    }
}