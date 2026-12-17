using Autenticul.Gaming.Api;

var builder = WebApplication.CreateBuilder(args);

var app = builder
    .ConfigureServices()
    .ConfigurePipeline();

app.Run();

// Expus pentru teste de integrare (WebApplicationFactory).
public partial class Program { }
