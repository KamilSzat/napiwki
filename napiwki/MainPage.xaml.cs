namespace napiwki
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnObliczClicked(object sender, EventArgs e)
        {
            double kwota;
            if(double.TryParse(entry1.Text, out kwota))
            {
                double procent = Slider1.Value;
                double napiwek = kwota * (procent / 100);
                double razem = kwota + napiwek;

                wynik.Text = $"Napiwek wynosi: {napiwek:F2} zł";
                suma.Text = $"Łącznie do zapłaty: {razem:f2} zł";
            }
            else 
            {
                wynik.Text = "Wpisz poprawną kwotę!";
                suma.Text = "";
            }
        }
        private void Button_Clicked2(object sender, EventArgs e)
        {

        }

    }
}
