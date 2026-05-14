using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Eshop.Models;
using System.IO;

namespace Eshop.Controllers
{
    public class ProduitsController : Controller
    {
        private eshopContext db = new eshopContext();

        // GET: Produits
        public ActionResult Index()
        {
            return View(db.Produits.ToList());
        }

        // GET: Produits/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Produit produit = db.Produits.Find(id);
            if (produit == null)
            {
                return HttpNotFound();
            }
            return View(produit);
        }

        // GET: Produits/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Produits/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,NomProduit,Quantite,Description,Prix")] Produit produit, HttpPostedFileBase upload)
        {
            if (ModelState.IsValid)
            {
                if (upload != null && upload.ContentLength > 0)
                {
                    produit.produitImageType = upload.ContentType;
                    using (var reader = new BinaryReader(upload.InputStream))
                    {
                        produit.produitImage = reader.ReadBytes(upload.ContentLength);
                    }
                }

                db.Produits.Add(produit);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(produit);
        }

        // GET: Produits/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Produit produit = db.Produits.Find(id);
            if (produit == null)
            {
                return HttpNotFound();
            }
            return View(produit);
        }

        // POST: Produits/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,NomProduit,Quantite,Description,Prix")] Produit produit, HttpPostedFileBase upload)
        {
            if (ModelState.IsValid)
            {
                if (upload != null && upload.ContentLength > 0)
                {
                    produit.produitImageType = upload.ContentType;
                    using (var reader = new BinaryReader(upload.InputStream))
                    {
                        produit.produitImage = reader.ReadBytes(upload.ContentLength);
                    }
                }
                else
                {
                    var existingProduit = db.Produits.AsNoTracking().FirstOrDefault(p => p.Id == produit.Id);
                    if (existingProduit != null)
                    {
                        produit.produitImage = existingProduit.produitImage;
                        produit.produitImageType = existingProduit.produitImageType;
                    }
                }

                db.Entry(produit).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(produit);
        }

        // GET: Produits/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Produit produit = db.Produits.Find(id);
            if (produit == null)
            {
                return HttpNotFound();
            }
            return View(produit);
        }

        // POST: Produits/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Produit produit = db.Produits.Find(id);
            db.Produits.Remove(produit);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public FileContentResult GetImage(int id)
        {
            Produit p = db.Produits.Find(id);
            if (p != null && p.produitImage != null)
            {
                string contentType = string.IsNullOrEmpty(p.produitImageType) ? "image/jpeg" : p.produitImageType;
                return File(p.produitImage, contentType);
            }
            return null;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}