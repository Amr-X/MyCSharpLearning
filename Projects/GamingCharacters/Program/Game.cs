using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal class Game
    {
        public static void Battle(Character character1, Character character2)
        {
            // Yes, I don't need the whole winner object I just use the name
            // But is this okay to do? why not just string winner_name this is the question I mean

            // Use Character as whole object to use for further usage (Logging or something) Remember reference is just Reference
            Character winner;
            Console.WriteLine($"Battle Between {character1.Name} ({character1.GetType().Name}) and {character2.Name} ({character2.GetType().Name}) Begins:");
            while (true)
            {
                character2.Attack(character1);
                if (character1.IsDead) { winner = character2; break; }
                character1.Defense(); // Should this be inside the attack logic? character1 Defends then the attack happens?

                character1.Attack(character2);
                if (character2.IsDead) { winner = character1; break; }
                character2.Defense();
            }
            Console.WriteLine($"{winner.Name} is the winner of the battle.\n");
        }

    }
}
