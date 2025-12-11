namespace layout;

public class Layout
{
    public void Menu()
    {
        Console.WriteLine("==== MENU DE CURSOS ====");
        Console.WriteLine("O que você deseja fazer...");
        Console.WriteLine("1. Fazer o teste de perfil.");
        Console.WriteLine("2. Ver lista de cursos.");
        Console.WriteLine("3. Sair.");
    }

    public void Clean()
    {   
        Thread.Sleep(500);   
        Console.Clear();    
    }

    public void Ler()
    {
        
    }
}