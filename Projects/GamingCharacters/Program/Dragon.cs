using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal sealed class Dragon:Character
    {
        private static int _defenseReward = 10;
        private static int _attackScale = 4;
        public Dragon(string name,int health,int attack,int defense) : base(name, health, attack, defense) { }

        public new void Info()
        {
            Console.WriteLine($"** Dragon Character Info **\nName: {Name}\nFire Power: {_attackScale*AttackPower}\nDefense: {DefenseCost}");
        }

        private void BreatheFire(Character other)
        {
            int damageToOther = _attackScale * AttackPower - other.DefenseCost;
            if (damageToOther > 0) {
                other.Health -= damageToOther;
                Console.WriteLine($"Dragon {Name} BreatheFire At {other.Name} with value of {damageToOther}.");
            }
            else Console.WriteLine($"Dragon {Name} Breathe has no effect on {other.Name}.");

        }

        public sealed override void Attack(Character other)
        {
            BreatheFire(other);
        }

        public sealed override void Defense()
        {
            DefenseCost += _defenseReward;
            Console.WriteLine($"Dragon {Name} is Defending! Gains +10 Defense.");
        }
    }
}
