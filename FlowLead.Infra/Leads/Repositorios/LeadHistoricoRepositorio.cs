using FlowLead.Dominio.Leads.Entidades;
using FlowLead.Dominio.Leads.Repositorios;
using FlowLead.Infra.Repositorios;
using NHibernate;

namespace FlowLead.Infra.Leads.Repositorios;

public class LeadHistoricoRepositorio(ISession sessao) : BaseRepositorio<LeadHistorico>(sessao), ILeadHistoricoRepositorio
{
}