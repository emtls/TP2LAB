using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TP2LAB.Models;

namespace TP2LAB.Controllers
{
    public class DatabaseController : Controller
    {
        private static List<DatabaseModel> databases = new List<DatabaseModel>
        {
            new DatabaseModel { Id = 1, Name = "PostgreSQL", Version = 15.2, SizeMB = 512, Description = "Объектно-реляционная СУБД", SupportsJson = true },
            new DatabaseModel { Id = 2, Name = "MySQL", Version = 8.0, SizeMB = 380, Description = "Популярная СУБД с открытым кодом", SupportsJson = true },
            new DatabaseModel { Id = 3, Name = "SQLite", Version = 3.42, SizeMB = 45, Description = "Лёгкая встраиваемая СУБД", SupportsJson = false }
        };

        private static int nextId = 4;

        public ActionResult Index()
        {
            TempData["UseInternalHelper"] = true;
            return View(databases);
        }

        public ActionResult Details(int id)
        {
            var db = databases.Find(d => d.Id == id);
            if (db == null) return HttpNotFound();
            return View(db);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(DatabaseModel model)
        {
            if (ModelState.IsValid)
            {
                model.Id = nextId++;
                databases.Add(model);
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult Edit(int id)
        {
            var db = databases.Find(d => d.Id == id);
            if (db == null) return HttpNotFound();
            return View(db);
        }

        [HttpPost]
        public ActionResult Edit(DatabaseModel model)
        {
            if (ModelState.IsValid)
            {
                var index = databases.FindIndex(d => d.Id == model.Id);
                if (index != -1)
                {
                    databases[index] = model;
                }
                return RedirectToAction("Index");
            }
            return View(model);
        }
    }
}