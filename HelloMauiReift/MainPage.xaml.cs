using HelloMauiReift.Models;
using Refit;

namespace HelloMauiReift;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
		base.OnAppearing();

		var api = RestService.For<IUserApi>("https://jsonplaceholder.typicode.com");
		var users = await api.GetUsers();

		foreach (var user in users)
		{
			System.Diagnostics.Debug.WriteLine($"{user.Id}: {user.Name} ({user.Email})");
		}

		await DisplayAlert("Success", $"Fetched {users.Count} users!", "OK");
    }	

	private void OnCounterClicked(object sender, EventArgs e)
	{
		count++;

		if (count == 1)
			CounterBtn.Text = $"Clicked {count} time";
		else
			CounterBtn.Text = $"Clicked {count} times";

		SemanticScreenReader.Announce(CounterBtn.Text);
	}
}

