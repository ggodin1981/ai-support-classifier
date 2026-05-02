using DotnetApi.Options;
using DotnetApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AiServiceOptions>(builder.Configuration.GetSection("AiService"));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<TicketRoutingService>();

var aiOptions = builder.Configuration.GetSection("AiService").Get<AiServiceOptions>() ?? new AiServiceOptions();
builder.Services.AddHttpClient<AiClassifierClient>(client =>
{
    client.BaseAddress = new Uri(aiOptions.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(aiOptions.TimeoutSeconds);
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.Run();
