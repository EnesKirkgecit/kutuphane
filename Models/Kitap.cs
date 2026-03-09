using System;
using System.ComponentModel.DataAnnotations;

namespace sifirdan.Models
{
    public class Kitap
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string KitapAdi { get; set; }

        [Required]
        [StringLength(100)]
        public string Yazar { get; set; }

        public int SayfaSayisi { get; set; }

        public int BasimYili { get; set; }

        public int KategoriId { get; set; }

        public Kategori Kategori { get; set; }
    }
}