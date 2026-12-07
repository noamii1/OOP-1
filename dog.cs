using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class dog:animal
    {
        private string breed;
        public dog(string breed, int legs, bool ismammal, int life) :base( legs, ismammal,  life)
        {
            this.breed= breed;
           
        }
        
        public  string Getbreed()
        {
            return breed;
        }

        public void Setbreed(string breed)
        {
            this.breed = breed;
        }

        public override void Makesound()
        {
            Console.WriteLine("woof woof");
        }

        public void eating()
        {
            Console.WriteLine("yum yum");
        }

    }
}
