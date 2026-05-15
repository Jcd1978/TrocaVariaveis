
string nomeUm, nomeDois, auxiliar;

Console.Clear();
Console.WriteLine("--- Troca de Valores ---");
Console.WriteLine();

Console.Write("Nome 1...: ");
nomeUm = Console.ReadLine()!;

Console.Write("Nome 2...:");
nomeDois = Console.ReadLine()!;

Console.WriteLine();
Console.WriteLine("Após trocar os valores temos:");

auxiliar = nomeUm;
nomeUm = nomeDois;
nomeDois = auxiliar;


Console.WriteLine($"Nome 1 = {nomeUm}");
Console.WriteLine($"Nome 2 = {nomeDois}");
Console.WriteLine();