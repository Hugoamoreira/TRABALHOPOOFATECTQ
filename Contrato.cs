namespace TrabalhoPOO { 
    internal class Contrato : Doc, Gerador
    {
            public Contrato(string titulo) : base(titulo)
        {
        }

                 public void Imprimir()
        {
                    Console.WriteLine("Gerando Contrato");
        }

        public override void Carregar()
{   
            Console.WriteLine("Carregando Contrato");


                 }
            }
        }
