using cadastro.models;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:8000");

var app = builder.Build();

Funcionario[] funcionarios = new Funcionario[100];
int contador = 0;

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

app.MapGet("/vetor",() =>{
 int[] numeros = new int[3]; 

     numeros[0] = 10;
     numeros[1] = 55;
     numeros[2] = 77;

     Console.WriteLine("valor 1: " + numeros[0]);
     Console.WriteLine("valor 2: " + numeros[1]);
     Console.WriteLine("valor 3: " + numeros[2]);

     // mostra o velor no site
     return Results.Ok(new {
        mensagem = "numeros: ", 
        numeros}
      );

});

app.MapGet("/vetor/funcionario/{nome}", (string nome) => {

  Funcionario funcionario = new Funcionario();

  funcionario.Nome = nome;
  funcionario.Idade = 45;

  funcionarios[contador] = funcionario;
  contador++;
   return Results.Ok(new {
        mensagem = "funcionario: ",
        contador,
        funcionario}
      );

});

app.MapGet("/vetor/funcionarios", () =>{
  //Funcionario funcionariosCadastrado = new Funcionario();
for(int i = 0; i < contador; i++){
  Console.WriteLine("funcionário - Nome: "+ funcionarios[i].Nome);
  Console.WriteLine("funcionário - Idade: "+ funcionarios[i].Idade);
   /*return Results.Ok(new {
        funcionarios[i]
        }
      );*/
}
});
app.MapGet("/vetor/funcionarios/json", () =>{

  Funcionario[] funcionarios_cadastrados = new Funcionario[contador];
  for(int i = 0; i < contador; i++){
  funcionarios_cadastrados[i] = funcionarios[i];
}
return Results.Ok(new {
        funcionarios_cadastrados
});
});

app.Run();
