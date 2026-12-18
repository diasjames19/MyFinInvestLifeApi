using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinInvestApi.Web.Domain.Models
{
    public class LancamentoFinanceiro
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Guid UsuarioId { get; private set; }
        public string Descricao { get; private set; }
        public decimal Valor { get; private set; }
        public Transacao Tipo { get; private set; }
        public DateOnly DataReferencia { get; private set; }

        public LancamentoFinanceiro(Guid usuarioId, string descricao, decimal valor, Transacao tipo, DateOnly dataReferencia)
        {
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("Usuário inválido.", nameof(usuarioId));

            if (string.IsNullOrWhiteSpace(descricao))
                throw new ArgumentException("Descrição é obrigatória.", nameof(descricao));

            if (valor <= 0)
                throw new ArgumentException("O valor do lançamento deve ser maior que zero.", nameof(valor));

            UsuarioId = usuarioId;
            Descricao = descricao.Trim();
            Valor = valor;
            Tipo = tipo;
            DataReferencia = dataReferencia;
        }
    }
}