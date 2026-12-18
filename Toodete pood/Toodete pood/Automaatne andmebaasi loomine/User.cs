using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Automaatne_andmebaasi_loomine
{
    [Index(nameof(Email), IsUnique = true)]
    public class Kasutaja
    {
        public int Id { get; set; }
        public string Nimi { get; set; } = string.Empty;
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;
        public string ParoolHash { get; set; } = string.Empty;
        public string Roll { get; set; } = string.Empty; // "admin" või "kasutaja"
        public string Telefon { get; set; } = string.Empty;
        public string Aadress { get; set; } = string.Empty;
        public bool Blokeeritud { get; set; }   // blokeeritud konto ei saa sisse logida
    }
}
