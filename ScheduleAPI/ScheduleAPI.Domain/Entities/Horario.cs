using ScheduleAPI.Domain.Exceptions;
using ScheduleAPI.Domain.ValueObjects;

namespace ScheduleAPI.Domain.Entities
{
    public class Horario
    {
        public Guid Id { get; set; }
        public DateOnly Dia { get; set; }
        public TimeOnly Hora { get; set; }
        public StatusHorario StatusHorario { get; private set; }

        private Horario()
        { }

        public Horario(DateTime horario)
        {
            if (horario <= DateTime.Now)
                throw new DomainException($"O horário do agendamento deve ser no futuro.");

            Id = Guid.NewGuid();
            Dia = DateOnly.FromDateTime(horario);
            Hora = TimeOnly.FromDateTime(horario);
            StatusHorario = StatusHorario.Disponivel;
        }

        public void Reservar()
        {
            if (StatusHorario != StatusHorario.Disponivel)
                throw new DomainException($"O horário já está reservado.");

            StatusHorario = StatusHorario.Indisponivel;
        }

        public void Liberar()
        {
            if (StatusHorario != StatusHorario.Indisponivel)
                throw new DomainException($"O horário já está disponível.");

            StatusHorario = StatusHorario.Disponivel;
        }
    }
}