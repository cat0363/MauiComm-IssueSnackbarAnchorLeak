using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace MauiComm_IssueSnackbarAnchorLeak;

public partial class TestPage : ContentPage
{
	public TestPage()
	{
		InitializeComponent();
	}

    ~TestPage()
    {
        System.Diagnostics.Debug.WriteLine("Call Test Page Destractor");
    }

    private void btnBackPage_Clicked(object sender, EventArgs e)
    {
        Shell.Current.Navigation.PopAsync();

        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    private async void btnShowSnackbar_Clicked(object sender, EventArgs e)
    {
        var snackbar = Snackbar.Make("Test message.", action: null, actionButtonText: string.Empty, duration: new TimeSpan(0, 0, 0, 0, 2000), new SnackbarOptions() { BackgroundColor = Colors.DarkGreen, TextColor = Colors.White }, null);
        await snackbar.Show();
    }

    private async void btnShowAnchorSnackbar_Clicked(object sender, EventArgs e)
    {
        var snackbar = Snackbar.Make("Test message.", action: null, actionButtonText: string.Empty, duration: new TimeSpan(0, 0, 0, 0, 2000), new SnackbarOptions() { BackgroundColor = Colors.DarkGreen, TextColor = Colors.White }, gdSnackbarArea);
        await snackbar.Show();
    }
}