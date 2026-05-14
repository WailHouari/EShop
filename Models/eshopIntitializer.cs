using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.IO;

namespace Eshop.Models
{
    public class eshopIntitializer: DropCreateDatabaseIfModelChanges<eshopContext>
    {
        protected override void Seed(eshopContext context)
        {
            base.Seed(context);
            var productLit = new List<Produit>
            {
                new Produit
                {
                    NomProduit="Iphone 12",
                    Quantite= 10,
                    Description= "is good iphone 12",
                    Prix=20,
                    produitImage=getFileBytes("\\images\\iphone12.jpeg"),
                    produitImageType="image/jpeg"
                },
                 new Produit
                {
                    NomProduit="Iphone 13",
                    Quantite= 10,
                    Description= "is good iphone 13",
                    Prix=20,
                    produitImage=getFileBytes("\\images\\iphone13.jpeg"),
                    produitImageType="image/jpeg"
                },
                 new Produit
                {
                    NomProduit="Iphone 14",
                    Quantite= 10,
                    Description= "is good iphone 14",
                    Prix=20,
                    produitImage=getFileBytes("\\images\\iphone14.jpeg"),
                    produitImageType="image/jpeg"
                }
            };
            productLit.ForEach(p => context.Produits.Add(p));
            context.SaveChanges();
        }

        private byte[] getFileBytes(string path)
        {
            FileStream fileOnDisk = new FileStream(
                HttpRuntime.AppDomainAppPath + path,
                FileMode.Open);

            byte[] fileBytes;

            using (BinaryReader br = new BinaryReader(fileOnDisk))
            {
                fileBytes = br.ReadBytes((int)fileOnDisk.Length);
            }

            return fileBytes;
        }
    }
}