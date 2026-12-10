using Microsoft.EntityFrameworkCore;
using NoteKeeper.Aplicacao.Categorias;
using NoteKeeper.Aplicacao.Comum;
using NoteKeeper.Aplicacao.Notas;
using NoteKeeper.Infraestrutura.Comum;
using NoteKeeper.Infraestrutura.Persistencia;
using NoteKeeper.Infraestrutura.Persistencia.Semeadura;
using NoteKeeper.Infraestrutura.Repositorios;
using NoteKeeper.Web.Infraestrutura;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    if (!builder.Environment.IsEnvironment("Testing"))
    {
        throw new InvalidOperationException(
            "A connection string 'DefaultConnection' não foi configurada. " +
            "Use User Secrets ou a variável de ambiente ConnectionStrings__DefaultConnection.");
    }

    // Valor fictício usado apenas pelos testes de fumaça, que não acessam o banco.
    connectionString =
        "Server=localhost,1433;Database=NoteKeeperTestes;Trusted_Connection=True;TrustServerCertificate=True";
}

// Serviços da aplicação web e verificação técnica de saúde.
builder.Services.AddControllersWithViews();
builder.Services.AddHealthChecks();

// Habilita novas tentativas para erros transitórios do SQL Server.
builder.Services.AddDbContext<NoteKeeperDbContext>(opcoes =>
    opcoes.UseSqlServer(
        connectionString,
        opcoesSqlServer => opcoesSqlServer.EnableRetryOnFailure(3)));

builder.Services.AddScoped<INotaRepositorio, NotaRepositorio>();
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
builder.Services.AddScoped<IUnidadeDeTrabalho, UnidadeDeTrabalho>();
builder.Services.AddScoped<ICategoriaServico, CategoriaServico>();
builder.Services.AddScoped<INotaServico, NotaServico>();
builder.Services.AddSingleton<IRelogio, RelogioSistema>();
builder.Services.AddSingleton<IConversorDataHora>(servicos =>
{
    var logger = servicos.GetRequiredService<ILogger<ConversorDataHora>>();
    var fusoHorario = builder.Configuration["FusoHorario"];

    return ConversorDataHora.Criar(fusoHorario, logger);
});

var app = builder.Build();

// Registra erros inesperados com contexto e relança para o tratamento central.
app.UseMiddleware<RegistradorExcecoesMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    // Em produção, erros inesperados são exibidos em uma página genérica.
    app.UseExceptionHandler("/erro");
    app.UseHsts();
}

// Recursos inexistentes recebem uma página amigável, preservando o status HTTP.
app.UseStatusCodePagesWithReExecute("/erro/{0}");

app.UseHttpsRedirection();

// Em desenvolvimento, o esquema e os dados de exemplo são aplicados na inicialização.
if (app.Environment.IsDevelopment())
{
    await using var escopo = app.Services.CreateAsyncScope();
    var contexto = escopo.ServiceProvider.GetRequiredService<NoteKeeperDbContext>();

    await contexto.Database.MigrateAsync();
    await SemeadorDesenvolvimento.SemearAsync(contexto, app.Logger);
}

app.MapStaticAssets();

// Rota técnica usada para verificar se a aplicação está no ar.
app.MapHealthChecks("/saude");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inicio}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

// Torna o tipo Program acessível aos testes de integração (WebApplicationFactory).
public partial class Program
{
}
