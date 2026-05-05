var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
try
{
    app.MapControllers();
}
catch (System.Reflection.ReflectionTypeLoadException ex)
{
    // Se der erro, isso vai imprimir no console o motivo real
    var messages = string.Join("\n", ex.LoaderExceptions.Select(e => e?.Message));
    Console.WriteLine("Erro de Carregamento de Tipos:\n" + messages);
    throw;
}

app.Run();
