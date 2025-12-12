namespace cursos;
using perfis;
using layout;
using System;
using System.Collections.Generic;
using System.Linq;

public class Cursos
{
    Layout layout = new Layout();

    public int Realista { get; set; }
    public int Investigativa { get; set; }
    public int Artistico { get; set; }
    public int Social { get; set; }
    public int Empreendedor { get; set; }
    public int Convencional { get; set; }
    public List<Perfil>? PerfisOrdem { get; set; }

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
    }

    public void ListaOrdem()
    {
        var perfis = new List<Perfil>
        {
            new Perfil("Realista", Realista),
            new Perfil("Artístico", Artistico),
            new Perfil("Empreendedor", Empreendedor),
            new Perfil("Convencional", Convencional),
            new Perfil("Investigativa", Investigativa),
            new Perfil("Social", Social)
        };

        foreach (var p in perfis)
        {
            layout.Clean();
        }

        Console.WriteLine("==== ORDENADA ====");

        PerfisOrdem = perfis.OrderByDescending(p => p.Pontos).ThenBy(p => p.NomePersona).ToList();

        foreach (var p in PerfisOrdem)
        {
            Console.WriteLine(p);
        }
    }

    public Perfil Resposta()
    {
        Perfil respostaFinal = PerfisOrdem[0];
        CalcularPerfil();
        return respostaFinal;
    }

    public void CalcularPerfil()
    {
        Perfil user = Resposta();
        if (user.NomePersona == "Realista")
        {
            ResultadoRealista();
        }

        if (user.NomePersona == "Investigativo")
        {
            ResultadoInvestigativo();
        }

        if (user.NomePersona == "Artistico")
        {
            ResultadoArtistico();
        }

        if (user.NomePersona == "Social")
        {
            ResultadoSocial();
        }

        if (user.NomePersona == "Empreendedor")
        {
            ResultadoEmpreendedor();
        }
        if (user.NomePersona == "Convencional")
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