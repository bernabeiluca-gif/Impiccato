namespace Impiccato
{
    internal class Program
    {
        static void Parola()
        {

        }
        static void Main(string[] args)
        {

            string[] Sportfacile = { "calcio", "basket", "rugby", "tennis", "boxe" };
            string[] Sportmedio = { "badminton", "pallanuoto", "arrampicata", "scherma", "equitazione" };
            string[] Sportdifficile = { "curling", "pallamano", "skateboard", "kickboxing", "motocross" };
            


            string[] Animalifacile = { "cane", "gatto", "leone", "lupo", "orso" };
            string[] Animalimedio = { "ghepardo", "canguro", "ippopotamo", "pinguino", "scooiattolo" };
            string[] Animalidifficile = { "ornitorinco", "axolotl", "carpa", "civetta", "lemure" };

            string[] Filmfacili = { "titanic", "jumanji", "frozen", "avatar", "gladiatore" };
            string[] Filmmedio = { "shreck", "coco", "thor", "skyfall", "inception" };
            string[] Filmdifficile = { "zodiac", "moonlight", "interstellar", "birdman", "thetrumanshow" };


            int scelta, sceltadifficoltà, tentativi;
            Console.WriteLine("Benvenuto nel gioco dell impiccato!");
            Console.WriteLine("Scegli la tipologia");
            Console.WriteLine("1:Sport");
            Console.WriteLine("2:Animali");
            Console.WriteLine("3:Film");
            scelta = Convert.ToInt32(Console.ReadLine());
            
            if(scelta==1)
            {
                Console.WriteLine("Hai scelto sport");
            }
            else if(scelta==2)
            {
                Console.WriteLine("Hai scelto animali");
            }
            else if( scelta==3)
            {
                Console.WriteLine("Hai scelto film");
            }

            Console.WriteLine("Dimmi la difficoltà");
            Console.WriteLine("1:facile");
            Console.WriteLine("2:medio");
            Console.WriteLine("3:difficile");
            sceltadifficoltà = Convert.ToInt32(Console.ReadLine());

        }
    }
}
