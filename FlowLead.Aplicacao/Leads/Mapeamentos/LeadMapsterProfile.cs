using FlowLead.Aplicacao.Leads.DTOs;
using FlowLead.Dominio.Leads.Entidades;
using Mapster;

namespace FlowLead.Aplicacao.Leads.Mapeamentos;

public class LeadMapsterProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Lead, LeadResponse>();
        config.NewConfig<LeadHistorico, LeadHistoricoResponse>();
    }
}
