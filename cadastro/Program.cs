using cadastro.models;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:8000");

var app = builder.Build();

app.MapGet("/",() =>{
  return Results.Ok("APi funcionando com ASP.NET");
});

app.MapGet("/for",() =>{
  for(int i = 0; i < 5;i++){
    Console.WriteLine(i);
  }

});
app.MapGet("/while",() =>{
    int i = 0;
  while(i < 5){
   Console.WriteLine(i);
   i++;
  }

});
app.MapGet("/objeto/{nome}",(string nome) =>{

      // Chamando a classe funcionario
      Funcionario funcionario = new Funcionario();

      //funcionario.Nome = "fulano";
      //Console.WriteLine("Nome: " + funcionario.Nome);
      
      funcionario.Nome = nome;
      Console.WriteLine("Nome: " + funcionario.Nome);

      return Results.Ok(new {
        mensagem = "nome: ", 
        funcionario.Nome}
      );

});

app.Run();
