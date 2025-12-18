using CommunityToolkit.Mvvm.Input;
using ShoppingList_Lekhkun_Andrii.Models;
using ShoppingList_Lekhkun_Andrii.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ShoppingList_Lekhkun_Andrii.ViewModels
{
    internal class CategoriesViewModel : IQueryAttributable
    {
        public ObservableCollection<CategoryViewModel> AllCategories { get; }

        public ICommand GoAddCategoryCommand { get; }

        public CategoriesViewModel()
        {
            AllCategories = new(Category.LoadAll().Select(category => new CategoryViewModel(category)));
            GoAddCategoryCommand = new AsyncRelayCommand(GoAddAsync);
        }

        private async Task GoAddAsync() =>
            await Shell.Current.GoToAsync($"{nameof(AddCategoryPage)}");

        void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("saved", out _) && query.TryGetValue("categoryName", out var categoryNameValue))
            {
                string categoryName = Uri.UnescapeDataString(categoryNameValue.ToString()!);

                if (!AllCategories.Any(category => category.Name == categoryName))
                    AllCategories.Insert(0, new CategoryViewModel(Category.Load(categoryName)));
            }
        }
    }
}