using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace GamesEF.Models
{
    public class Game
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Title { get; set; }

        public string? Genre { get; set; }

        public DateTime? ReleaseYear { get; set; }

        public int? Score { get; set; }

        public string? Description { get; set; }

        /*
        //En aquest cas, es pot utilitzar el CompanyId per a referenciar la companyia associada al joc.
        //Aquesta opció pot ser útil si es vol evitar la càrrega completa de l'objecte Company quan només es necessita el seu identificador.
        // Relació amb Company (BD)
        public int CompanyId { get; set; }

        //OPCIONAL
        //Versió amb referència a l'objecte Company, permet accedir a les propietats de la companyia associada al joc.
        // Objecte relacionat(codi)
        public Company? Company { get; set; }
        */
        public Game() { }

        public Game(int id, string title, string genre, int releaseYear, int score, string description)
        {
            Id = id;
            Title = title;
            Genre = genre;
            ReleaseYear = releaseYear;
            Score = score;
            Description = description;
            //CompanyId = companyId;
        }


        public override string ToString()
        {
            return $"Id: {Id}, Title: {Title}, Genre: {Genre}, Year: {ReleaseYear}, Score: {Score}, Description: {Description}";
        }
    }
}
