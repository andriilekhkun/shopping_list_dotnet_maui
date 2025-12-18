using System.Windows.Input;

namespace ShoppingList_Lekhkun_Andrii.Controls;

public partial class CategoryView : ContentView
{
    public static readonly BindableProperty CategoryNameProperty = BindableProperty.Create(nameof(CategoryName), typeof(string), typeof(CategoryView));
    public static readonly BindableProperty CategoryAddProductCommandProperty = BindableProperty.Create(nameof(CategoryAddProductCommand), typeof(ICommand), typeof(CategoryView));
    public static readonly BindableProperty CategoryExpandCollapseCommandProperty = BindableProperty.Create(nameof(CategoryExpandCollapseCommand), typeof(ICommand), typeof(CategoryView));

    public string CategoryName
    {
        get => (string)GetValue(CategoryNameProperty);
        set => SetValue(CategoryNameProperty, value);
    }

    public ICommand CategoryAddProductCommand
    {
        get => (ICommand)GetValue(CategoryAddProductCommandProperty);
        set => SetValue(CategoryAddProductCommandProperty, value);
    }

    public ICommand CategoryExpandCollapseCommand
    {
        get => (ICommand)GetValue(CategoryExpandCollapseCommandProperty);
        set => SetValue(CategoryExpandCollapseCommandProperty, value);
    }

    public CategoryView()
	{
		InitializeComponent();
    }
}