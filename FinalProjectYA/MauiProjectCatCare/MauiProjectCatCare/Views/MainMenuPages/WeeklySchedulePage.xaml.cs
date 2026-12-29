using ViewModels;

namespace Views;

public partial class WeeklySchedulePage : ContentPage
{
    public WeeklySchedulePage() : this(new WeeklyScheduleViewModel())
    {
    }

    public WeeklySchedulePage(WeeklyScheduleViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}