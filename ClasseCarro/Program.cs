using ObjetoCarro;

Carro c= new Carro();

Console.Write("Digite qual é o carro:");
c.setNome(Console.ReadLine());
c.getNome();   

Console.Write("Digite a marca do carro:");
c.setMarca(Console.ReadLine());
c.getMarca();

Console.Write("Digite a placa do carro:");
c.setPlaca(Console.ReadLine());
c.getPlaca();


Console.Write("Digite a cor do carro:");
c.setCor(Console.ReadLine());
c.getCor();

Console.WriteLine("\nAs informações fornecidas são:\n\nTipo de carro: {0}\nMarca do carro: {1}\nPlaca do carro: {2}\nCor do carro: {3}", c.getNome(), c.getMarca(), c.getPlaca(), c.getCor());
Console.ReadKey();