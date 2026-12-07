using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args) z
        {
            {
                  animal a = new animal(2, true, 6);
                animal x = new animal(2, true, 6);

                 Console.WriteLine(a==x); //- false
                 Console.WriteLine(a.Equals(x)); //- true
            }
            
            {
                animal[] arr = new animal[3];
                 arr[0] = new animal(4, true, 10);
                 arr[1] = new dog("glden" ,4, true, 14);
                arr[2]=new cat("gray",4, true,15);
                for(int i = 0; i < arr.Length; i++)
                {
                 arr[i].Makesound();
                }
            }

            {
                 animal a = new animal(2, true, 6);
                 dog b = new dog("golden",2, true, 6);
                List<animal> animals = new List<animal>();
                animals.Add(a);
                animals.Add(b);
                for(int i = 0; i < animals.Count; i++)
                {
                    animals[i].Makesound();
                }

                animals.RemoveAt(1);
                for(int i = 0;i < animals.Count; i++)
                {
                    animals[i].Makesound();
                }
            }

            {

                Dictionary<int, animal> animals = new Dictionary<int, animal>();
                animals.Add(1, new dog("golden", 4, true, 14));
                animals.Add(2, new cat("white", 4, true, 15));
               foreach(KeyValuePair<int,animal> a in animals)
                {
                    a.Value.Makesound();
                }
                animals.Remove(1);
                foreach (KeyValuePair<int, animal> a in animals)
                {
                    a.Value.Makesound();
                }


            }
        }
    }
}
