using ObjetoLanche;

Lanche l = new Lanche();

Console.Write("Digite qual é o nome do lanche:");
l.setNome(Console.ReadLine());
l.getNome();

Console.Write("Digite qual é a descrição do lanche:");
l.setDescricao(Console.ReadLine());
l.getDescricao();

Console.Write("Digite qual é o tamanho do lanche,em centimetros:");
l.setTamanho(int.Parse(Console.ReadLine()));
l.getTamanho();


Console.Write("Digite qual é o valor do lanche:");
l.setValor(double.Parse(Console.ReadLine()));
l.getValor();

Console.WriteLine("\nAs informações fornecidas são:\n\nNome do lanche {0}\nDescrição do lanche: {1}\nTamanho do lanche: {2} cm\nValor do lanche: {3}", l.getNome(), l.getDescricao(), l.getTamanho(), l.getValor().ToString("F2"));

Console.ReadKey();