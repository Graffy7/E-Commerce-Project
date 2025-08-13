using BestStoreMVC.Models;
using BestStoreMVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.ComponentModel;

namespace BeststoreMvc.Controllers
{
    [Authorize(Roles ="admin")]
    [Route("/Admin/{action=Index}/{id?}")]
    public class ProductController : Controller
    {
        private readonly ApplicationDBcontext context;
        private readonly IWebHostEnvironment environment;
        private readonly int Pagesize=5;
        public ProductController(ApplicationDBcontext context, IWebHostEnvironment environment)
        {

            this.context = context;
            this.environment = environment;

        }
        public IActionResult Index(int PageIndex,String? search,string? coloumn,string orderBy)
        {

            IQueryable<Product> query = context.products;

            //search functionality
            if (search != null) 
            {
            
                query=query.Where(p=>p.Name.Contains(search) || p.Brand.Contains(search));
            
            }

            // sort functionality
            string[] validcoloumn = { "Id", "Name", "Brand", "Category", "Price", "CreateAt"};
            string[] validOrderby = { "desc", "asc" };

            if (!validcoloumn.Contains(coloumn)) 
            {
                coloumn = "Id";
            
            }

            if (!validOrderby.Contains(orderBy)) 
            {
            
                orderBy = "desc";
            
            }
            if (coloumn == "Id")
            {

                if (orderBy == "asc")
                {

                    query = query.OrderBy(p => p.Id);
                }


                else
                {

                    query = query.OrderByDescending(p => p.Id);

                }

            }

            else if (coloumn == "Name") 
            {

                if (orderBy == "asc") 
                {

                    query = query.OrderBy(p => p.Name);
                }
            
           
            else 
            {

                query = query.OrderByDescending(p => p.Name);

            }

            }

            else if (coloumn == "Brand")
            {

                if (orderBy == "asc")
                {

                    query = query.OrderBy(p => p.Brand);
                }

                else
                  {

                     query = query.OrderByDescending(p => p.Brand);
                  }


            }

            else if (coloumn == "Category")
            {

                if (orderBy == "asc")
                {

                    query = query.OrderBy(p => p.Category);
                }

                else
                {

                    query = query.OrderByDescending(p => p.Category);
                }


            }
            else if (coloumn == "Price")
            {

                if (orderBy == "asc")
                {

                    query = query.OrderBy(p => p.Price);
                }

                else
                {

                    query = query.OrderByDescending(p => p.Price);
                }


            }

            else if (coloumn == "CreateAt")
            {

                if (orderBy == "CreateAt")
                {

                    query = query.OrderBy(p => p.CreateAt);
                }

                else
                {

                    query = query.OrderByDescending(p => p.CreateAt);
                }


            }



            //pagination file

            if (PageIndex < 1)
            {

                PageIndex = 1;

            }

            //total number of pages

            //totalnumber of products
            decimal count=query.Count();

            //total number of pages
            int totalpages = (int)Math.Ceiling(count / Pagesize);

            // read the product  of the requested page 
            query = query.Skip((PageIndex - 1) * Pagesize).Take(Pagesize);


              var Products = query.ToList();

            ViewData["PageIndex"] = PageIndex;
            ViewData["totalpages"] = totalpages;
            ViewData["Search"] = search ?? "";
            ViewData["coloumn"] = coloumn;
            ViewData["OrderBy"] = orderBy;


            return View(Products);
        }
        public IActionResult Create() 
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProductDto productdto)
        {

            if(productdto.ImageFile==null)
            {
                ModelState.AddModelError("ImageFile", "The Image file Required ");
            }
            if (!ModelState.IsValid) 
            {
                return View(productdto);

            }
            //save the Image

            String Newfile = DateTime.Now.ToString("yyyyMMddmmssfff");
            Newfile += Path.GetExtension(productdto.ImageFile!.FileName);


            string imagefullpath = environment.WebRootPath + "/products/" + Newfile;
            using (var stream = System.IO.File.Create(imagefullpath)) 
            {
                productdto.ImageFile.CopyTo(stream);
            
            }
            //save the product to database

            Product product = new Product()
            {

                Name = productdto.Name,
                Brand = productdto.Brand,
                Category = productdto.Category,
                Price = productdto.Price,
                Description = productdto.Description,
                Image=Newfile,
                CreateAt = DateTime.Now,
            };
            context.products.Add(product);
            context.SaveChanges();
            
            return RedirectToAction("Index","Product");
            
            
           
        }
        public ActionResult Edit(int id)
        {
            var product = context.products.Find(id);
            if (product == null)
            {
                return RedirectToAction("Index", "Product");

            }

            var productDto = new ProductDto()
            {
                Name = product.Name,
                Brand = product.Brand,
                Category = product.Category,
                Price = product.Price,
                Description = product.Description,
            };

            ViewData["ProductId"] = product.Id;
            ViewData["ImageFile"] = product.Image;
            ViewData["CreateAt"]= product.CreateAt.ToString("MM/dd/yyyy");
            return View(productDto); 

        }
        [HttpPost]
        public ActionResult Edit(int id,ProductDto productDto) 
        {

            var product = context.products.Find(id);
            if (product == null) 
            {
                return RedirectToAction("Index", "Product");
            
            }
            if (!ModelState.IsValid) 
            {


                ViewData["ProductId"] = product.Id;
                ViewData["ImageFile"] = product.Image;
                ViewData["CreateAt"] = product.CreateAt.ToString("MM/dd/yyyy");
                return View(productDto);
            
            }
            //Update tyhe IMagew file
            string newfilename= product.Image;
            if (productDto.ImageFile != null) 
            {

                newfilename = DateTime.Now.ToString("yyyyMMddmmssfff");
                newfilename = Path.GetExtension(productDto.ImageFile.FileName);

                string imagefullpath = environment.WebRootPath + "/products/" + newfilename;
                using (var stream = System.IO.File.Create(imagefullpath)) 
                {

                    productDto.ImageFile.CopyTo(stream);

                }

                //Delete the old Image
                string OldfileIMage= environment.WebRootPath + "/products/" + product.Image;
                System.IO.File.Delete(imagefullpath);


            }

                //Update the Product in the Database

            product.Name=productDto.Name;
            product.Brand = productDto.Brand;
            product.Category = productDto.Category;
            product.Price= productDto.Price;
            product.Description= productDto.Description;
            product.Image = newfilename;

            context.SaveChanges();
            return RedirectToAction("Index","Product");



        }
        public IActionResult Delete(int id) 
        {

            var product = context.products.Find(id);
            if (product == null)
            {
                return RedirectToAction("Index", "Product");

            }

            string imagefullpath = environment.WebRootPath + "/products/" + product.Image;
            System.IO.File.Delete(imagefullpath);

            context.products.Remove(product);
            context.SaveChanges(true);

            return RedirectToAction("Index", "product");

        }
        
    }
                    
                    
}







            
          
        
        
        

