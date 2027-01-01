using System;
using System.Collections.Generic;
using System.Linq;

namespace FinInvestApi.Web.Domain.Models
{
    public class MetaInvestimento
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Guid UsuarioId { get; private set; }
        public Guid InvestimentoId { get; private set; }
        public DateTime DataReferencia { get; private set; }

        private MetaInvestimento() { }

        public MetaInvestimento(Guid usuarioId, Guid investimentoId, DateTime dataReferencia)
        {
            if (usuarioId == Guid.Empty)
                throw new ArgumentException("Usuário inválido.", nameof(usuarioId));

            if (investimentoId == Guid.Empty)
                throw new ArgumentException("Investimento inválido.", nameof(investimentoId));

            ValidarDataReferencia(dataReferencia);

            UsuarioId = usuarioId;
            InvestimentoId = investimentoId;
            DataReferencia = dataReferencia;
        }

        private static void ValidarDataReferencia(DateTime dataReferencia)
        {
            if (dataReferencia > DateTime.Now)
                throw new ArgumentException("A data de referência não pode ser futura.", nameof(dataReferencia));
        }

        private IEnumerable<LancamentoFinanceiro> FiltrarLancamentosDoMes(IEnumerable<LancamentoFinanceiro> lancamentos)
        {
            return lancamentos.Where(l =>
                l.UsuarioId == UsuarioId &&
                l.DataReferencia.Year == DataReferencia.Year &&
                l.DataReferencia.Month == DataReferencia.Month);
        }

        public decimal CalcularTotalEntradas(IEnumerable<LancamentoFinanceiro> lancamentos)
        {
            return FiltrarLancamentosDoMes(lancamentos)
                .Where(l => l.Tipo == Transacao.Receita)
                .Sum(l => l.Valor);
        }

        public decimal CalcularTotalSaidas(IEnumerable<LancamentoFinanceiro> lancamentos)
        {
            return FiltrarLancamentosDoMes(lancamentos)
                .Where(l => l.Tipo == Transacao.Despesa)
                .Sum(l => l.Valor);
        }

        public decimal CalcularSobraMensal(IEnumerable<LancamentoFinanceiro> lancamentos)
        {
            return CalcularTotalEntradas(lancamentos) - CalcularTotalSaidas(lancamentos);
        }

        public string ObterStatusDoMes(IEnumerable<LancamentoFinanceiro> lancamentos)
        {
            decimal resultadoTotal = CalcularSobraMensal(lancamentos);

            if (resultadoTotal > 0)
                return "Sobrou dinheiro no mês.";
            if (resultadoTotal < 0)
                return "Gastou mais do que entrou no mês.";

            return "Empatou! Não houve saldo positivo ou negativo no mês.";
        }
    }
}