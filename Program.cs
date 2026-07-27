Console.Clear();
string texto;
Console.Write("Digite algo para soletrar: ");
texto = Console.ReadLine();

char[] mensagem = texto.ToCharArray();
var mensagemTracada = String.Join('-', mensagem);
Console.WriteLine("Solentrando... " + mensagemTracada);