using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        HttpClient client = new HttpClient();

        while (true)
        {
            Console.Write("\nEnter a Pokemon name (or type 'exit' to quit): ");
            string pokemonName = Console.ReadLine();

            if (pokemonName.ToLower() == "exit")
            {
                break;
            }

            string url = "https://pokeapi.co/api/v2/pokemon/" + pokemonName;

            try
            {
                string json = await client.GetStringAsync(url);

                Pokemon pokemon = JsonSerializer.Deserialize<Pokemon>(json);

                Console.WriteLine("\nPokemon Information");
                Console.WriteLine("-------------------");
                Console.WriteLine("Name: " + pokemon.name);
                Console.WriteLine("Height: " + pokemon.height);
                Console.WriteLine("Weight: " + pokemon.weight);

                Console.WriteLine("Types:");
                foreach (var t in pokemon.types)
                {
                    Console.WriteLine("- " + t.type.name);
                }
            }
            catch
            {
                Console.WriteLine("Could not find that Pokemon.");
            }
        }

        Console.WriteLine("Program ended.");
    }
}

public class Pokemon
{
    public string name { get; set; }
    public int height { get; set; }
    public int weight { get; set; }
    public TypeEntry[] types { get; set; }
}

public class TypeEntry
{
    public TypeInfo type { get; set; }
}

public class TypeInfo
{
    public string name { get; set; }
}