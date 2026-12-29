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
        public string Descricao { get; private set; } = string.Empty;
        public decimal Valor { get; private set; }
        public Transacao Tipo { get; private set; }
        public DateOnly DataReferencia { get; private set; }

        private LancamentoFinanceiro() { }

        public LancamentoFinanceiro(
            Guid usuarioId,
            string descricao,
            decimal valor,
            Transacao tipo,
            DateOnly dataReferencia)
        {
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("Usuário inválido.", nameof(usuarioId));

            ValidarDescricao(descricao);
            ValidarValor(valor);
            ValidarTipo(tipo);

            UsuarioId = usuarioId;
            Descricao = descricao.Trim();
            Valor = valor;
            Tipo = tipo;
            DataReferencia = dataReferencia;
        }

        public void AtualizarDetalhes(string descricao, decimal valor, DateOnly dataReferencia)
        {
            ValidarDescricao(descricao);
            ValidarValor(valor);

            Descricao = descricao.Trim();
            Valor = valor;
            DataReferencia = dataReferencia;
        }

        private static void ValidarDescricao(string descricao)
        {
            if (string.IsNullOrWhiteSpace(descricao))
                throw new ArgumentException("Descrição é obrigatória.", nameof(descricao));
        }

        private static void ValidarValor(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do lançamento deve ser maior que zero.", nameof(valor));
        }

        private static void ValidarTipo(Transacao tipo)
        {
            if (!Enum.IsDefined(typeof(Transacao), tipo))
                throw new ArgumentOutOfRangeException(nameof(tipo), "Tipo de transação inválido.");
        }
    }
}