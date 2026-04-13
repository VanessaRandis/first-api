

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRouting(option => option.LowercaseUrls = true);

var test = builder.Configuration.GetSection("Object").GetSection("Prop1").Value;
test = builder.Configuration.GetSection("Object").GetSection("Prop2").Value;


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapGet("/", () => "API funcionando");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
