namespace egzamin3
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
          
        }
        private void OnSliderValueChanged(object? sender, ValueChangedEventArgs e)
        {
            double value = e.NewValue;
            tekst1.FontSize = value;  
            tekst1.Text = $"Rozmiar czcionki: {value:F1}";
        }



        private void OnCounterClicked(object? sender, EventArgs e)
        {   
            
            count++;

            if (count == 1)
            {
                tekst.Text = $"Good morning";
               
            }
                
           
            else if (count == 2)
            {
                 tekst.Text = $"Buenos dias";
               
            }
            else if (count == 3)
            {
                tekst.Text = $"Dzien dobry";
                count = 0; 
            }


            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}
