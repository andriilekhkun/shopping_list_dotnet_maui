using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList_Lekhkun_Andrii.Models;
using ShoppingList_Lekhkun_Andrii.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ShoppingList_Lekhkun_Andrii.ViewModels
{
    class CategoryViewModel : ObservableObject, IQueryAttributable
    {
        private Category _category;
        private bool _isListExpanded;

        public ObservableCollection<ProductViewModel> AllCategorizedProducts { get; }

        public string Name
        {
            get => _category.Name;
            set
            {
                if(_category.Name != value)
                {
                    _category.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsListExpanded
        {
            get => _isListExpanded;
            set
            {
                if (_isListExpanded != value)
                {
                    _isListExpanded = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand SaveCommand { get; private set; }
        public ICommand AddProductCommand { get; private set; }
        public ICommand ExpandCollapseCommand { get; private set; }

        public ICommand SelectProductCommand { get; private set; }

        public CategoryViewModel()
        {
            _category = new Category();
            IsListExpanded = false;
            AllCategorizedProducts = new(Product.LoadAll(Name).Select(product => new ProductViewModel(product, Name)));
            
            SaveCommand = new AsyncRelayCommand(Save);

            AddProductCommand = new AsyncRelayCommand(GoAddProduct);
            ExpandCollapseCommand = new RelayCommand(ExpandCollapse);

            SelectProductCommand = new AsyncRelayCommand<object>(SelectProduct!);
        }

        public CategoryViewModel(Category category)
        {
            _category = category;
            IsListExpanded = false;
            AllCategorizedProducts = new(Product.LoadAll(Name).Select(product => new ProductViewModel(product, Name)));
            
            SaveCommand = new AsyncRelayCommand(Save);
            
            AddProductCommand = new AsyncRelayCommand(GoAddProduct);
            ExpandCollapseCommand = new RelayCommand(ExpandCollapse);

            SelectProductCommand = new AsyncRelayCommand<object>(SelectProduct!);
        }

        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(Name) || Category.IsCategoryExists(Name)) return;

            _category.Name = Name;
            _category.Add();
            RefreshProperties();
            
            await Shell.Current.GoToAsync($"..?saved={_category.Name}");
        }

        private void ExpandCollapse()
        {
            IsListExpanded = !IsListExpanded;

            if (IsListExpanded)
            {
                var boughtItems = AllCategorizedProducts
                    .Where(p => p.IsBought)
                    .ToList();

                foreach (var item in boughtItems)
                {
                    int index = AllCategorizedProducts.IndexOf(item);
                    if (index >= 0)
                        AllCategorizedProducts.Move(index, AllCategorizedProducts.Count - 1);
                }
            }
        }

        private async Task GoAddProduct() =>
            await Shell.Current.GoToAsync($"{nameof(AddProductPage)}?categoryName={Uri.EscapeDataString(_category.Name)}");

        private async Task SelectProduct(object selectedItem)
        {
            if (selectedItem is not ProductViewModel product) return;

            await Shell.Current.GoToAsync($"{nameof(AddProductPage)}?selectedCategory={Uri.EscapeDataString(_category.Name)}&productId={product.Id}");
        }

        void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query) { }

        private void RefreshProperties()
        {
            OnPropertyChanged(nameof(Name));
        }

        private void OnProductBoughtChanged(ProductViewModel product)
        {
            if (product.IsBought)
            {
                int index = AllCategorizedProducts.IndexOf(product);
                if (index >= 0)
                    AllCategorizedProducts.Move(index, AllCategorizedProducts.Count - 1);
            }
        }

        private void OnProductDeletedChanged(ProductViewModel productVM) =>
            LoadCategorizedProducts();

        private void OnProductOptionalChanged(ProductViewModel product) { }

        public void LoadCategorizedProducts()
        {
            AllCategorizedProducts!.Clear();

            foreach (var product in Product.LoadAll(_category.Name))
            {
                var productViewModel = new ProductViewModel(product, _category.Name);
                productViewModel.BoughtChanged += OnProductBoughtChanged;
                productViewModel.OptionalChanged += OnProductOptionalChanged;
                productViewModel.DeletedChanged += OnProductDeletedChanged;

                AllCategorizedProducts!.Add(productViewModel);
            }

            var boughtItems = AllCategorizedProducts!
                        .Where(p => p.IsBought)
                        .ToList();

            foreach (var item in boughtItems)
            {
                int index = AllCategorizedProducts!.IndexOf(item);
                if (index >= 0)
                    AllCategorizedProducts.Move(index, AllCategorizedProducts.Count - 1);
            }
        }
    }
}