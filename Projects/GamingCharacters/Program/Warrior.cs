using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal sealed class Warrior:Character
    {
        // Good Choice?
        private static int _defenseReward = 5;
        private static int _AttackScale = 2;

        public Warrior(string name,int health,int attack,int defense)
        :base(name,health,attack,defense){ }

        // Just to showcase Method hiding
        public new void Info()
        {
            Console.WriteLine($"** Warrior Character Info **\nName: {Name}\nCharge Power: {_AttackScale*AttackPower}\nDefense: {DefenseCost}");
        }

        // Private seems like the good choice here
        private void Charge(Character other)
        {
            int damageToOther = _AttackScale * AttackPower - other.DefenseCost;
            if (damageToOther > 0)
            {
                other.Health -= damageToOther; 
                Console.WriteLine($"Warrior {Name} Attacked {other.Name}.\nAttack Damage: {damageToOther}, {other.Name} HP: {other.Health}.");
            }
            else
                Console.WriteLine($"Warrior {Name} Charge has no effect on {other.Name}.") ;
        }

        public sealed override void Attack(Character other)
        {
            Charge(other);
        }

        public sealed override void Defense()
        {
            DefenseCost += Warrior._defenseReward;
            Console.WriteLine($"Warrior {Name} is Defending! Gained +5 Defense.");
        }

    }
}
