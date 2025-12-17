using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurrantProject.Context;
using RestaurrantProject.Models;
using RestaurrantProject.ViewModels;
using System.Threading.Tasks;

namespace RestaurrantProject.Controllers
{
    public class ItemsController : Controller
    {
        MyContext _context;
        private readonly IWebHostEnvironment _env;


        public ItemsController(MyContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        [Route("AllItems")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.Items.Include(x => x.category).ToListAsync();
            return View(items);
        }

        public async Task<IActionResult> Create()
        {
            var cats = await _context.Categories.ToListAsync();
            CrtItemVM crtItemVM = new CrtItemVM()
            {
                categories = new SelectList(cats, "Id", "Name")
            };
            return View(crtItemVM);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CrtItemVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", vm.CategoryID);
                return View(vm);
            }

            string? imagePath = null;

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                string uploadFolder = Path.Combine(_env.WebRootPath, "PrdPhotos");

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.ImageFile.FileName);
                string filePath = Path.Combine(uploadFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ImageFile.CopyToAsync(fileStream);
                }

                imagePath = "/PrdPhotos/" + fileName;
            }

            Item item = new Item
            {
                Name = vm.Name,
                Price = vm.Price,
                Description = vm.Description,
                CategoryID = vm.CategoryID,
                ImagePath = imagePath
            };

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(GetAll));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
                return NotFound();

            // delete image for storage space
            if (!string.IsNullOrEmpty(item.ImagePath))
            {
                string path = Path.Combine(_env.WebRootPath, item.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            item.IsDeleted = true;  // keep row in DB
            await _context.SaveChangesAsync();

            return RedirectToAction("GetAll");
        }


        public async Task<IActionResult> Update(int id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var old = await _context.Items.FirstOrDefaultAsync( x => x.Id == id);
            if(old == null)
            {
                return NotFound();
            }
            
            var ViewModel = new UpdateItemVM()
            {
                Id = old.Id,
                Name = old.Name,
                Description = old.Description,
                Price = old.Price,
                CategoryID = old.CategoryID,
                categories = await GetCategoriesSelectList()
            };
            return View(ViewModel);
        }

        [HttpPost]
        
        public async Task<IActionResult> Edit(int id, UpdateItemVM vm)
        {
            if (id != vm.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", vm.CategoryID);
                return View(vm);
            }

            var product = await _context.Items.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            // --- Handle Image Upload ---
            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                string uploadFolder = Path.Combine(_env.WebRootPath, "PrdPhotos");

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                // delete old image
                if (!string.IsNullOrEmpty(product.ImagePath))
                {
                    string oldImagePath = Path.Combine(_env.WebRootPath, product.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                        System.IO.File.Delete(oldImagePath);
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.ImageFile.FileName);
                string filePath = Path.Combine(uploadFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ImageFile.CopyToAsync(fileStream);
                }

                product.ImagePath = "/PrdPhotos/" + fileName;
            }

            // --- Update other fields ---
            product.Name = vm.Name;
            product.Description = vm.Description;
            product.Price = vm.Price;
            product.IsAvailable = vm.IsAvailable;
            product.CategoryID = vm.CategoryID;
            product.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(GetAll));
        }
        private async Task<SelectList> GetCategoriesSelectList()
        {
            var Cats = await _context.Categories.ToListAsync();
            return new SelectList(Cats, "Id", "Name");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.Items
                .Include(x => x.category)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (item == null)
                return NotFound();

            return View(item);
        }
    }
}
