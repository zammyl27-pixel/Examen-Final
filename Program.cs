using System;
using System.Collections.Generic;

enum TipoPokemon { Fuego, Agua, Planta, Electrico }

class Pokemon
{
    public string Nombre;
    public TipoPokemon Tipo;
    public int VidaMaxima;
    public int VidaActual;

    public Pokemon(string nombre, TipoPokemon tipo, int vida)
    {
        Nombre = nombre;
        Tipo = tipo;
        VidaMaxima = vida;
        VidaActual = vida;
    }

    public void Mostrar()
    {
        Console.WriteLine($"Pokémon: {Nombre} ({Tipo}) HP: {VidaActual}/{VidaMaxima}");
    }

    public void Curar(int cantidad)
    {
        VidaActual = VidaActual + cantidad;
        if (VidaActual > VidaMaxima) VidaActual = VidaMaxima;
        Console.WriteLine($"✓ {Nombre} curado! HP: {VidaActual}");
    }
}

class Entrenador
{
    public string Nombre;
    public List<Pokemon> Equipo;

    public Entrenador(string nombre)
    {
        Nombre = nombre;
        Equipo = new List<Pokemon>();
    }

    public void AgregarPokemon(Pokemon p)
    {
        if (Equipo.Count < 6)
        {
            Equipo.Add(p);
            Console.WriteLine($"✓ {p.Nombre} agregado al equipo!");
        }
        else
        {
            Console.WriteLine("❌ Equipo lleno!");
        }
    }

    public void MostrarEquipo()
    {
        Console.WriteLine($"\n👤 {Nombre} - Tu equipo:");
        for (int i = 0; i < Equipo.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {Equipo[i].Nombre}");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.Title = "Pokémon Examen Final";

        // MENÚ PRINCIPAL
        while (true)
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("    POKÉMON EXAMEN FINAL       ");
            Console.WriteLine("================================");

            Console.WriteLine("\n1. Jugar Pokémon");
            Console.WriteLine("2. Salir");
            Console.Write("\n➤ Elige: ");

            string opcion = Console.ReadLine();

            if (opcion == "1")
            {
                JugarPokemon();
            }
            else if (opcion == "2")
            {
                break;
            }
        }

        Console.WriteLine("\n¡Gracias por jugar!");
        Console.WriteLine("Presiona ENTER para salir...");
        Console.ReadLine();  // ← ESTA LÍNEA MANTIENE ABIERTA LA CONSOLA
    }

    static void JugarPokemon()
    {
        Console.Clear();
        Console.Write("Tu nombre: ");
        string nombre = Console.ReadLine();
        if (nombre == "") nombre = "Entrenador";

        Entrenador jugador = new Entrenador(nombre);

        // Pokémon del equipo
        Pokemon charmander = new Pokemon("Charmander", TipoPokemon.Fuego, 50);
        Pokemon squirtle = new Pokemon("Squirtle", TipoPokemon.Agua, 55);
        Pokemon bulbasaur = new Pokemon("Bulbasaur", TipoPokemon.Planta, 60);

        jugador.AgregarPokemon(charmander);
        jugador.AgregarPokemon(squirtle);
        jugador.AgregarPokemon(bulbasaur);

        // Juego principal
        while (true)
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine($"👤 {jugador.Nombre}");
            Console.WriteLine("================================");
            jugador.MostrarEquipo();

            Console.WriteLine("\n1. Usar Poción (demo)");
            Console.WriteLine("2. Ver equipo completo");
            Console.WriteLine("3. Volver al menú");

            Console.Write("➤ ");
            string opcion = Console.ReadLine();

            if (opcion == "1")
            {
                Console.WriteLine("\n💊 Usando poción en Charmander...");
                charmander.Curar(15);
                Console.WriteLine("Presiona ENTER...");
                Console.ReadLine();

            }
            else if (opcion == "2")
            {
                Console.Clear();
                Console.WriteLine("📋 EQUIPO DETALLADO:");
                charmander.Mostrar();
                squirtle.Mostrar();
                bulbasaur.Mostrar();
                Console.WriteLine("\nPresiona ENTER...");
                Console.ReadLine();

            }
            else if (opcion == "3")
            {
                break;
            }
        }
    }
}