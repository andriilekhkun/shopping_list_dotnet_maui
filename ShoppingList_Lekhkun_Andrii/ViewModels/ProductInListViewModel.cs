using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList_Lekhkun_Andrii.Models;
using System.Windows.Input;

namespace ShoppingList_Lekhkun_Andrii.ViewModels
{
    internal class ProductInListViewModel : ObservableObject
    {
        private Product _productInList;
        private string _categoryName;

        public event Action<ProductInListViewModel>? BoughtChanged;
        public event Action<ProductInListViewModel>? ImportanceChanged;
        public string Id
        {
            get => _productInList.Id;
            set
            {
                if (_productInList.Id != value)
                {
                    _productInList.Id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => _productInList.Name;
            set
            {
                if (_productInList.Name != value)
                {
                    _productInList.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Unit
        {
            get => _productInList.Unit;
            set
            {
                if (_productInList.Unit != value)
                {
                    _productInList.Unit = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Shop
        {
            get => _productInList.Shop;
            set
            {
                if (_productInList.Shop != value)
                {
                    _productInList.Shop = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Amount
        {
            get => _productInList.Amount;
            set
            {
                if (_productInList.Amount != value)
                {
                    _productInList.Amount = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsBought
        {
            get => _productInList.IsBought;
            set
            {
                if (_productInList.IsBought != value)
                {
                    _productInList.IsBought = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsOptional
        {
            get => _productInList.IsOptional;
            set
            {
                if (_productInList.IsOptional != value)
                {
                    _productInList.IsOptional = value;
                    OnPropertyChanged();
                }
            }
        }

        public string CategoryName
        {
            get => _productInList.CategoryName;
            set
            {
                if(_productInList.CategoryName != value)
                {
                    _productInList.CategoryName = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand MakeBoughtCommand { get; private set; }
        public ICommand ChangeImportanceCommand { get; private set; }

        public ProductInListViewModel(Product productInList)
        {
            _productInList = productInList;
            _categoryName = productInList.CategoryName;

            MakeBoughtCommand = new RelayCommand(MakeBought);
            ChangeImportanceCommand = new RelayCommand(ChangeImportance);
        }

        private void MakeBought()
        {
            _productInList.IsBought = !IsBought;

            if (!_productInList.IsBought)
                _productInList.SaveToShoppingList();
            else
                _productInList.RemoveFromShoppingList();

            BoughtChanged?.Invoke(this);
        }

        private void ChangeImportance()
        {
            _productInList.IsOptional = !IsOptional;
            _productInList.SaveToShoppingList();
            _productInList.Save(_categoryName);
            ImportanceChanged?.Invoke(this);
        }
    }
}
