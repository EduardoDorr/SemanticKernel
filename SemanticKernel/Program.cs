using SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ChatHistoryService>();
builder.Services.AddSingleton<KernelService>();
builder.Services.AddScoped<OpenAIService>();

builder.Services.Configure<OpenAIOptions>(builder.Configuration.GetSection(OpenAIOptions.Name));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapOpenAIEndpoint();

await app.RunAsync();
