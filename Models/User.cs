using System;
using System.ComponentModel.DataAnnotations;

namespace MoshaverApp.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Range(1, 150)]
        public int Age { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.Now;
    }
}
