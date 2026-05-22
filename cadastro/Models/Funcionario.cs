namespace cadastro.models;

public class Funcionario{
  //atributos
  private string? nome;
  private int? idade;
  // métodos

   // public string nome {get; set;}

   public string? Nome
   {
    get { return nome; }
    set { nome = value;}
   }

    public int? Idade
   {
    get { return idade; }
    set { idade = value;}
   }
}