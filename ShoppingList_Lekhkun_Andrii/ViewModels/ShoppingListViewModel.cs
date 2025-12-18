using CommunityToolkit.Mvvm.Input;
using ShoppingList_Lekhkun_Andrii.Models;
using ShoppingList_Lekhkun_Andrii.Views;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using System.Xml.Linq;

namespace ShoppingList_Lekhkun_Andrii.ViewModels
{
    internal class ShoppingListViewModel
    {
        public ObservableCollection<ProductInListViewModel> AllProductsToBuy { get; }
        
        public ICommand ExportListCommand { get; }
        public ICommand ImportListCommand { get; }
        public ICommand FilterByShopCommand { get; }

        public ICommand SelectProductInListCommand { get; }

        public string SelectedShop { get; set; }

        public ShoppingListViewModel()
        {
            AllProductsToBuy = [];
            SelectedShop = string.Empty;
            LoadProducts();

            ExportListCommand = new AsyncRelayCommand(Export);
            ImportListCommand = new AsyncRelayCommand(Import);

            FilterByShopCommand = new RelayCommand(FilterByShop);

            SelectProductInListCommand = new AsyncRelayCommand<object>(SelectProductInList);
        }

        public void LoadProducts()
        {
            AllProductsToBuy.Clear();

            foreach (var product in Product.LoadAllToShoppingList())
            {
                var productInListVM = new ProductInListViewModel(product);
                productInListVM.BoughtChanged += OnProductInListBoughtChanged;
                productInListVM.ImportanceChanged += OnImportanceChanged;
                AllProductsToBuy.Add(productInListVM);
            }

            var sorted = AllProductsToBuy
                .OrderBy(product => product!.CategoryName)
                .ToList();

            AllProductsToBuy.Clear();

            foreach (var productSorted in sorted)
                AllProductsToBuy.Add(productSorted);
        }

        private async Task Export()
        {
            var xml = new XDocument(
                new XElement("ShoppingList",
                    AllProductsToBuy.Select(product =>
                        new XElement("Product",
                            new XAttribute("Id", product.Id),
                            new XAttribute("Name", product.Name),
                            new XAttribute("Unit", product.Unit),
                            new XAttribute("Shop", product.Shop),
                            new XAttribute("Amount", product.Amount),
                            new XAttribute("IsBought", product.IsBought),
                            new XAttribute("IsOptional", product.IsOptional),
                            new XAttribute("CategoryName", product.CategoryName)
                        )
                    )
                )
            );

            var filePath = Path.Combine(FileSystem.AppDataDirectory, "myShoppingList.xml");
            xml.Save(filePath);

            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Export shopping list",
                File = new ShareFile(filePath)
            });

            await Application.Current.MainPage.DisplayAlert(
                "Export",
                $"Plik wyeksportowano pomyślnie do\n{filePath}.",
                "OK"
            );
        }

        private async Task Import()
        {
            var customTypes = new FilePickerFileType(
                new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".xml" } }
                }
            );

            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select XML shopping list",
                FileTypes = customTypes
            });

            if (result == null) return;

            using var stream = await result!.OpenReadAsync();
            var importedDoc = XDocument.Load(stream);

            var products = importedDoc.Root!
                .Elements("Product")
                .Select(product => new Product
                {
                    Id = product.Attribute("Id")!.Value,
                    Name = product.Attribute("Name")!.Value,
                    Unit = product.Attribute("Unit")!.Value,
                    Shop = product.Attribute("Shop")!.Value,
                    Amount = product.Attribute("Amount")!.Value,
                    IsBought = bool.Parse(product.Attribute("IsBought")!.Value),
                    IsOptional = bool.Parse(product.Attribute("IsOptional")!.Value),
                    CategoryName = product.Attribute("CategoryName")!.Value
                })
                .ToList();

            var existingProducts = Product.LoadAllToShoppingList().ToList();
            var existingCategories = Category.LoadAll().ToList();

            foreach (var product in products)
            {
                var existingProduct = existingProducts.FirstOrDefault(p => p.Id == product.Id);

                if (existingProduct != null)
                {
                    existingProduct.Name = product.Name;
                    existingProduct.Unit = product.Unit;
                    existingProduct.Shop = product.Shop;
                    existingProduct.Amount = product.Amount;
                    existingProduct.IsBought = product.IsBought;
                    existingProduct.IsOptional = product.IsOptional;
                    existingProduct.CategoryName = product.CategoryName;

                    existingProduct.Save(existingProduct.CategoryName);
                    if (!existingProduct.IsBought)
                        existingProduct.SaveToShoppingList();
                    else
                        existingProduct.RemoveFromShoppingList();
                }
                else
                {
                    var categoryToInsert = existingCategories
                        .FirstOrDefault(c => c.Name == product.CategoryName);

                    if (categoryToInsert == null)
                    {
                        categoryToInsert = new Category { Name = product.CategoryName };
                        categoryToInsert.Add();
                        existingCategories.Add(categoryToInsert);
                    }

                    product.Save(categoryToInsert.Name);
                    if (!product.IsBought)
                        product.SaveToShoppingList();

                    existingProducts.Add(product);
                }
            }

            LoadProducts();
        }

        private void FilterByShop()
        {
            LoadProducts();
            if(SelectedShop != string.Empty)
            {
                var filtered = AllProductsToBuy
                .Where(product => product.Shop == SelectedShop)
                .ToList();

                AllProductsToBuy.Clear();

                foreach (var productFiltered in filtered)
                    AllProductsToBuy.Add(productFiltered);
            }
        }

        private async Task SelectProductInList(object selectedItem)
        {
            if (selectedItem is not ProductInListViewModel productInListViewModel) return;

            await Shell.Current.GoToAsync($"{nameof(AddProductPage)}?selectedCategory={Uri.EscapeDataString(productInListViewModel.CategoryName)}&productId={productInListViewModel.Id}");
        }

        private void OnImportanceChanged(ProductInListViewModel productInList) =>
            LoadProducts();

        private void OnProductInListBoughtChanged(ProductInListViewModel productInList) =>
            LoadProducts();
    }
}
