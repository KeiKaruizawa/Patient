namespace Patient.Views;

public partial class UpdateView : ContentPage
{
	public UpdateView()
	{
		InitializeComponent();
	}
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // TODO: PUT to REST API
        await Navigation.PopAsync();
    }
}