using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Web_bh.EF;

using Web_bh.Code;
namespace Web_bh.Controllers
{
    public class ProductController : Controller
    {
        Web_bhDbcontext db = new Web_bhDbcontext();
        // GET: Product
        public ActionResult Index()
        {
            return View(db.Products.ToList());
        }
        public ActionResult Detail(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }
        public List<Product> ListProductNew()
        {
            return db.Products.Where(x => x.Hotdeal == true).ToList();
        }
        public ActionResult NewProduct(/*int? id*/)
        {
            //if (id == null)
            //{
            //    return View(db.Products.Where(x=>x.Group_Product==1).OrderByDescending(x => x.Date).Take(5).ToList());
            //}
            //else
            //{
            //    List<Product> pro = db.Products.Where(x => x.Group_Product == id).ToList();

            //    return View(pro.OrderByDescending(x => x.Date).Take(6).ToList());
            //}
            return View(db.Products.ToList());
        }

        public ActionResult Store(string searchString)
        {
            if (!String.IsNullOrEmpty(searchString))
            {
                return View(db.Products.Where(x => x.Name.Contains(searchString)));
            }
            return View(db.Products.ToList());
        }
        public ActionResult HotDeal()
        {
            return View(db.Products.Where(x=>x.Hotdeal==true).ToList());
        }
        public ActionResult TopSell()
        {
            return View(db.Products.ToList());
        }
        public List<Product> Laptop()
        {
            return db.Products.Where(x => x.Group_Product == 1).ToList();
        }
        public ActionResult ListLaptop()
        {
            return View(Laptop());
        }
        public ActionResult checkbox(string name)
        {
            if (name == "VGA")
            {
                return View(db.Products.Where(x => x.Group_Product == 1).ToList());
            };
            if (name == "Laptop")
            {
                return View(Laptop());
            };
            
            return View();
        }
    }
}