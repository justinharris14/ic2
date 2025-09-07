using System;
using System.Collections.Generic;
using System.Globalization;

namespace ProductInventory
{
  
    public record Product(string Name, decimal Price);


    public class InventoryManager
    {
        private readonly Dictionary<int, Product> products = new();


        public IReadOnlyDictionary<int, Product> Products => products;

        public InventoryManager()
        {
            SeedProducts();
        }


        private void SeedProducts()
        {

            products[101] = new Product("Laptop", 5000m);


            products[102] = new Product("JBL Speaker", 8000m);
            products[103] = new Product("Tablet", 2300m);

            products[104] = new Product("Smartphone", 7500m);
            products[105] = new Product("Headphones", 1200m);
            products[106] = new Product("Keyboard", 450m);
            products[107] = new Product("Mouse", 350m);
            products[108] = new Product("Monitor", 2200m);
            products[109] = new Product("External HDD", 1500m);
            products[110] = new Product("Router", 900m);
        }

        public bool AddProduct(int id, string name, decimal price)
        {
            if (products.ContainsKey(id))
            {

            }
            return false;
            products[id] = new Product(name, price);
            return true;
        }

        public bool UpdateProduct(int id, string name, decimal price)
        {
            if (!products.ContainsKey(id)) return false;
            products[id] = new Product(name, price);
            return true;
        }

        public bool DeleteProduct(int id)

        {
            return products.Remove(id);
        }

        public Product? SearchProduct(int id)
        {
            products.TryGetValue(id, out var product);
            return product;
        }

        public IEnumerable<KeyValuePair<int, Product>> GetAllProducts()
        {
            foreach (var kv in products)
                yield return kv;
        }
    }


    class Program
    {
        static void Main()
        {
            var manager = new InventoryManager();
            Console.WriteLine("=== Product Inventory System (Dictionary<int, Product>) ===\n");

            while (true)
            {
                PrintMenu();
                Console.Write("Choose an option: ");
                var choice = Console.ReadLine()?.Trim();


                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        DisplayAll(manager);
                        break;
                    case "2":
                        DisplayLineByLine(manager);
                        break;
                    case "3":
                        AddProductInteractive(manager);
                        break;
                    case "4":
                        UpdateProductInteractive(manager);
                        break;
                    case "5":
                        SearchInteractive(manager);
                        break;
                    case "6":
                        DeleteInteractive(manager);
                        break;
                    case "7":
                        Console.WriteLine("Exiting. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice — try again.\n");
                        break;
                }
            }
        }


        static void PrintMenu()
        {
            Console.WriteLine("1. Display all products (table)");
            Console.WriteLine("2. Display products one line at a time");
            Console.WriteLine("3. Add product");
            Console.WriteLine("4. Update product");

            Console.WriteLine("5. Search product by ID");
            Console.WriteLine("6. Delete product");

            Console.WriteLine("7. Exit\n");
        }

        static void DisplayAll(InventoryManager manager)
        {
            Console.WriteLine("ID\tName\t\tPrice (R)");
            Console.WriteLine("-------------------------------------");
            foreach (var kv in manager.GetAllProducts())
            {
                var id = kv.Key;
                var p = kv.Value;
                Console.WriteLine($"{id}\t{p.Name}\t\t{p.Price}");
            }
            Console.WriteLine();
        }

        static void DisplayLineByLine(InventoryManager manager)
        {
            foreach (var kv in manager.GetAllProducts())
            {
                var id = kv.Key;
                var p = kv.Value;

                Console.WriteLine($"ProductID: {id}");
                Console.WriteLine($"  Name : {p.Name}");
                Console.WriteLine($"  Price: R{p.Price}\n");
            }
        }

        static void AddProductInteractive(InventoryManager manager)
        {
            Console.Write("Enter new ProductID (integer): ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid ProductID. Aborting.\n");
                return;
            }

            if (manager.SearchProduct(id) != null)
            {
                Console.WriteLine($"A product with ID {id} already exists. Use update instead.\n");
                return;
            }

            Console.Write("Enter product name: ");
            var name = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Enter price (numbers only, e.g. 299.99): ");
            if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                Console.WriteLine("Invalid price. Aborting.\n");
                return;
            }

            manager.AddProduct(id, name, price);
            Console.WriteLine("Product added successfully.\n");
        }

        static void UpdateProductInteractive(InventoryManager manager)
        {
            Console.Write("Enter ProductID to update: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid ProductID. Aborting.\n");
                return;
            }

            var existing = manager.SearchProduct(id);
            if (existing == null)
            {
                Console.WriteLine($"No product found with ID {id}.\n");
                return;
            }

            Console.WriteLine($"Current name: {existing.Name}");
            Console.Write("New name (leave blank to keep): ");
            var nameInput = Console.ReadLine();
            var newName = string.IsNullOrWhiteSpace(nameInput) ? existing.Name : nameInput.Trim();

            Console.WriteLine($"Current price: {existing.Price}");
            Console.Write("New price (leave blank to keep): ");
            var priceInput = Console.ReadLine();
            decimal newPrice;
            if (string.IsNullOrWhiteSpace(priceInput))
            {
                newPrice = existing.Price;
            }
            else if (!decimal.TryParse(priceInput, NumberStyles.Number, CultureInfo.InvariantCulture, out newPrice))
            {
                Console.WriteLine("Invalid price. Aborting.\n");
                return;
            }

            manager.UpdateProduct(id, newName, newPrice);
            Console.WriteLine("Product updated successfully.\n");
        }

        static void SearchInteractive(InventoryManager manager)
        {
            Console.Write("Enter ProductID to search: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid ProductID.\n");
                return;
            }

            var p = manager.SearchProduct(id);
            if (p == null)
            {
                Console.WriteLine("Product not found.\n");
            }
            else
            {
                Console.WriteLine($"Found product: ID={id}, Name={p.Name}, Price=R{p.Price}\n");
            }
        }

        static void DeleteInteractive(InventoryManager manager)
        {
            Console.Write("Enter ProductID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid ProductID.\n");
                return;
            }

            if (manager.DeleteProduct(id))
            {
                Console.WriteLine("Product deleted successfully.\n");
            }
            else
            {
                Console.WriteLine("No product found with that ID.\n");
            }
        }
    }
}
