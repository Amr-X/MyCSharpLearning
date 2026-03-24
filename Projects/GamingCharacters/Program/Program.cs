using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Character warrior = new Warrior(name:"W",health:100,attack:10,defense:20);
            Character mage = new Mage(name:"M",health:50,attack:20,defense:10);
            Game.Battle(warrior, mage);

            mage = new Mage(name:"M",health:50,attack:20,defense:10);
            Character dragon = new Dragon(name: "D", health: 150, attack: 5, defense: 50);
            Game.Battle(dragon, mage);

            warrior = new Warrior(name:"W",health:100,attack:10,defense:20);
            dragon = new Dragon(name: "D", health: 150, attack: 5, defense: 50);
            Game.Battle(warrior, dragon);


            Console.Write("\n\n\n\n\n");


            // One more time. This will call Character.Info() 
            // Why? Compiler sees the ref type as Character and doesn't know the actual object referenced to
            // And it's not marked as virtual
            warrior.Info();
            mage.Info();
            dragon.Info();


            // If we have this
            Warrior w = (Warrior)warrior;
            Mage m = (Mage)mage;
            Dragon d = (Dragon)dragon;

            // Compiler the ref type Knows this is base.Info
            w.Info();
            m.Info();
            d.Info();
        }
    }
}