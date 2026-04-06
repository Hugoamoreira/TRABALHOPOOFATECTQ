namespace TrabalhoPOO
{
    public abstract class Doc
    {
        public string Titulo {get; private set; }

        protected Doc(string titulo)
        {
            Titulo = titulo;
        }

        public string ExibitTitulo()
        {
            return Titulo;
        }

        public abstract void Carregar();
    }
}
