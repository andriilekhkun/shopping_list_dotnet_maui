using ShoppingList_Lekhkun_Andrii.ViewModels;

namespace ShoppingList_Lekhkun_Andrii.Views;

public partial class ShoppingListPage : ContentPage
{
    public ShoppingListPage()
	{
		InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is ShoppingListViewModel vm)
        {
            vm.LoadProducts();
        }
    }
}