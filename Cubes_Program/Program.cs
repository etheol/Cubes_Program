namespace Cubes_Program
{
    internal class Program
    {
        static Random random = new Random();
        static void Main(string[] args)
        {
            Console.WriteLine($"Здравствуйте {Environment.UserName}, Добро пожаловать в игру бросок кубика!");
            Console.ReadKey();

            Console.WriteLine("=== Бросок кубика ===");

            while (true)
            {
                Console.WriteLine("Сколько граней у кубика?");
                string input = Console.ReadLine();

                if(input == "0")
                {
                    Console.WriteLine("До свидания!");
                    break;
                }

                if(int.TryParse(input, out int sides))
                {
                    if(sides > 0)
                    {
                        int result = random.Next(1, sides + 1);
                        Console.WriteLine($"Отлично! Бросаем кубик с {sides} гранями!");
                        Console.WriteLine($"Выпало: {result}!");

                    }
                    else
                    { 
                        Console.WriteLine("Число должно быть больше 0!"); 
                    }
                }
                else
                {
                    Console.WriteLine("Это не число! Пробуйте снова.");
                }

            }

            
        }
    }
}
