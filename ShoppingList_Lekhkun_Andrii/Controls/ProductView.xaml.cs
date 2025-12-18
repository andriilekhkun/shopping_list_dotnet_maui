using System.Windows.Input;

namespace ShoppingList_Lekhkun_Andrii.Controls;

public partial class ProductView : ContentView
{
    public static readonly BindableProperty ProductIdProperty = BindableProperty.Create(nameof(ProductId), typeof(string), typeof(ProductView));
    public static readonly BindableProperty ProductNameProperty = BindableProperty.Create(nameof(ProductName), typeof(string), typeof(ProductView));
    public static readonly BindableProperty ProductAmountProperty = BindableProperty.Create(nameof(ProductAmount), typeof(string), typeof(ProductView));
    public static readonly BindableProperty ProductUnitProperty = BindableProperty.Create(nameof(ProductUnit), typeof(string), typeof(ProductView));
    public static readonly BindableProperty ProductShopProperty = BindableProperty.Create(nameof(ProductShop), typeof(string), typeof(ProductView));
    public static readonly BindableProperty ProductIsBoughtProperty = BindableProperty.Create(nameof(ProductIsBought), typeof(bool), typeof(ProductView));
    public static readonly BindableProperty ProductIsOptionalProperty = BindableProperty.Create(nameof(ProductIsOptional), typeof(bool), typeof(ProductView));
    public static readonly BindableProperty ProductMakeBoughtCommandProperty = BindableProperty.Create(nameof(ProductMakeBoughtCommand), typeof(ICommand), typeof(ProductView));
    public static readonly BindableProperty ProductIncreaseCommandProperty = BindableProperty.Create(nameof(ProductIncreaseCommand), typeof(ICommand), typeof(ProductView));
    public static readonly BindableProperty ProductDecreaseCommandProperty = BindableProperty.Create(nameof(ProductDecreaseCommand), typeof(ICommand), typeof(ProductView));
    public static readonly BindableProperty ProductDeleteCommandProperty = BindableProperty.Create(nameof(ProductDeleteCommand), typeof(ICommand), typeof(ProductView));
    public static readonly BindableProperty ProductChangeImportanceCommandProperty = BindableProperty.Create(nameof(ProductChangeImportanceCommand), typeof(ICommand), typeof(ProductView));

    public static readonly BindableProperty BorderStrokeProperty = BindableProperty.Create(nameof(BorderStroke), typeof(Brush), typeof(ProductView));

    public string ProductId
    {
        get => (string)GetValue(ProductIdProperty);
        set => SetValue(ProductIdProperty, value);
    }

    public string ProductName
	{
		get => (string)GetValue(ProductNameProperty); 
		set => SetValue(ProductNameProperty, value);
	}

    public string ProductAmount
    {
        get => (string)GetValue(ProductAmountProperty);
        set => SetValue(ProductAmountProperty, value);
    }

    public string ProductUnit
    {
        get => (string)GetValue(ProductUnitProperty);
        set => SetValue(ProductUnitProperty, value);
    }

    public string ProductShop
    {
        get => (string)GetValue(ProductShopProperty);
        set => SetValue(ProductShopProperty, value);
    }

    public bool ProductIsBought
    {
        get => (bool)GetValue(ProductIsBoughtProperty);
        set => SetValue(ProductIsBoughtProperty, value);
    }

    public bool ProductIsOptional
    {
        get => (bool)GetValue(ProductIsOptionalProperty);
        set => SetValue(ProductIsOptionalProperty, value);
    }

    public ICommand ProductMakeBoughtCommand
    {
        get => (ICommand)GetValue(ProductMakeBoughtCommandProperty);
        set => SetValue(ProductMakeBoughtCommandProperty, value);
    }

    public ICommand ProductIncreaseCommand
    {
        get => (ICommand)GetValue(ProductIncreaseCommandProperty);
        set => SetValue(ProductIncreaseCommandProperty, value);
    }

    public ICommand ProductDecreaseCommand
    {
        get => (ICommand)GetValue(ProductDecreaseCommandProperty);
        set => SetValue(ProductDecreaseCommandProperty, value);
    }

    public ICommand ProductDeleteCommand
    {
        get => (ICommand)GetValue(ProductDeleteCommandProperty);
        set => SetValue(ProductDeleteCommandProperty, value);
    }

    public ICommand ProductChangeImportanceCommand
    {
        get => (ICommand)GetValue(ProductChangeImportanceCommandProperty);
        set => SetValue(ProductChangeImportanceCommandProperty, value);
    }

    public Brush BorderStroke
    {
        get => (Brush)GetValue(BorderStrokeProperty);
        set => SetValue(BorderStrokeProperty, value);
    }

    public ProductView()
	{
		InitializeComponent();
	}
}