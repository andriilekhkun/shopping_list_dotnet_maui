using System.Windows.Input;

namespace ShoppingList_Lekhkun_Andrii.Controls;

public partial class ProductInListView : ContentView
{
    public static readonly BindableProperty ProductInListIdProperty = BindableProperty.Create(nameof(ProductInListId), typeof(string), typeof(ProductInListView));
    public static readonly BindableProperty ProductInListNameProperty = BindableProperty.Create(nameof(ProductInListName), typeof(string), typeof(ProductInListView));
    public static readonly BindableProperty ProductInListAmountProperty = BindableProperty.Create(nameof(ProductInListAmount), typeof(string), typeof(ProductInListView));
    public static readonly BindableProperty ProductInListUnitProperty = BindableProperty.Create(nameof(ProductInListUnit), typeof(string), typeof(ProductInListView));
    public static readonly BindableProperty ProductInListShopProperty = BindableProperty.Create(nameof(ProductInListShop), typeof(string), typeof(ProductInListView));
    public static readonly BindableProperty ProductInListIsBoughtProperty = BindableProperty.Create(nameof(ProductInListIsBought), typeof(bool), typeof(ProductInListView));
    public static readonly BindableProperty ProductInListIsOptionalProperty = BindableProperty.Create(nameof(ProductInListIsOptional), typeof(bool), typeof(ProductInListView));
    public static readonly BindableProperty ProductInListMakeBoughtCommandProperty = BindableProperty.Create(nameof(ProductInListMakeBoughtCommand), typeof(ICommand), typeof(ProductInListView));
    public static readonly BindableProperty ProductInListChangeImportanceCommandProperty = BindableProperty.Create(nameof(ProductInListChangeImportanceCommand), typeof(ICommand), typeof(ProductInListView));

    public static readonly BindableProperty BorderStrokeProperty = BindableProperty.Create(nameof(BorderStroke), typeof(Brush), typeof(ProductInListView));

    public string ProductInListId
    {
        get => (string)GetValue(ProductInListIdProperty);
        set => SetValue(ProductInListIdProperty, value);
    }

    public string ProductInListName
    {
        get => (string)GetValue(ProductInListNameProperty);
        set => SetValue(ProductInListNameProperty, value);
    }

    public string ProductInListAmount
    {
        get => (string)GetValue(ProductInListAmountProperty);
        set => SetValue(ProductInListAmountProperty, value);
    }

    public string ProductInListUnit
    {
        get => (string)GetValue(ProductInListUnitProperty);
        set => SetValue(ProductInListUnitProperty, value);
    }

    public string ProductInListShop
    {
        get => (string)GetValue(ProductInListShopProperty);
        set => SetValue(ProductInListShopProperty, value);
    }

    public bool ProductInListIsBought
    {
        get => (bool)GetValue(ProductInListIsBoughtProperty);
        set => SetValue(ProductInListIsBoughtProperty, value);
    }

    public bool ProductInListIsOptional
    {
        get => (bool)GetValue(ProductInListIsOptionalProperty);
        set => SetValue(ProductInListIsOptionalProperty, value);
    }

    public ICommand ProductInListMakeBoughtCommand
    {
        get => (ICommand)GetValue(ProductInListMakeBoughtCommandProperty);
        set => SetValue(ProductInListMakeBoughtCommandProperty, value);
    }

    public ICommand ProductInListChangeImportanceCommand
    {
        get => (ICommand)GetValue(ProductInListChangeImportanceCommandProperty);
        set => SetValue(ProductInListChangeImportanceCommandProperty, value);
    }

    public Brush BorderStroke
    {
        get => (Brush)GetValue(BorderStrokeProperty);
        set => SetValue(BorderStrokeProperty, value);
    }

    public ProductInListView()
	{
		InitializeComponent();
	}
}