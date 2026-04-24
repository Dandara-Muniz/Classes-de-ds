using ObjetoJogador;

Jogador j = new Jogador();

Console.WriteLine("Digite o nome do jogador:");
j.setNome(Console.ReadLine());
j.getNome();

Console.WriteLine("Digite o time do jogador:");
j.setTime(Console.ReadLine());
j.getTime();

Console.WriteLine("Digite o empresário do jogador:");
j.setEmpresario(Console.ReadLine());
j.getEmpresario();


Console.WriteLine("Digite o salário do jogador:");
j.setSalario(int.Parse(Console.ReadLine()));
j.getSalario();


Console.WriteLine("\nAs informações fornecidas são:\n\nNome do jogador: {0}\nTime do jogador: {1}\nEmpresário do jogador: {2}\nSalário do jogador: {3}", j.getNome(), j.getTime(), j.getEmpresario(), j.getSalario());
Console.ReadKey();