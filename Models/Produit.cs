using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Eshop.Models
{
    public class Produit
    {
        [Key]
        public int Id { get; set; } // المعرف هو Id
        public byte[] produitImage { get; set; }

        // تم تحويلها لخاصية لضمان التوافق
        public string produitImageType { get; set; }
        public string NomProduit { get; set; }
        public int Quantite { get; set; }
        public string Description { get; set; }
        public int Prix { get; set; }
    }
}