var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello people!");

app.MapPost("/login", (projetodotnet.DTOs.LoginDTO loginDTO) =>
{
    if (loginDTO.Email == "adm@teste.com" && loginDTO.Senha == "123456")
        return Results.Ok("login feito com sucesso");
    else
        return Results.Unauthorized();
});

app.Run();


