using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList_Lekhkun_Andrii.Models;
using System.Windows.Input;

namespace ShoppingList_Lekhkun_Andrii.ViewModels
{
    class ProductViewModel : ObservableObject, IQueryAttributable
    {
        private Product _product;
        private string _categoryName;

        public event Action<ProductViewModel>? BoughtChanged;
        public event Action<ProductViewModel>? OptionalChanged;
        public event Action<ProductViewModel>? DeletedChanged;

        public string Id
        {
            get => _product.Id;
            set
            {
                if(_product.Id != value)
                {
                    _product.Id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => _product.Name;
            set
            {
                if (_product.Name != value)
                {
                    _product.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Unit
        {
            get => _product.Unit;
            set
            {
                if (_product.Unit != value)
                {
                    _product.Unit = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Shop
        {
            get => _product.Shop;
            set
            {
                if (_product.Shop != value)
                {
                    _product.Shop = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Amount
        {
            get => _product.Amount;
            set
            {
                if (_product.Amount != value)
                {
                    _product.Amount = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsBought
        {
            get => _product.IsBought;
            set
            {
                if (_product.IsBought != value)
                {
                    _product.IsBought = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsOptional
        {
            get => _product.IsOptional;
            set
            {
                if (_product.IsOptional != value)
                {
                    _product.IsOptional = value;
                    OnPropertyChanged();
                }
            }
        }

        public string CategoryName
        {
            get => _product.CategoryName;
            set
            {
                if (_product.CategoryName != value)
                {
                    _product.CategoryName = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand SaveCommand { get; private set; }

        public ICommand MakeBoughtCommand { get; private set; }
        public ICommand IncreaseCommand { get; private set; }
        public ICommand DecreaseCommand { get; private set; }
        public ICommand DeleteCommand { get; private set; }
        public ICommand ChangeImportanceCommand { get; private set; }

        public ProductViewModel()
        {
            _product = new Product();

            SaveCommand = new AsyncRelayCommand(Save);
            
            MakeBoughtCommand = new RelayCommand(MakeBought);
            IncreaseCommand = new RelayCommand(Increase);
            DecreaseCommand = new RelayCommand(Decrease);
            DeleteCommand = new RelayCommand(Delete);
            ChangeImportanceCommand = new RelayCommand(ChangeImportance);
        }

        public ProductViewModel(Product product, string categoryName)
        {
            _product = product;
            _categoryName = categoryName;
            CategoryName = categoryName;

            SaveCommand = new AsyncRelayCommand(Save);

            MakeBoughtCommand = new RelayCommand(MakeBought);
            IncreaseCommand = new RelayCommand(Increase);
            DecreaseCommand = new RelayCommand(Decrease);
            DeleteCommand = new RelayCommand(Delete);
            ChangeImportanceCommand = new RelayCommand(ChangeImportance);
        }

        private async Task Save()
        {
            bool isNameNotValid = string.IsNullOrWhiteSpace(Name);
            bool isAmountNotValid = !string.IsNullOrWhiteSpace(Amount) && !float.TryParse(Amount, out _);

            if (isNameNotValid || isAmountNotValid) return;

            _product.Id = Id;
            _product.Name = Name;
            _product.Amount = Amount;
            _product.Unit = Unit;
            _product.Shop = Shop;
            _product.CategoryName = _categoryName;
            RefreshProperties();

            _product.Save(_categoryName);
            _product.SaveToShoppingList();

            await Shell.Current.GoToAsync($"..?saved={_product.Id}&categoryName={Uri.EscapeDataString(_categoryName)}");
        }

        private void Delete()
        {
            _product.Delete(_categoryName);
            DeletedChanged?.Invoke(this);
            RefreshProperties();
        }

        private void Increase()
        {
            float amount = float.Parse(_product.Amount);
            ++amount;
            _product.Amount = amount.ToString();
            _product.Save(_categoryName);
            if (!_product.IsBought)
                _product.SaveToShoppingList();

            RefreshProperties();
        }

        private void Decrease()
        {
            float amount = float.Parse(_product.Amount);
            --amount;
            _product.Amount = amount.ToString();
            _product.Save(_categoryName);
            if (!_product.IsBought)
                _product.SaveToShoppingList();
            RefreshProperties();
        }

        private void MakeBought()
        {
            _product.IsBought = !IsBought;
            _product.Save(_categoryName);

            if (!_product.IsBought)
            {
                _product.CategoryName = _categoryName;
                _product.SaveToShoppingList();
            }
            else
                _product.RemoveFromShoppingList();

            BoughtChanged?.Invoke(this);
            RefreshProperties();
        }

        private void ChangeImportance()
        {
            _product.IsOptional = !IsOptional;
            _product.Save(_categoryName);
            if (!_product.IsBought)
                _product.SaveToShoppingList();

            OptionalChanged?.Invoke(this);
            RefreshProperties();
        }

        void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("categoryName", out var categoryNameValue))
                _categoryName = Uri.UnescapeDataString(categoryNameValue.ToString()!); 
            else if (query.TryGetValue("selectedCategory", out var selectedCategoryValue)
                && query.TryGetValue("productId", out var productIdValue))
            {
                _categoryName = Uri.UnescapeDataString(selectedCategoryValue.ToString()!);

                _product = Product.Load(_categoryName, productIdValue.ToString()!);
                _product.CategoryName = _categoryName;
                RefreshProperties();
            }
        }

        public void Reload()
        {
            _product = Product.Load(_categoryName, _product.Id);
            RefreshProperties();
        }
        
        private void RefreshProperties()
        {
            OnPropertyChanged(nameof(Id));
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(Amount));
            OnPropertyChanged(nameof(Unit));
            OnPropertyChanged(nameof(Shop));
            OnPropertyChanged(nameof(IsBought));
            OnPropertyChanged(nameof(IsOptional));
        }
    }
}
