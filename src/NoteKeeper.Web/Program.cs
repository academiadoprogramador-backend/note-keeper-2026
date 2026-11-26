var builder = WebApplication.CreateBuilder(args);

// Serviços da aplicação web e verificação técnica de saúde.
builder.Services.AddControllersWithViews();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Em produção, erros inesperados são registrados e exibidos em uma página genérica.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/erro");
    app.UseHsts();
}

app.UseHttpsRedirection();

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
