namespace cursos;
using perfis;
using layout;


public class Cursos
{
    Layout layout = new Layout();
    Perfil perfil = new Perfil();

    public int Realista { get; set; }
    public int Investigativa { get; set; }
    public int Artistico { get; set; }
    public int Social { get; set; }
    public int Empreendedor { get; set; }
    public int Convencional { get; set; }

    public int PerguntasRealista()
    {
        Cabecalho();
        Console.WriteLine("1. Gosto de trabalhar com ferramentas, máquinas ou objetos.");
        int opcao = int.Parse(Console.ReadLine());
        
        Realista += Respostas(Realista, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("2. Prefiro atividades práticas a discussões teóricas.");
        opcao = int.Parse(Console.ReadLine());
        
        Realista += Respostas(Realista, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("3. Gosto de consertar, montar ou construir coisas.");
        opcao = int.Parse(Console.ReadLine());
        
        Realista += Respostas(Realista, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("4. Prefiro ambientes organizados e tarefas manuais.");
        opcao = int.Parse(Console.ReadLine());
        
        Realista += Respostas(Realista, opcao);
        layout.Clean();

        /******************************************************************************/
        
        return Realista;
    
    }

    public void PerguntasInvestigativa()
    {
        Cabecalho();
        Console.WriteLine("1. Gosto de resolver problemas complexos.");
        int opcao = int.Parse(Console.ReadLine());
        
        Investigativa += Respostas(Investigativa, opcao);
        layout.Clean();

        /******************************************************************************/
       
        Cabecalho();
        Console.WriteLine("2. Tenho interesse em ciência, pesquisa ou experimentos");
        opcao = int.Parse(Console.ReadLine());
        
        Investigativa += Respostas(Investigativa, opcao);
        layout.Clean();
        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("3. Gosto de analisar informações e entender como as coisas funcionam.");
        opcao = int.Parse(Console.ReadLine());
        
        Investigativa += Respostas(Investigativa, opcao);
        layout.Clean();
        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("4. Prefiro atividades que envolvam reflexão e lógica.");
        opcao = int.Parse(Console.ReadLine());
        
        Investigativa += Respostas(Investigativa, opcao);
        layout.Clean();
        /******************************************************************************/

    }

    public void PerguntasArtistico()
    {
        Cabecalho();
        Console.WriteLine("1. Gosto de criar, desenhar, inventar ou expressar ideias.");
        int opcao = int.Parse(Console.ReadLine());
        
        Artistico += Respostas(Artistico, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("2. Prefiro atividades com liberdade e sem regras rígidas.");
        opcao = int.Parse(Console.ReadLine());
        
        Artistico += Respostas(Artistico, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("3. Gosto de música, artes visuais, escrita ou atuação.");
        opcao = int.Parse(Console.ReadLine());
        
        Artistico += Respostas(Artistico, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("4. Sou imaginativo(a) e busco formas diferentes de fazer as coisas.");
        opcao = int.Parse(Console.ReadLine());
        
        Artistico += Respostas(Artistico, opcao);
        layout.Clean();

        /******************************************************************************/
    }
    
    public void PerguntasSocial()
    {
        Cabecalho();
        Console.WriteLine("1. Gosto de ajudar, orientar ou cuidar de pessoas.");
        int opcao = int.Parse(Console.ReadLine());
        
        Social += Respostas(Social, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("2. Tenho facilidade para ouvir e compreender os outros.");
        opcao = int.Parse(Console.ReadLine());
        
        Social += Respostas(Social, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("3. Prefiro atividades que envolvem ensinar ou apoiar alguém.");
        opcao = int.Parse(Console.ReadLine());
        
        Social += Respostas(Social, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("4. Gosto de trabalhar em equipe e apoiar o bem-estar coletivo.");
        opcao = int.Parse(Console.ReadLine());
        
        Social += Respostas(Social, opcao);
        layout.Clean();

        /******************************************************************************/
    }
    
    public void PerguntasEmpreendedor()
    {
        Cabecalho();
        Console.WriteLine("1. Gosto de liderar, convencer ou motivar pessoas.");
        int opcao = int.Parse(Console.ReadLine());
        
        Empreendedor += Respostas(Empreendedor, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("2. Tenho iniciativa e gosto de tomar decisões.");
        opcao = int.Parse(Console.ReadLine());
        
        Empreendedor += Respostas(Empreendedor, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("3. Prefiro desafios que envolvam resultados e metas.");
        opcao = int.Parse(Console.ReadLine());
        
        Empreendedor += Respostas(Empreendedor, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("4. Gosto de criar projetos e colocar ideias em prática.");
        opcao = int.Parse(Console.ReadLine());
        
        Empreendedor += Respostas(Empreendedor, opcao);
        layout.Clean();

        /******************************************************************************/
    }
    
    public void PerguntaConvencional()
    {
        Cabecalho();
        Console.WriteLine("1. Gosto de organizar, planejar e manter tudo em ordem.");
        int opcao = int.Parse(Console.ReadLine());
        
        Convencional += Respostas(Convencional, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("2. Prefiro atividades com regras claras e rotina.");
        opcao = int.Parse(Console.ReadLine());
        
        Convencional += Respostas(Convencional, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("3. Gosto de trabalhar com documentos, tabelas ou registros.");
        opcao = int.Parse(Console.ReadLine());
        
        Convencional += Respostas(Convencional, opcao);
        layout.Clean();

        /******************************************************************************/

        Cabecalho();
        Console.WriteLine("4. Sou detalhista e cuidadoso(a) com informações.");
        opcao = int.Parse(Console.ReadLine());
        
        Convencional += Respostas(Convencional, opcao);
        layout.Clean();

        /******************************************************************************/
    }

    public void Cabecalho()
    {
        Console.WriteLine("Para cada item, marque o quanto você se identifica:\n 0 - Nada a ver | 1 – Pouco. | 2 – Parcialmente. | 3 – Bastante. | 4 – Totalmente.");

    }

    public int Respostas(int segmento, int opcao)
    {
        if(opcao == 4)
        {
            segmento = 4;
        }
        else if(opcao == 3)
        {
            segmento = 3;
        }
        else if(opcao == 2)
        {
            segmento = 2;
        }
        else if(opcao == 1)
        {
            segmento = 1;
        }
        return segmento;
    }

    public void Questionario()
    {
        PerguntasRealista();
        PerguntasArtistico();
        PerguntasEmpreendedor();
        PerguntaConvencional();
        PerguntasInvestigativa();
        PerguntasSocial();

        Console.WriteLine($"Pontuação Realista: {Realista}.");    
        Console.WriteLine($"Pontuação Artístico: {Artistico}.");    
        Console.WriteLine($"Pontuação Empreendedor: {Empreendedor}.");    
        Console.WriteLine($"Pontuação Convencional: {Convencional}.");    
        Console.WriteLine($"Pontuação Investigativa: {Investigativa}.");    
        Console.WriteLine($"Pontuação Social: {Social}.");
        Console.WriteLine($"Pontuação Investigativa: {Investigativa}.\n");    
        
        Console.WriteLine("[Digite qualquer tecla para continuar...]");
        Console.ReadKey();
        layout.Clean();



        if(Realista >= Artistico && Realista >= Empreendedor && Realista >= Convencional && Realista >= Investigativa && Realista >= Social)
        {
            perfil.ResultadoRealista();
        }
        
        if(Artistico >= Realista && Artistico >= Empreendedor && Artistico >= Convencional && Artistico >= Investigativa && Artistico >= Social)
        {
            perfil.ResultadoArtistico();
        }

        if(Empreendedor >= Realista && Empreendedor >= Artistico && Empreendedor >= Convencional && Empreendedor >= Investigativa && Empreendedor >= Social) 
        {
            perfil.ResultadoEmpreendedor();
        }

        if(Convencional >= Empreendedor)
        {
            perfil.ResultadoConvencional();
        }

        if(Investigativa >= 16)
        {
            perfil.ResultadoInvestigativo();
        }

        if(Social >= 16)
        {
            perfil.ResultadoSocial();
        }
        
    }
}   