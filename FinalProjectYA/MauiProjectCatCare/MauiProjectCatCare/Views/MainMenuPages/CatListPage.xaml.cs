using ViewModels;

namespace Views;
public partial class CatListPage : ContentPage
{
    public CatListPage() : this(new CatListViewModel())
    {

    }

    public CatListPage(CatListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}