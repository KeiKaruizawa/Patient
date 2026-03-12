namespace Patient.Views;

public partial class CreateView : ContentPage
{
	public CreateView()
	{
		InitializeComponent();
	}
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // TODO: POST to REST API
        await Navigation.PopAsync();
    }
}