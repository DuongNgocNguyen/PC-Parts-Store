using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Web_bh.Code;
using Web_bh.EF;
using WebMatrix.WebData;
using System.Data.Entity.Migrations;

namespace Web_bh.Controllers
{
    public class AccountController : Controller
    {
        Web_bhDbcontext db = new Web_bhDbcontext();
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }
        //Edit
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,BirthDay,Address,Tel,Email,Password")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customer).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index","Home");
            }
            return View(customer);
        }
        //Register
        public bool CheckEmail(string Email)
        {
            return db.Customers.Count(x => x.Email == Email) > 0;
        }
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register([Bind(Include = "Id,Name,BirthDay,Address,Tel,Email,Password")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                
                if(CheckEmail(customer.Email))
                {
                    ModelState.AddModelError("", "Email đã tồn tại");
                }
                else
                {
                    db.Customers.Add(customer);
                    db.SaveChanges();
                    return RedirectToAction("Login", "Account");
                    
                }
                
            }

            return View(customer);
        }
        //Login
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Customer model)
        {
            Session["cus"] = "";
            Session["cus_id"] = "";
            Session["cus_Name"] = null;
            Session["cus_Email"] = null;
            Session["cus_Password"] = "";

            if (ModelState.IsValid)
            {
                //model.Password = encty.MD5(model.Password);
                if (!db.Customers.Where(m => m.Email == model.Email).Count().Equals(0))
                {
                    if (!db.Customers.Where(m => m.Email == model.Email && m.Password == model.Password).Count().Equals(0))
                    {
                        var user_login = db.Customers.Where(m => m.Email == model.Email && m.Password == model.Password).First();

                        Session["cus"] = 1;
                        Session["cus_id"] = user_login.Id;
                        Session["cus_Name"] = user_login.Name;
                        Session["cus_Email"] = user_login.Email;
                        Session["cus_Password"] = user_login.Password;

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Mật khẩu không chính xác");
                        //ViewBag.Message = "Mật khẩu không chính xác";
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Email không tồn tại");
                    //ViewBag.Message = "Tên tài khoản không tồn tại";
                }
            }
            else
            {
                ModelState.AddModelError("", "Thông tin không chính xác");
                //ViewBag.Messgae = "Thông tin không chính xác";
            }
            return View();
        }
        public ActionResult Logout(Customer model)
        {
            Session.Abandon();
            Session.Clear();

            return RedirectToAction("Index", "Home");
        }
        //Forgot password
        [AllowAnonymous]
        public ActionResult Forgot()
        {
            return View();
        }
        [AllowAnonymous, HttpPost]
        public ActionResult Forgot(String Email)
        {
            try
            {
                var cust = db.Customers
                    .Single(x =>x.Email == Email);

                String TokenCode = Guid.NewGuid().ToString();
                var c = db.Customers.Find(Email);
                Customer customer = db.Customers.Find(cust.Id);
                customer.Password = TokenCode;
                using(Web_bhDbcontext db = new Web_bhDbcontext())
                {
                    db.Entry(customer).State = EntityState.Modified;
                    db.SaveChanges();
                }
                

                XMail.Send(Email, "Token Code", TokenCode);
                return View("Reset");
            }
            catch
            {
                ModelState.AddModelError("", "Sai thông tin user !");
                return View();
            }
        }
        [AllowAnonymous, HttpPost]
        public ActionResult Reset(String Email, String TokenCode, String NewPassword)
        {
            var cust = db.Customers
                    .Single(c => c.Email == Email && c.Password == TokenCode);

            var user = db.Customers.Find(cust.Id);
            user.Password = NewPassword;
            db.SaveChanges();
            return RedirectToAction("Login");
        }

    }
}