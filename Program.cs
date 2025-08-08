using EFCoreDBFirstDemo.Models;
using System;
using System.Linq;

namespace ECommerceDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            using var context = new EcommerceDemoDbContext();

            while (true)
            {
                Console.WriteLine("\n===== MAIN MENU =====");
                Console.WriteLine("1. Create");
                Console.WriteLine("2. Read");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateMenu(context);
                        break;
                    case "2":
                        ReadMenu(context);
                        break;
                    case "3":
                        UpdateMenu(context);
                        break;
                    case "4":
                        DeleteMenu(context);
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }

        // CREATE MENU
        static void CreateMenu(EcommerceDemoDbContext context)
        {
            Console.WriteLine("\n=== CREATE MENU ===");
            Console.WriteLine("1. Create Category");
            Console.WriteLine("2. Create Product");
            Console.Write("Select: ");
            var subChoice = Console.ReadLine();

            if (subChoice == "1")
            {
                Console.Write("Enter category name: ");
                var name = Console.ReadLine();
                var category = new Category { Name = name };
                context.Categories.Add(category);
                context.SaveChanges();
                Console.WriteLine("Category added.");
            }
            else if (subChoice == "2")
            {
                // Show available categories
                Console.WriteLine("\nAvailable Categories:");
                var categories = context.Categories.ToList();
                if (!categories.Any())
                {
                    Console.WriteLine("No categories found. Please create a category first.");
                    return;
                }
                foreach (var cat in categories)
                {
                    Console.WriteLine($"ID: {cat.CategoryId} | Name: {cat.Name}");
                }

                Console.Write("Enter product name: ");
                var name = Console.ReadLine();
                Console.Write("Enter price: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                {
                    Console.WriteLine("Invalid price.");
                    return;
                }

                Console.Write("Enter category ID: ");
                if (!int.TryParse(Console.ReadLine(), out int categoryId))
                {
                    Console.WriteLine("Invalid category ID.");
                    return;
                }

                // Check if category exists
                var categoryExists = context.Categories.Any(c => c.CategoryId == categoryId);
                if (!categoryExists)
                {
                    Console.WriteLine($"Category ID {categoryId} does not exist. Product not added.");
                    return;
                }

                var product = new Product { Name = name, Price = price, CategoryId = categoryId };
                context.Products.Add(product);
                context.SaveChanges();
                Console.WriteLine("Product added.");
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }

        // READ MENU
        static void ReadMenu(EcommerceDemoDbContext context)
        {
            Console.WriteLine("\n=== READ MENU ===");
            Console.WriteLine("Categories:");
            foreach (var category in context.Categories)
            {
                Console.WriteLine($"ID: {category.CategoryId} | Name: {category.Name}");
            }

            Console.WriteLine("\nProducts:");
            foreach (var product in context.Products)
            {
                Console.WriteLine($"ID: {product.ProductId} | Name: {product.Name} | Price: {product.Price} | CategoryID: {product.CategoryId}");
            }
        }

        // UPDATE MENU
        static void UpdateMenu(EcommerceDemoDbContext context)
        {
            Console.WriteLine("\n=== UPDATE MENU ===");
            Console.WriteLine("1. Update Category");
            Console.WriteLine("2. Update Product");
            Console.Write("Select: ");
            var subChoice = Console.ReadLine();

            if (subChoice == "1")
            {
                Console.Write("Enter category ID to update: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Invalid ID.");
                    return;
                }

                var category = context.Categories.Find(id);
                if (category == null)
                {
                    Console.WriteLine("Category not found.");
                    return;
                }

                Console.Write("Enter new category name: ");
                category.Name = Console.ReadLine();
                context.SaveChanges();
                Console.WriteLine("Category updated.");
            }
            else if (subChoice == "2")
            {
                Console.Write("Enter product ID to update: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Invalid ID.");
                    return;
                }

                var product = context.Products.Find(id);
                if (product == null)
                {
                    Console.WriteLine("Product not found.");
                    return;
                }

                Console.Write("Enter new product name: ");
                product.Name = Console.ReadLine();
                Console.Write("Enter new price: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                {
                    Console.WriteLine("Invalid price.");
                    return;
                }
                product.Price = price;

                context.SaveChanges();
                Console.WriteLine("Product updated.");
            }
        }

        // DELETE MENU
        static void DeleteMenu(EcommerceDemoDbContext context)
        {
            Console.WriteLine("\n=== DELETE MENU ===");
            Console.WriteLine("1. Delete Category");
            Console.WriteLine("2. Delete Product");
            Console.Write("Select: ");
            var subChoice = Console.ReadLine();

            if (subChoice == "1")
            {
                Console.Write("Enter category ID to delete: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Invalid ID.");
                    return;
                }

                var category = context.Categories.Find(id);
                if (category == null)
                {
                    Console.WriteLine("Category not found.");
                    return;
                }

                context.Categories.Remove(category);
                context.SaveChanges();
                Console.WriteLine("Category deleted.");
            }
            else if (subChoice == "2")
            {
                Console.Write("Enter product ID to delete: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Invalid ID.");
                    return;
                }

                var product = context.Products.Find(id);
                if (product == null)
                {
                    Console.WriteLine("Product not found.");
                    return;
                }

                context.Products.Remove(product);
                context.SaveChanges();
                Console.WriteLine("Product deleted.");
            }
        }
    }
}
