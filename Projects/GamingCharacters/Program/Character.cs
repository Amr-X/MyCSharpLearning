using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    // Could also be abstract class since there is actual instance of it will be created
    internal class Character
    {
        private static int _IDCount;
        static Character() { _IDCount = 0; }

        // For Method(Character) It needs to be public. Why? We are still in the character class implementing it
        public int Id { get; private set; }
        public string Name { get; set; }
        public int Health {  get; set; }
        public int AttackPower { get; set; }
        public int DefenseCost { get; set; }
        // public bool IsDead() { return Health <= 0; }
        // This is better - As a property
        public bool IsDead { get { return Health <= 0; }}

        public Character(string name,int health,int attack,int defense)
        {
            Id = _IDCount++;
            Name = name;
            Health = health;
            AttackPower = attack;   
            DefenseCost = defense;
        }

        public void Info() { Console.WriteLine($"** Base Character Info:**\nName: {Name}\nAttack Power: {AttackPower}\nDefense: {DefenseCost}"); }


        // Abstract Methods
        // Attack(Warrior,Mage,Dragon) All Are Character -> With providing the polymorphic with the virtual it should work
        public virtual void Attack(Character other)
        {
            int damageToOther = AttackPower - other.DefenseCost;
            if (damageToOther > 0)
                other.Health -= damageToOther;
            else
                Console.WriteLine($"{Name}'s attack has no effect on {other.Name}.");

        }

        public virtual void Defense()
        {
            Console.WriteLine($"Character {Name} is Defending!");
        }

    }
}
