namespace AOC2015Day3
{
    class Program
    {
        static string PartOne(string data)
        {
            int x = 0;
            int y = 0;
            HashSet<Tuple<int, int>> visitedHouses = new HashSet<Tuple<int, int>>();
            visitedHouses.Add(new Tuple<int, int>(x, y));
            foreach (char c in data)
            {
                switch (c)
                {
                    case '^':
                        y++;
                        break;
                    case '>':
                        x++;
                        break;
                    case 'v':
                        y--;
                        break;
                    case '<':
                        x--;
                        break;
                    default:
                        throw new Exception($"Got instruction {c}");
                }
                Tuple<int, int> position = new Tuple<int, int>(x, y);
                visitedHouses.Add(position);
            }
            return Convert.ToString(visitedHouses.Count);
        }
        static string PartTwo(string data)
        {
            int santaX = 0;
            int santaY = 0;
            int robotX = 0;
            int robotY = 0;
            bool isRobot = false;
            HashSet<Tuple<int, int>> visitedHouses = new HashSet<Tuple<int, int>>();
            visitedHouses.Add(new Tuple<int, int>(santaX, santaY));
            foreach (char c in data)
            {
                int x, y;
                if (isRobot)
                {
                    x = robotX;
                    y = robotY;
                }
                else
                {
                    x = santaX;
                    y = santaY;
                }
                switch (c)
                {
                    case '^':
                        y++;
                        break;
                    case '>':
                        x++;
                        break;
                    case 'v':
                        y--;
                        break;
                    case '<':
                        x--;
                        break;
                    default:
                        throw new Exception($"Got instruction {c}");
                }
                Tuple<int, int> position = new Tuple<int, int>(x, y);
                visitedHouses.Add(position);
                if (isRobot)
                {
                    robotX = x;
                    robotY = y;
                }
                else
                {
                    santaX = x;
                    santaY = y;
                }
                isRobot = !isRobot;
            }
            return Convert.ToString(visitedHouses.Count);
        }
        static void Main()
        {
            string file = File.ReadAllText(@"../../../input.txt");
            Console.WriteLine(PartOne(file));
            Console.WriteLine(PartTwo(file));
        }
    }
}