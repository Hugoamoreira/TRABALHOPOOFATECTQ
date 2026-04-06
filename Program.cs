using TrabalhoPOO;

var relatorio = new Relatorio("Relatorio");

var contrato = new Contrato("Contrato");

void Processo(Doc documento)
{
    Console.WriteLine(documento.ExibitTitulo());

    documento.Carregar();
}

Processo(relatorio);
relatorio.Imprimir();
Console.WriteLine();

Processo(contrato);
contrato.Imprimir();