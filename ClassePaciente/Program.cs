using ObjetoPaciente;

Paciente j = new Paciente();

Console.WriteLine("Digite o nome do paciente:");
j.setNome(Console.ReadLine());
j.getNome();

Console.WriteLine("Digite o nascimento do paciente:");
j.setNascimento(Console.ReadLine());
j.getNascimento();

Console.WriteLine("Digite o sexo do paciente:");
j.setSexo(Console.ReadLine());
j.getSexo();

Console.WriteLine("Descreva a consulta do paciente:");
j.setConsulta(Console.ReadLine());
j.getConsulta();

Console.WriteLine("\nAs informações fornecidas são:\n\nNome do paciente: {0}\nNascimento do paciente: {1}\nSexo do paciente: {2}\nConsulta do paciente: {3}", j.getNome(), j.getNascimento(), j.getSexo(), j.getConsulta());
Console.ReadKey();