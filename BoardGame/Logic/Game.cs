
using System;
using System.Collections.Generic;
using BoardGame.Models;

namespace BoardGame.Logic
{
    /// <summary>
    /// Управляет игровым процессом.
    /// </summary>
    public class Game
    {
        private List<Player> players;
        private Board board;
        private Dice dice;
        private int currentPlayerIndex;
        private bool[] skipNextTurn;

        public Game(string firstPlayer, string secondPlayer)
        {
            players = new List<Player>
            {
                new Player(firstPlayer),
                new Player(secondPlayer)
            };

            board = new Board();
            dice = new Dice();
            currentPlayerIndex = 0;
            skipNextTurn = new bool[players.Count];
        }

        public Game(GameSave save)
        {
            players = save.Players;
            board = new Board();
            dice = new Dice();
            currentPlayerIndex = save.CurrentPlayerIndex;
            skipNextTurn = save.SkipNextTurn.ToArray();
        }

        public GameSave CreateSave()
        {
            return new GameSave
            {
                Players = players,
                CurrentPlayerIndex = currentPlayerIndex,
                SkipNextTurn = new List<bool>(skipNextTurn)
            };
        }

        public void MakeTurn()
        {
            Player player = players[currentPlayerIndex];

            Console.WriteLine("\nХод игрока: " + player.Name);

            ShowBoard();

            if (skipNextTurn[currentPlayerIndex])
            {
                Console.WriteLine(player.Name + " пропускает ход!");
                skipNextTurn[currentPlayerIndex] = false;
                NextPlayer();
                return;
            }

            Console.WriteLine("Нажмите Enter, чтобы бросить кубик.");
            Console.ReadLine();

            int result = dice.Roll();

            Console.WriteLine("Выпало на кубике: " + result);

            int newPosition = player.Position + result;

            if (newPosition > board.Size)
            {
                Console.WriteLine("Для финиша нужно выбросить точное число.");
                NextPlayer();
                return;
            }

            player.Move(result);

            if (player.Position == board.Size)
            {
                ShowBoard();
                Console.WriteLine(player.Name + " победил!");
                Environment.Exit(0);
            }

            Cell cell = board.GetCell(player.Position);

            Console.WriteLine("Вы попали на клетку " + cell.Number);

            switch (cell.Type)
            {
                case CellType.Bonus:
                    MovePlayer(player, cell.Effect);
                    Console.WriteLine("Бонус! Вперёд на " + cell.Effect + " клетки.");
                    break;

                case CellType.Penalty:
                    MovePlayer(player, -cell.Effect);
                    Console.WriteLine("Штраф! Назад на " + cell.Effect + " клетки.");
                    break;

                case CellType.SkipTurn:
                    Console.WriteLine("Следующий ход будет пропущен!");
                    skipNextTurn[currentPlayerIndex] = true;
                    break;

                default:
                    Console.WriteLine("Обычная клетка.");
                    break;
            }

            Console.WriteLine("\nПоложение игроков:");

            foreach (Player p in players)
            {
                Console.WriteLine(p.Name + ": клетка " + p.Position);
            }

            NextPlayer();
        }

        private void MovePlayer(Player player, int steps)
        {
            player.Move(steps);

            if (player.Position < 0)
            {
                player.Move(-player.Position);
            }

            if (player.Position >= board.Size)
            {
                player.Move(board.Size - 1 - player.Position);
            }
        }

        private void NextPlayer()
        {
            currentPlayerIndex++;

            if (currentPlayerIndex >= players.Count)
            {
                currentPlayerIndex = 0;
            }
        }

        private void ShowBoard()
        {
            Console.WriteLine("\n========== ИГРОВОЕ ПОЛЕ ==========");

            for (int i = 1; i <= board.Size; i++)
            {
                string symbol = i.ToString("00");

                foreach (Player p in players)
                {
                    if (p.Position == i)
                    {
                        symbol = p == players[0] ? "Д" : "А";
                    }
                }

                Console.Write("[" + symbol + "]");

                if (i % 10 == 0)
                {
                    Console.WriteLine();
                }
            }

            Console.WriteLine("\n==================================");
            Console.WriteLine("Д - " + players[0].Name +
                              " | А - " + players[1].Name);
        }
    }
}
