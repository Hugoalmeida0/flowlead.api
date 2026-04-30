using FlowLead.Aplicacao.Leads.Services;
using FlowLead.Aplicacao.Usuarios.Services;
using FlowLead.Aplicacao.Leads.Handlers;
using FlowLead.Dominio.Leads.Repositorios;
using FlowLead.Dominio.Transacoes;
using FlowLead.Dominio.Usuarios.Repositorios;
using FlowLead.Infra.Configuracao;
using FlowLead.Infra.Leads.Repositorios;
using FlowLead.Infra.Usuarios.Repositorios;
using Mapster;
using NHibernate;

var builder = WebApplication.CreateBuilder(args);

TypeAdapterConfig.GlobalSettings.Scan(typeof(UsuarioService).Assembly);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar CORS para permitir requisições do frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("FlowLeadCors", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var connectionString = builder.Configuration.GetConnectionString("PostgreSql")
    ?? throw new InvalidOperationException("Connection string 'PostgreSql' não encontrada.");

builder.Services.AddSingleton<ISessionFactory>(_ =>
    new NHibernateConfiguracao().CriarSessionFactory(connectionString, builder.Environment.IsDevelopment()));
builder.Services.AddSingleton<GerenciadorSessaoNHibernate>();
builder.Services.AddScoped<NHibernate.ISession>(sp => sp.GetRequiredService<GerenciadorSessaoNHibernate>().AbrirSessao());

builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<ILeadRepositorio, LeadRepositorio>();
builder.Services.AddScoped<IStageRepositorio, StageRepositorio>();
builder.Services.AddScoped<ILeadHistoricoRepositorio, LeadHistoricoRepositorio>();
builder.Services.AddScoped<IFollowUpRepositorio, FollowUpRepositorio>();
builder.Services.AddScoped<FollowUpHandler>();
builder.Services.AddScoped<FollowUpService>();
builder.Services.AddScoped<IUnidadeDeTrabalho, UnidadeDeTrabalhoNHibernate>();
builder.Services.AddScoped<LeadCommandHandler>();
builder.Services.AddScoped<LeadQueryHandler>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<LeadService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("FlowLeadCors");

app.MapControllers();

app.Run();
