using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal sealed class Mage:Character
    {
        private static int _AttackScale = 3;
        public Mage(string name,int health,int attack,int defense) :base(name,health,attack,defense){ }

        public new void Info()
        {
            Console.WriteLine($"** Mage Character Info **\nName: {Name}\nSpell Power: {_AttackScale*AttackPower}\nDefense: {DefenseCost}");
        }

        private void CastSpell(Character other)
        {
            int damageToOther = _AttackScale * AttackPower - other.DefenseCost;
            if (damageToOther > 0)
            {
                other.Health -= damageToOther;
                Console.WriteLine($"Mage {Name} Attacked {other.Name}.\nAttack Damage: {damageToOther}, {other.Name} HP: {other.Health}.");
            }
            else
                Console.WriteLine($"Mage {Name} Spell has no effect on {other.Name}.");
        }


        public sealed override void Attack(Character other)
        {
            CastSpell(other);
        }

        public sealed override void Defense()
        {
            Console.WriteLine($"Mage {Name} Can not Defend!");
        }


    }
}
