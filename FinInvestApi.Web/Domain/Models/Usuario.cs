
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System;

namespace FinInvestApi.Web.Domain.Models
{
    public class Usuario
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Nome { get; private set; } = string.Empty;
        public Perfil PerfilInvestidor { get; private set; }
        public decimal ReservaEmergenciaAlvo { get; private set; }

        private Usuario() { }

        public Usuario(string nome, Perfil perfilInvestidor, decimal reservaEmergenciaAlvo)
        {
            ValidarNome(nome);
            ValidarPerfil(perfilInvestidor);
            ValidarReservaAlvo(reservaEmergenciaAlvo);

            Nome = nome.Trim();
            PerfilInvestidor = perfilInvestidor;
            ReservaEmergenciaAlvo = reservaEmergenciaAlvo;
        }

        public void AtualizarPerfil(Perfil novoPerfil)
        {
            ValidarPerfil(novoPerfil);
            PerfilInvestidor = novoPerfil;
        }

        public void AtualizarReservaEmergenciaAlvo(decimal novaReservaAlvo)
        {
            ValidarReservaAlvo(novaReservaAlvo);
            ReservaEmergenciaAlvo = novaReservaAlvo;
        }

        private static void ValidarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        }

        private static void ValidarPerfil(Perfil perfil)
        {
            if (!Enum.IsDefined(typeof(Perfil), perfil))
                throw new ArgumentOutOfRangeException(nameof(perfil), "Perfil de investidor inválido.");
        }

        private static void ValidarReservaAlvo(decimal reservaAlvo)
        {
            if (reservaAlvo < 0)
                throw new ArgumentException("Reserva alvo não pode ser negativa.", nameof(reservaAlvo));
        }
    }
}