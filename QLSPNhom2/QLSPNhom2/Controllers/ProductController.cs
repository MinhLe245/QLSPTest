    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using QLSPNhom2.DTO;
    using QLSPNhom2.Models;
    using QLSPNhom2.ViewModel;

    namespace QLSPNhom2.Controllers
    {
        public class ProductController : Controller
        {
            private readonly AppDbContext _context;
            private readonly IWebHostEnvironment _environment;

            public ProductController(AppDbContext context, IWebHostEnvironment environment)
            {
                _context = context;
                _environment = environment;
            }
        public IActionResult Index(string keyWord = "", long categoryId = 0, int pageSize = 6, int pageIndex = 1)
        {
            IQueryable<Product> ls = _context.Products.Include(p => p.Category);

            if (!string.IsNullOrEmpty(keyWord))
            {
                var lowerKey = keyWord.ToLower();
                ls = ls.Where(p => p.Name.ToLower().Contains(lowerKey));
            }


            if (categoryId > 0)
                ls = ls.Where(p => p.IdCategory == categoryId);

            var model = new ProductViewModel
            {
                KeyWord = keyWord,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalItem = ls.Count(),
                Products = ls.OrderBy(p => p.Id)
                             .Skip((pageIndex - 1) * pageSize)
                             .Take(pageSize)
                             .Select(p => new ProductDTO
                             {
                                 Id = p.Id,
                                 Name = p.Name,
                                 Price = p.Price,
                                 Quantity = p.Quantity,
                                 ManuDate = p.ManuDate,
                                 Avatar = p.Avatar,
                                 IdCategory = p.IdCategory,
                                 NameCategory = p.Category.Name
                             }).ToList(),
                Categories = _context.Categories
                                     .OrderBy(c => c.Name)
                                     .Select(c => new CategoryDTO { Id = c.Id, Name = c.Name })
                                     .ToList()
            };

            return View(model);
        }




        [HttpPost]
        public IActionResult Create(ProductViewModel model)
        {
            var product = new Product
            {
                Name = model.Request.Name,
                IdCategory = model.Request.IdCategory,
                Price = model.Request.Price,
                Quantity = model.Request.Quantity,
                ManuDate = model.Request.ManuDate,
               
                
            };

            if (model.Request.FormFileAvatar != null)
            {
                var folder = Path.Combine(_environment.WebRootPath, "images");
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Request.FormFileAvatar.FileName);
                var fullFileName = Path.Combine(folder, fileName);

                using (var fileStream = new FileStream(fullFileName, FileMode.Create))
                {
                    model.Request.FormFileAvatar.CopyTo(fileStream);
                }

                product.Avatar = $"/images/{fileName}";
            }

            _context.Products.Add(product);
            _context.SaveChanges();

            // Nếu gọi bằng AJAX trả về JSON
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { success = true });

            // Nếu không phải AJAX vẫn redirect bình thường
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
            public IActionResult Update(int id)
                {
                var prod = _context.Products
                .Where(e => e.Id == id)
                .Select(e => new ProductDTO
                {
                    Id = e.Id,
                    Name = e.Name,
                    Price = e.Price,
                    Quantity = e.Quantity,
                    Avatar = e.Avatar,
                    ManuDate = e.ManuDate,
                    IdCategory = e.IdCategory,
                    NameCategory = e.Category.Name,
                    

                })
                .FirstOrDefault();

            if (prod == null)
            {
                return NotFound();
            }
            var productViewModel = new ProductViewModel
            {
                Response = prod,
                Request = new ProductDTO
                {
                    Id = prod.Id,
                    Name = prod.Name,
                    Price = prod.Price,
                    Quantity = prod.Quantity,
                    Avatar = prod.Avatar,
                    ManuDate = prod.ManuDate,
                    IdCategory = prod.IdCategory,
                     
                },
                Categories = _context.Categories
                    .Select(c => new CategoryDTO { Id = c.Id, Name = c.Name })
                    .ToList()
            };



            return View(productViewModel);
        }
        [HttpPost]
        public IActionResult Update(ProductViewModel model)
        {
            var prod = _context.Products.FirstOrDefault(e => e.Id == model.Request.Id);
            if (prod != null)
            {
                prod.Name = model.Request.Name;
                prod.Price = model.Request.Price;
                prod.Quantity = model.Request.Quantity;
                prod.ManuDate = model.Request.ManuDate;
                prod.IdCategory = model.Request.IdCategory;

                if (model.Request.FormFileAvatar != null && model.Request.FormFileAvatar.Length > 0)
                {
                    var folder = Path.Combine(_environment.WebRootPath, "images");
                    Directory.CreateDirectory(folder);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Request.FormFileAvatar.FileName);
                    var fullFileName = Path.Combine(folder, fileName);

                    using (var fileStream = new FileStream(fullFileName, FileMode.Create))
                    {
                        model.Request.FormFileAvatar.CopyTo(fileStream);
                    }

                    prod.Avatar = $"/images/{fileName}";
                }

                _context.SaveChanges();
                TempData["Message"] = "Cập nhật thành công!";
            }
            return RedirectToAction("Index");
        }


        [HttpGet]
            public IActionResult Delete(int id)
            {
            var prod = _context.Products
                .Where(e => e.Id == id)
                .Select(e => new ProductDTO
                {
                    Id = e.Id,
                    Name = e.Name,
                    Price = e.Price,
                    Quantity = e.Quantity,
                    Avatar = e.Avatar,
                    ManuDate = e.ManuDate,
                    IdCategory = e.IdCategory,
                    NameCategory = e.Category.Name
                })
                .FirstOrDefault();

            if (prod == null)
            {
                return NotFound();
            }

            var productViewModel = new ProductViewModel();
            productViewModel.Response = prod;

            return View(productViewModel);
            }

        [HttpPost]
        public IActionResult Delete(ProductViewModel model)
        {
            var prod = _context.Products.FirstOrDefault(e => e.Id == model.Request.Id);
            if (prod != null)
            {
                _context.Products.Remove(prod);
                _context.SaveChanges();
                TempData["Message"] = "Xóa thành công!";
            }
            return RedirectToAction("Index");
        }


    }
}
