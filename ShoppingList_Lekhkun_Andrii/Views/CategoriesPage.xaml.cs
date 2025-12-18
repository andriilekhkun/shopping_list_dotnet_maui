using ShoppingList_Lekhkun_Andrii.Models;
using ShoppingList_Lekhkun_Andrii.ViewModels;
using System.Xml.Linq;

namespace ShoppingList_Lekhkun_Andrii.Views;

public partial class CategoriesPage : ContentPage
{
    private static readonly string _dataFolder = Path.Combine(
            Directory.GetParent(
                Directory.GetParent(AppContext.BaseDirectory)!.Parent!.FullName
            )!.Parent!.FullName,
            "CustomFiles"
        );

    private static readonly string _categoriesFilePath = Path.Combine(_dataFolder, "categories.xml");
    private static readonly string _shoppingListFilePath = Path.Combine(_dataFolder, "shoppingList.xml");

    public CategoriesPage()
	{
		InitializeComponent();
        if (!Directory.Exists(_dataFolder))
        {
            Directory.CreateDirectory(_dataFolder);

            var categoriesXml = new XDocument(new XElement("Categories"));
            categoriesXml.Save(_categoriesFilePath);

            var shoppingListXml = new XDocument(new XElement("ShoppingList"));
            shoppingListXml.Save(_shoppingListFilePath);
        }
        else LoadEverything();
    }

    private void ContentPage_NavigateTo(object sender, NavigatedToEventArgs e)
    {
        categoriesCollection.SelectedItem = null;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadEverything();
    }

    private void LoadEverything()
    {
        if (BindingContext is CategoriesViewModel vm)
        {
            var loadedCategories = Category.LoadAll().Select(category => new CategoryViewModel(category)).ToList();

            vm.AllCategories.Clear();
            foreach (var categoryVm in loadedCategories)
            {
                categoryVm.AllCategorizedProducts.Clear();

                foreach (var product in Product.LoadAll(categoryVm.Name))
                {
                    var productViewModel = new ProductViewModel(product, categoryVm.Name);
                    productViewModel.BoughtChanged += OnProductBoughtChanged;
                    productViewModel.OptionalChanged += OnProductOptionalChanged;
                    productViewModel.DeletedChanged += OnProductDeletedChanged;

                    categoryVm.AllCategorizedProducts!.Add(productViewModel);

                    int index = categoryVm.AllCategorizedProducts.IndexOf(productViewModel);
                    if (product.IsBought)
                    {
                        if (index >= 0)
                            categoryVm.AllCategorizedProducts.Move(index, categoryVm.AllCategorizedProducts.Count - 1);
                    }
                }

                vm.AllCategories.Add(categoryVm);
            }
        }
    }

    private void OnProductBoughtChanged(ProductViewModel product)
    {
        var categoryVm = BindingContext is CategoriesViewModel vm
            ? vm.AllCategories.FirstOrDefault(c => c.Name == product.CategoryName)
            : null;

        if (categoryVm == null) return;

        if (product.IsBought)
        {
            int index = categoryVm.AllCategorizedProducts.IndexOf(product);
            if (index >= 0)
                categoryVm.AllCategorizedProducts.Move(index, categoryVm.AllCategorizedProducts.Count - 1);
        }
    }

    private void OnProductDeletedChanged(ProductViewModel product)
    {
        var categoryVm = BindingContext is CategoriesViewModel vm
            ? vm.AllCategories.FirstOrDefault(c => c.Name == product.CategoryName)
            : null;

        if (categoryVm == null) return;

        categoryVm.LoadCategorizedProducts();
    }

    private void OnProductOptionalChanged(ProductViewModel product) { }
}