using System.Xml.Linq;

namespace ShoppingList_Lekhkun_Andrii.Models
{
    class Category
    {
        private static readonly string _dataFolder = Path.Combine(
            Directory.GetParent(
                Directory.GetParent(AppContext.BaseDirectory)!.Parent!.FullName
            )!.Parent!.FullName,
            "CustomFiles"
        );

        private static readonly string _filePath = Path.Combine(_dataFolder, "categories.xml");

        public string Name { get; set; }

        public Category()
        {
            Name = string.Empty;
        }

        public void Add()
        {
            var doc = XDocument.Load(_filePath);
            var newCategory = new XElement("Category", new XAttribute("Name", Name));

            doc.Root!.Add(newCategory);
            doc.Save(_filePath);
        }

        public static bool IsCategoryExists(string categoryName)
        {
            var doc = XDocument.Load(_filePath);
            var categories = doc.Root?.Elements("Category");

            foreach(var category in categories!)
            {
                if (category.Attribute("Name")?.Value == categoryName) return true;
            }
            return false;
        }

        public static Category Load(string? categoryName)
        {
            var doc = XDocument.Load(_filePath);
            var category = doc.Root!.Elements("Category")
                .FirstOrDefault(category => category.Attribute("Name")!.Value == categoryName);

            return new Category
            {
                Name = category?.Attribute("Name")?.Value ?? string.Empty
            } ?? null!;
        }

        public static IEnumerable<Category> LoadAll()
        {
            if (!File.Exists(_filePath))
                return Enumerable.Empty<Category>();

            var doc = XDocument.Load(_filePath);
            var categories = doc.Root!.Elements("Category")
                .Select(category => new Category
                {
                    Name = category.Attribute("Name")!.Value ?? string.Empty
                });

            return categories ?? Enumerable.Empty<Category>();
        }
    }
}
