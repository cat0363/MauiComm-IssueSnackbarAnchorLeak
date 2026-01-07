namespace MauiComm_IssueSnackbarAnchorLeak
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btnNextPage_Clicked(object sender, EventArgs e)
        {
            Shell.Current.Navigation.PushAsync(new TestPage());
        }
    }
}
