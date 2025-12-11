namespace perfis;

public class Perfil
{

    public void CalcularPerfil(int resposta)
    {
        if (resposta < 0)
        {
            ResultadoRealista();
        }

        if (resposta < 0)
        {
            ResultadoInvestigativo();
        }

        if (resposta < 0)
        {
            ResultadoArtistico();
        }

        if (resposta < 0)
        {
            ResultadoSocial();
        }

        if (resposta < 0)
        {
            ResultadoEmpreendedor();
        }
        if (resposta < 0)
        {
            ResultadoConvencional();
        }
    }
    public void ResultadoRealista()
    {
        Console.WriteLine("Você tem o perfil realista!");
        Console.WriteLine("Cursos que combinam com você são: Mecânica, Automação, Usinagem, Eletricidade, Plastico e Costura");
    }

    public void ResultadoInvestigativo()
    {
        Console.WriteLine("Você tem o perfil investigativo!");
        Console.WriteLine("Cursos que combinam com você são: Tecnologia da Informação, Eletroeletrônica, Manutenção e Plastico.");
    }

    public void ResultadoArtistico()
    {
        Console.WriteLine("Você tem o perfil artístico!");
        Console.WriteLine("Cursos que combinam com você são: Design de Produto, Impressão 3D, Comunicação Visual, Costura.");
    }

    public void ResultadoSocial()
    {
        Console.WriteLine("Você tem o perfil social!");
        Console.WriteLine("Curos que combinam com você são: Segurança do Trabalho, Educação e Saúde Ocupacional.");
    }

    public void ResultadoEmpreendedor()
    {
        Console.WriteLine("Você tem o perfil empreendedor!");
        Console.WriteLine("Curos que combinam com você são: Gestão, Vendas Técnicas e Logística");
    }

    public void ResultadoConvencional()
    {
        Console.WriteLine("Você tem o perfil investigativo!");
        Console.WriteLine("Curos que combinam com você são: Administração, Controle de Qualidade e Planejamento");
    }
}