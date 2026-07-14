using System;

class Program
{
    static void Main()
    {
        Jugador jugador = new Jugador();
        jugador.esHardcore = true;
        jugador.Curar(40);
        jugador.RecibirDano(30);
        jugador.RecibirDano(34);
        jugador.RecibirDano(42);
        jugador.RecibirDano(48);
    }
}
class Jugador
{
    public int salud = 100;
    public bool esHardcore = true;

    public void RecibirDano(int dano)
    {
        if (salud <= dano && salud > 0)
        {
            salud = 0;
            Console.WriteLine("Has muerto");
        }
        else
        {
            salud -= dano;
        }
    }
    public void Curar(int cantidad)
    {
        if (!esHardcore)
        {
            salud += cantidad;
        }
        else
        {
            Console.WriteLine("La curación está desactivada en este modo");
        }
    }
}