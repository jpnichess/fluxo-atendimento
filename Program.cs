using cursos;
using layout;
using perfis;

class Program
{
    static void Main(string[] args)
    {
        // BLOCO DE USO DAS CLASSES
        Layout layout = new Layout();
        Cursos c = new Cursos();
        
        // MOSTRAR MENU (DEIXAR PROGRAM MENOS POLUÍDA POSSÍVEL)
        
        bool entradaValida;
        string? opcao;
        
        do{

        layout.Menu();
        opcao = Console.ReadLine();
        entradaValida = true;

        if(opcao != "1")
            {
                entradaValida = false;
                Console.WriteLine("Opção inválida");
                layout.Clean();
                
            }
        if (string.IsNullOrWhiteSpace(opcao))
            {
                Console.WriteLine("Opção inválida");
                layout.Clean();
                entradaValida = false;
            }


        }while(entradaValida == false);
        
        // CAPTAR A OPÇÃO DO USUÁRIO
        switch (opcao)
        {
            case "1":
                c.Questionario();
                c.ListaOrdem();
                c.CalcularPerfil();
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

