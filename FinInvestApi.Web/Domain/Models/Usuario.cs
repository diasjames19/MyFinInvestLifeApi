using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinInvestApi.Web.Domain.Models
{
    public class Usuario
    {
        public Guid Id { get;init; } = Guid.NewGuid();
        public string Nome { get; private set; }
        public Perfil PerfilInvstidor { get; private set; }
        public decimal ReservaEmergenciaAlvo { get; private set; }

        public Usuario(string nome, Perfil perfilInvstidor, decimal reservaEmergenciaAlvo)
        {
            
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome é obrigatório.", nameof(nome));

            if (reservaEmergenciaAlvo < 0)
                throw new ArgumentException("Reserva alvo não pode ser negativa.", nameof(reservaEmergenciaAlvo));
            
            Nome = nome.Trim();
            PerfilInvstidor = perfilInvstidor;
            ReservaEmergenciaAlvo = reservaEmergenciaAlvo;
        }
    }
}