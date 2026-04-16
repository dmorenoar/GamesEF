using GamesEF.Data;
using GamesEF.Models;
using System;
using System.ComponentModel;

namespace GamesEF
{

    public class Program
    {
        public static void Main(string[] args)
        {
            using var context = new ApplicationsDbContext();
            /*
            var game = new Game
            {
                Title = "Dark Souls",
                Genre = "RPG",
                ReleaseYear = 1998,
                Score = 10,
                Description = "Juego very dificult"
            };

            context.Games.Add(game);
            context.SaveChanges();
            */
            /*
            var gameToUpdate = context.Games.Find(1);
            if (gameToUpdate != null)
            {
                gameToUpdate.Title = "Paquito";
                context.SaveChanges();
            }

            */

            var game = context.Games.Find(1);

            Console.WriteLine(game.ToString());

            context.Games.ToList().ForEach(g => Console.WriteLine(g));

            var game2 = context.Games.Find(2);

            if (game2 != null)
            {
                context.Games.Remove(game2);
                context.SaveChanges();
            }

        }
    }
}