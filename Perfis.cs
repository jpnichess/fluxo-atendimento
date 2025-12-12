using cursos;

namespace perfis;

public class Perfil
{
    public int Pontos { get; set; }
    public string NomePersona { get; set; }
    Cursos c = new Cursos();

    public Perfil(string nomePersona, int pontos)
    {
        Pontos = pontos;
        NomePersona = nomePersona;
    }

    public override string ToString()
    {
        return $"Nome: {NomePersona}, Pontos: {Pontos}";
    }

}