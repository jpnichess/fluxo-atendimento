using cursos;
using layout;

class Program
{
    static void Main(string[] args)
    {
        // BLOCO DE USO DAS CLASSES
        Layout layout = new Layout();
        Cursos c = new Cursos();

        // MOSTRAR MENU (DEIXAR PROGRAM MENOS POLUÍDA POSSÍVEL)
        layout.Menu();

        // CAPTAR A OPÇÃO DO USUÁRIO
        string? opcao = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(opcao)){
            layout.Clean();
            throw new ArgumentException("Por favor, entre com uma opção válida");
        }   
        
        switch (opcao)
        {
            case "1":
                c.Questionario();
            break;
            
            case "2":
                Console.WriteLine("");
            break;

            case "3":
                Console.WriteLine("");
            break;
        }

    }
}

