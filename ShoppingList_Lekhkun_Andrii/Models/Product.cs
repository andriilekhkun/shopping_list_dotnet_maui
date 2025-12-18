using System.Xml.Linq;

namespace ShoppingList_Lekhkun_Andrii.Models
{
    public class Product
    {
        private static readonly string _dataFolder = Path.Combine(
            Directory.GetParent(
                Directory.GetParent(AppContext.BaseDirectory)!.Parent!.FullName
            )!.Parent!.FullName,
            "CustomFiles"
        );

        private static readonly string _categoriesFilePath = Path.Combine(_dataFolder, "categories.xml");
        private static readonly string _shoppingListFilePath = Path.Combine(_dataFolder, "shoppingList.xml");

        public string Id { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public string Shop { get; set; }
        public string Amount { get; set; }
        public bool IsBought { get; set; }
        public bool IsOptional { get; set; }

        public string CategoryName { get; set; }


        public Product()
        {
            Id = Guid.NewGuid().ToString();
            Name = string.Empty;
            Unit = string.Empty;
            Shop = string.Empty;
            Amount = "0";
            IsBought = false;
            IsOptional = true;

            CategoryName = string.Empty;
        }

        public void SaveToShoppingList()
        {
            var shoppingListDoc = XDocument.Load(_shoppingListFilePath);

            var newProduct = new XElement("Product",
                new XAttribute("Id", Id),
                new XAttribute("Name", Name),
                new XAttribute("Unit", Unit),
                new XAttribute("Shop", Shop),
                new XAttribute("Amount", Amount),
                new XAttribute("IsOptional", IsOptional),
                new XAttribute("CategoryName", CategoryName));

            var existProduct = shoppingListDoc.Root!.Elements("Product")
                .FirstOrDefault(product => product.Attribute("Id")!.Value == newProduct.Attribute("Id")!.Value);

            if (existProduct != null)
            {
                existProduct.SetAttributeValue("Name", Name);
                existProduct.SetAttributeValue("Amount", Amount);
                existProduct.SetAttributeValue("Unit", Unit);
                existProduct.SetAttributeValue("Shop", Shop);
                existProduct.SetAttributeValue("IsOptional", IsOptional);
            } else
                shoppingListDoc.Root!.Add(newProduct);

            shoppingListDoc.Save(_shoppingListFilePath);
        }

        public void RemoveFromShoppingList()
        {
            var categoriesDoc = XDocument.Load(_categoriesFilePath);

            bool isFound = false;
            foreach (var category in categoriesDoc.Root!.Elements("Category"))
            {
                foreach (var product in category.Elements("Product"))
                {
                    if (product.Attribute("Id")!.Value == Id)
                    {
                        product.SetAttributeValue("IsBought", true);
                        categoriesDoc.Save(_categoriesFilePath);
                        isFound = true;
                        break;
                    }
                }
            }

            if (!isFound) return;

            var shoppingListDoc = XDocument.Load(_shoppingListFilePath);

            var productInSL = shoppingListDoc.Root!.Elements("Product")
                .FirstOrDefault(product => product.Attribute("Id")!.Value == Id);

            productInSL!.Remove();

            shoppingListDoc.Save(_shoppingListFilePath);
        }

        public void Save(string categoryName)
        {
            var doc = XDocument.Load(_categoriesFilePath);

            var category = doc.Root!.Elements("Category")
                .FirstOrDefault(category => category.Attribute("Name")!.Value == categoryName);

            if (category == null) return;

            var newProduct = new XElement("Product",
                new XAttribute("Id", Id),
                new XAttribute("Name", Name),
                new XAttribute("Unit", Unit),
                new XAttribute("Shop", Shop),
                new XAttribute("Amount", Amount),
                new XAttribute("IsBought", IsBought),
                new XAttribute("IsOptional", IsOptional));

            var existProduct = category.Elements("Product")
                .FirstOrDefault(product => product.Attribute("Id")!.Value == newProduct.Attribute("Id")!.Value);
            
            if(existProduct != null)
            {
                existProduct.SetAttributeValue("Name", Name);
                existProduct.SetAttributeValue("Amount", Amount);
                existProduct.SetAttributeValue("Unit", Unit);
                existProduct.SetAttributeValue("Shop", Shop);
                existProduct.SetAttributeValue("IsBought", IsBought);
                existProduct.SetAttributeValue("IsOptional", IsOptional);
            } else 
                category.Add(newProduct);

            doc.Save(_categoriesFilePath);
        }

        public void Delete(string categoryName)
        {
            var categoriesDoc = XDocument.Load(_categoriesFilePath);
            var shoppingListDoc = XDocument.Load(_shoppingListFilePath);

            var category = categoriesDoc.Root!.Elements("Category")
                .FirstOrDefault(category => category.Attribute("Name")!.Value == categoryName);

            if (category == null) return;

            var product = category.Elements("Product")
                .FirstOrDefault(product => product.Attribute("Id")!.Value == Id);

            if (product != null)
            {
                product.Remove();
                categoriesDoc.Save(_categoriesFilePath);
            }

            var productInSL = shoppingListDoc.Root!.Elements("Product")
                .FirstOrDefault(product => product.Attribute("Id")!.Value == Id);

            if (productInSL != null)
            {
                productInSL.Remove();
                shoppingListDoc.Save(_shoppingListFilePath);
            }
        }

        public static Product Load(string categoryName, string productId)
        {
            if (!File.Exists(_categoriesFilePath)) return null!;

            var doc = XDocument.Load(_categoriesFilePath);
            var category = doc.Root!.Elements("Category")
                .FirstOrDefault(category => category.Attribute("Name")!.Value == categoryName);

            if (category == null) return null!;

            var product = category.Elements("Product")
                .FirstOrDefault(product => product.Attribute("Id")!.Value == productId);
            
            if(product == null) return null!;

            return new Product
            {
                Id = product.Attribute("Id")?.Value ?? string.Empty,
                Name = product.Attribute("Name")?.Value ?? string.Empty,
                Amount = product.Attribute("Amount")?.Value ?? string.Empty,
                Unit = product.Attribute("Unit")?.Value ?? string.Empty,
                Shop = product.Attribute("Shop")?.Value ?? string.Empty,
                IsBought = bool.Parse(product.Attribute("IsBought")?.Value!),
                IsOptional = bool.Parse(product.Attribute("IsOptional")?.Value!)
            };
        }

        public static IEnumerable<Product> LoadAllToShoppingList()
        {
            var doc = XDocument.Load(_shoppingListFilePath);

            return doc.Root!.Elements("Product")
                .Select(product => new Product
                {
                    Id = product.Attribute("Id")!.Value,
                    Name = product.Attribute("Name")!.Value,
                    Unit = product.Attribute("Unit")!.Value,
                    Shop = product.Attribute("Shop")!.Value,
                    Amount = product.Attribute("Amount")!.Value,
                    IsBought = false,
                    IsOptional = bool.Parse(product.Attribute("IsOptional")!.Value),
                    CategoryName = product.Attribute("CategoryName")!.Value
                });
        }

        public static IEnumerable<Product> LoadAll(string categoryName)
        {
            if(!File.Exists(_categoriesFilePath))
                return Enumerable.Empty<Product>();

            var doc = XDocument.Load(_categoriesFilePath);
            var category = doc.Root!.Elements("Category")
                .FirstOrDefault(category => category.Attribute("Name")!.Value == categoryName);

            if (category == null)
                return Enumerable.Empty<Product>();

            return category.Elements("Product")
                .Select(product => new Product
                {
                    Id = product.Attribute("Id")!.Value,
                    Name = product.Attribute("Name")!.Value,
                    Unit = product.Attribute("Unit")!.Value,
                    Shop = product.Attribute("Shop")!.Value,
                    Amount = product.Attribute("Amount")!.Value,
                    IsBought = bool.Parse(product.Attribute("IsBought")!.Value),
                    IsOptional = bool.Parse(product.Attribute("IsOptional")!.Value)
                });
        }
    }
}
