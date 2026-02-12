namespace hrabonszcze
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnSubmitClicked(object sender, EventArgs e)
        {
            string email = EmailEntry.Text;

            ResultLabel.Text = "Witaj " + email;
        }
    }

}
