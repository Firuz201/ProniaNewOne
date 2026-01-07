using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Signing;
using Pronia.Contexts;
using Pronia.Helpers;
using Pronia.Models;
using Pronia.ViewModels.ProductViewModels;

namespace Pronia.Areas.Admin.Controllers;
[Area("Admin")]
  

public class ProductController(AppDbContext _context, IWebHostEnvironment _environment) : Controller
{
    public IActionResult Index()
    {
        List <ProductGetVM> vms = _context.Products.Include(x=>x.Category).Select(x=>new ProductGetVM()
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            CategoryName = x.Category.Name,
            HoverImageUrl = x.HoverImageUrl,
            Price = x.Price,
            SKU = x.SKU,
            MainImageUrl = x.MainImageUrl
        }).ToList();

        //List<ProductGetVM> vms = new();

        //foreach (var product in products) 
        //{
        //    ProductGetVM vm = new()
        //    {
        //        Id = product.Id,
        //        Name = product.Name,

        //    };

        //    vms.Add(vm);
        //}
            

        return View(vms);
    }

    [HttpGet]
    public IActionResult Create()
    {
        SendCategoriesWithViewBag();

        return View();
    }

    private void SendCategoriesWithViewBag()
    {
        var categories = _context.Categories.ToList();

        ViewBag.Categories = categories;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]

    public IActionResult Create(ProductCreateVM vm)
    {
        if (!ModelState.IsValid)
        {
            SendCategoriesWithViewBag();
            return View(vm);
        }

        //if (!ExtensionMethods.CheckType(vm.MainImage, "image"))
        if(!vm.MainImage.CheckType("image"))
        {
            ModelState.AddModelError("MainImage", "Yalniz sekil formatinda data daxil edin");
            return View(vm);
        }

        if (!vm.MainImage.CheckSize(2))
        {
            ModelState.AddModelError("MainImage", "File is too big!");
            return View(vm);
        }

        if (!vm.HoverImage.CheckType("image"))
        {
            ModelState.AddModelError("HoverImage", "Yalniz sekil formatinda data daxil edin");
            return View(vm);
        }

        if (!vm.HoverImage.CheckSize(2))
        {
            ModelState.AddModelError("HoverImage", "File is too big!");
            return View(vm);
        }

        var isExistCategory = _context.Categories.Any(x => x.Id == vm.CategoryId);

        if (!isExistCategory)
        {
            SendCategoriesWithViewBag();
            ModelState.AddModelError("CategoryId", "This category isn't available");
            return View(vm);
        }

        //string mainImageUniqueName = Guid.NewGuid().ToString() + vm.MainImage.FileName;

        //string mainImagePath = Path.Combine(_environment.WebRootPath, "assets", "images", "website-images", mainImageUniqueName);

        //using FileStream mainImageStream = new FileStream(mainImagePath, FileMode.OpenOrCreate);

        //vm.MainImage.CopyTo(mainImageStream);



        string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images", "website-images");

        string mainImageUniqueName = vm.MainImage.SaveFile(folderPath);
        string hoverImageUniqueName = vm.HoverImage.SaveFile(folderPath);


        Product product = new Product()
        {
            Name = vm.Name,
            Description = vm.Description,
            SKU = vm.SKU,
            CategoryId = vm.CategoryId,
            Price = vm.Price,
            MainImageUrl = mainImageUniqueName,
            HoverImageUrl = hoverImageUniqueName,
        };


        _context.Products.Add(product);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Update(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
            return NotFound();

        SendCategoriesWithViewBag();

        ProductUpdateVM vm = new()
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            CategoryId = product.CategoryId,
            Price = product.Price,
            SKU= product.SKU,

        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(ProductUpdateVM vm)
    {
        
        if (!ModelState.IsValid)
        {
            SendCategoriesWithViewBag();
            return View(vm);
        }

        var existProduct = _context.Products.Find(vm.Id);

        if(existProduct is null)
        {
            return NotFound();
        }

        var isExistCategory = _context.Categories.Any(x=>x.Id==vm.CategoryId);

        if (!isExistCategory)
        {
            SendCategoriesWithViewBag();
            ModelState.AddModelError("CategoryId", "This category is unavailable");
            return View(vm);
        }

        if (!vm.MainImage?.CheckType("image") ?? false)
        {
            ModelState.AddModelError("MainImage", "Yalniz sekil formatinda data daxil edin");
            return View(vm);
        }

        if (!vm.MainImage?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("MainImage", "File is too big!");
            return View(vm);
        }

        if (!vm.HoverImage?.CheckType("image") ?? false)
        {
            ModelState.AddModelError("HoverImage", "Yalniz sekil formatinda data daxil edin");
            return View(vm);
        }

        if (!vm.HoverImage?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("HoverImage", "File is too big!");
            return View(vm);
        }

        existProduct.Name = vm.Name;
        existProduct.Description = vm.Description;
        existProduct.SKU = vm.SKU;
        existProduct.CategoryId = vm.CategoryId;
        existProduct.Price = vm.Price;
        string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images", "website-images");


        if (vm.MainImage is { })
        {
            string newMainImageName = vm.MainImage.SaveFile(folderPath);

            if (System.IO.File.Exists(Path.Combine(folderPath, existProduct.MainImageUrl)))
                System.IO.File.Delete(Path.Combine(folderPath, existProduct.MainImageUrl));

            existProduct.MainImageUrl = newMainImageName;

        }

        if (vm.HoverImage is { })
        {
            string newHoverImageName = vm.HoverImage.SaveFile(folderPath);
            if (System.IO.File.Exists(Path.Combine(folderPath, existProduct.HoverImageUrl)))
                System.IO.File.Delete(Path.Combine(folderPath, existProduct.HoverImageUrl));

            existProduct.HoverImageUrl= newHoverImageName;
        }
 

        _context.Products.Update(existProduct);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var product = _context.Products.Find(id);

        if (product is null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        _context.SaveChanges();

        string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images", "website-images");


        if (System.IO.File.Exists(Path.Combine(folderPath, product.MainImageUrl)))
            System.IO.File.Delete(Path.Combine(folderPath, product.MainImageUrl));

        if (System.IO.File.Exists(Path.Combine(folderPath, product.HoverImageUrl)))
            System.IO.File.Delete(Path.Combine(folderPath, product.HoverImageUrl));

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Detail (int id)
    {
        var product = _context.Products.Select(x => new ProductGetVM()
        {
            Id = x.Id,
            CategoryName = x.Category.Name,
            Description = x.Description,
            Name = x.Name,
            HoverImageUrl = x.HoverImageUrl,
            MainImageUrl = x.MainImageUrl,
            Price = x.Price,
            SKU = x.SKU,
            TagNames = x.ProductTags.Select(x => x.Tag.Name).ToList()
        }).FirstOrDefault(x => x.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }
}
