namespace TrabalhoPOO;



          public class Relatorio : Doc, Gerador
    {
             public Relatorio(string titulo) : base(titulo)
        {
        }

             public void Imprimir()
        {
            Console.WriteLine("gerando relatório");
        }

        public override void Carregar()
      {
                 Console.WriteLine("Carregando relatório");
    
        
        }
    }

