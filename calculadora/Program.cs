// Cria um objeto responsável por configurar a aplicação ASP.NET
using System.Net.Sockets;

var builder = WebApplication.CreateBuilder(args);

// Define o endereço e a porta em que a aplicação irá escutar requisições HTTP
builder.WebHost.UseUrls("http://localhost:8000");

// Constrói a aplicação web a partir das configurações definidas no builder
var app = builder.Build();

int resultado;

// Definição de rotas HTTP do tipo GET 
app.MapGet("/", () =>{
    return Results.Ok("API FUNCIONANDO!");
});

app.MapGet("/calcula/{opcao}/{valor1}/{valor2}", (int opcao, int valor1, int valor2) =>{
    switch (opcao)
    {
        case 1:
        resultado = valor1 + valor2;
        return Results.Ok(new
        {
            operacao = "soma",
            valor1,
            valor2,
            resultado
        });
        
        case 2: 
        resultado = valor1 - valor2;
        return Results.Ok(new
        {
            operacao = "subtracao",
            valor1,
            valor2,
            resultado
        });
        case 3:
        resultado = valor1 / valor2;
        return Results.Ok(new
        {
            operacao = "divisao",
            valor1,
            valor2,
            resultado
        });
        case 4:
        resultado = valor1 * valor2;
        return Results.Ok(new
        {
            operacao = "multiplicacao",
            valor1,
            valor2,
            resultado
        });
        default:
        return Results.BadRequest("Opcao invalida");
    }
    
});

app.MapGet("/calcula/soma/{valor1}/{valor2}", ( int valor1, int valor2) =>{
   int resultado = valor1 + valor2;
    return Results.Ok(new
    {
    
        operacao = "soma",
        valor1,
        valor2,
        resultado
    });
   
});
  app.MapGet("/calcula/subtracao/{valor1}/{valor2}", (int valor1, int valor2) =>{
   int resultado = valor1 - valor2;
   return Results.Ok(new
   {
       operacao = "subtracao",
       valor1,
       valor2,
       resultado
   });

  });

 app.MapGet("/calcula/divisao/{valor1}/{valor2}", (int valor1, int valor2) =>{
   int resultado = valor1 / valor2;
   return Results.Ok(new
   {
       operacao = "divisao",
       valor1,
       valor2,
       resultado
   });

  });
   app.MapGet("/calcula/multiplicacao/{valor1}/{valor2}", (int valor1, int valor2) =>{
   int resultado = valor1 * valor2;
   return Results.Ok(new
   {
       operacao = "multiplicacao",
       valor1,
       valor2,
       resultado
   });

  });
// Inicia o servidor web é iniciado e passa a aguardar requisições HTTP dos clientes
app.Run();