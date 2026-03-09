using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace sifirdan.Models
{
    public class Kategori
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(200)]
        public string Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<Kitap>? Kitaplar { get; set; }
    }
}