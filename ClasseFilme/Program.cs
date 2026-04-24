using ObjetoFilme;

Filme f = new Filme();


Console.Write("Digite qual é o nome do filme:");
f.setNome(Console.ReadLine());
f.getNome();

Console.Write("Digite o nome do autor do filme:");
f.setAutor(Console.ReadLine());
f.getAutor();

Console.Write("Digite os nomes dos atores do filme:");
f.setAtor(Console.ReadLine());
f.getAtor();


Console.Write("Digite a duração (em horas) do filme:");
f.setDuracao(int.Parse(Console.ReadLine()));
f.getDuracao();

Console.WriteLine("\nAs informações fornecidas são:\n\nNome do filme: {0}\nAutor do filme: {1}\nAtores do filme: {2}\nDuração do filme: {3}", f.getNome(), f.getAutor(), f.getAtor(), f.getDuracao());
Console.ReadKey();