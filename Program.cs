namespace SwitzerlandSystem
{
    class Player
    {
        public int Id { get; set; }
        public int Point { get; set; }
        public string? Name { get; set; }

        public bool HadBye { get; set; }

        public Player Clone()
        {
            return new Player(this.Id, this.Point, this.Name, this.HadBye);
        }

        public Player(int id, int point, string name, bool hadBye)
        {
            this.Id = id;
            this.Point = point;
            this.Name = name;
            this.HadBye = hadBye;
        }
    }

    class Program
    {
        static void LeadersTable(List<Player> players)
        {
            for (int i = 0; i < players.Count; i++)
            {
                Console.WriteLine(i + 1 + ". " + players[i].Name + ": " + players[i].Point);
            }
        }
        static void WhoPlay(List<Player> players)
        {
            for (int i = 0; i < players.Count - 1; i += 2)
            {
                Console.WriteLine("Играют: " + players[i].Name + " и " + players[i + 1].Name);
            }
        }
        static void WhoWin(List<Player> players)
        {
            for (int i = 0; i < players.Count; i += 2)
            {
                Console.WriteLine("Игрок " + players[i].Name + " (выиграл - 1, проиграл - 2, ничья - 3):");
                int answer = Convert.ToInt32(Console.ReadLine());

                switch (answer)
                {
                    case 1:
                        players[i].Point += 2;
                        players[i + 1].Point += 0;
                        break;
                    case 2:
                        players[i].Point += 0;
                        players[i + 1].Point += 2;
                        break;
                    case 3:
                        players[i].Point += 1;
                        players[i + 1].Point += 1;
                        break;
                }
            }
        }
        static List<Player> Game(int playersNumber, List<Player> players)
        {
            players = players.OrderBy(p => p.Point).Reverse().ToList();

            if (playersNumber % 2 == 0)
            {
                LeadersTable(players);

                WhoPlay(players);

                WhoWin(players);
            }
            else
            {
                LeadersTable(players);

                List<Player> candidates = players.Where(p => p.HadBye == false).ToList();

                if (candidates.Count == 0)
                {
                    foreach (var player in players)
                    {
                        player.HadBye = false;
                    }
                    candidates = players;
                }

                candidates = candidates.OrderBy(p => p.Point).ToList();

                Player byePlayer = candidates[0];

                List<Player> listWithoutByePlayer = new List<Player>(players);
                listWithoutByePlayer.Remove(byePlayer);

                Console.WriteLine(byePlayer.Name + " отдыхает.");
                byePlayer.HadBye = true;
                byePlayer.Point += 1;

                WhoPlay(listWithoutByePlayer);

                WhoWin(listWithoutByePlayer);
            }

            return players;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Введите количество туров: ");
            int tours = Convert.ToInt32(Console.ReadLine());
            while (tours <= 0)
            {
                Console.WriteLine("Количество туров должно быть больше нуля!");

                Console.WriteLine("Введите количество туров: ");
                tours = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Введите количество игроков: ");
            int playersNumber = Convert.ToInt32(Console.ReadLine());

            while (playersNumber <= 0)
            {
                Console.WriteLine("Количество игроков должно быть больше нуля!");

                Console.WriteLine("Введите количество игроков: ");
                playersNumber = Convert.ToInt32(Console.ReadLine());
            }

            List<Player> players = new List<Player>();
            for (int i = 0; i < playersNumber; i++)
            {
                Console.WriteLine("Введите имя игрока " + i + ": ");
                string? name = Console.ReadLine();

                while (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Неверное имя игрока!");

                    Console.WriteLine("Введите имя игрока " + i + ": ");
                    name = Console.ReadLine();
                }

                players.Add(new Player(id: i, point: 0, name: name, hadBye: false));
            }

            for (int i = 0; i < tours; i++)
            {
                players = Game(playersNumber, players);
            }

            players = players.OrderBy(p => p.Point).Reverse().ToList();
            LeadersTable(players);
        }
    }
}