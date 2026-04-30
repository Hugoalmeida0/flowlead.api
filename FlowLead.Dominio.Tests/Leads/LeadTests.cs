using FlowLead.Dominio.Leads.Entidades;
using FlowLead.Dominio.Leads.Enums;
using Xunit;

namespace FlowLead.Dominio.Tests.Leads;

public class LeadTests
{
    [Fact]
    public void Lead_Deve_Exigir_Nome_Ao_Criar()
    {
        var excecao = Assert.Throws<ArgumentException>(() => new Lead(string.Empty, stageId: 1));

        Assert.Equal("nome", excecao.ParamName);
    }

    [Fact]
    public void Lead_Deve_Mover_Stage_E_Atualizar_Data()
    {
        var lead = new Lead("Lead teste", stageId: 1);
        var dataAtualizacaoInicial = lead.DataAtualizacao;

        lead.MoverPara(2);

        Assert.Equal(2, lead.StageId);
        Assert.NotEqual(dataAtualizacaoInicial, lead.DataAtualizacao);
    }

    [Fact]
    public void LeadHistorico_Deve_Criar_Evento_Com_Tipo_E_Data()
    {
        var historico = LeadHistorico.Criar(10, TipoHistoricoLead.MOVIMENTADO, "Lead movido.");

        Assert.Equal(10, historico.LeadId);
        Assert.Equal(TipoHistoricoLead.MOVIMENTADO, historico.Tipo);
        Assert.Equal("Lead movido.", historico.Descricao);
    }
}