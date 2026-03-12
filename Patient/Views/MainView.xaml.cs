namespace Patient.Views;

public partial class MainView : ContentPage
{
	public MainView()
	{
		InitializeComponent();
	}

    // FAB ? go to CreateView
    private async void OnAddTapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CreateView());
    }

    // Tap on card ? ask to edit ? go to UpdateView
    private async void OnCardLongPressed(object sender, TappedEventArgs e)
    {
        // CommandParameter format: "id|Patient Name"
        var param = e.Parameter?.ToString() ?? "";
        var parts = param.Split('|');
        var name = parts.Length > 1 ? parts[1] : "this patient";

        bool edit = await DisplayAlert(
            "Edit Patient",
            $"Do you want to edit {name}'s record?",
            "Yes, Edit",
            "Cancel");

        if (edit)
            await Navigation.PushAsync(new UpdateView());
    }
}