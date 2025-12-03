namespace krt_03_12_2025MobileApp
{
    public partial class MainPage : ContentPage
    {
        int index = 110;
        int userSelect = 0;
        Random random = new Random();
        public MainPage()
        {
            InitializeComponent();
        }
        private void imgSet()
        {
            imgFelgs.Source = "f" + index + ".jpg";
            lblFelgs.Text = "Felga nr "+index;
        }

        private void OnEntryCompleted(object sender, EventArgs e)
        {
            if (entFelg.Text != " " && entFelg.Text != "" && entFelg.Text != null)
            {
                userSelect = Convert.ToInt32(entFelg.Text);
                if ((userSelect < 10) && (userSelect >= 0))
                {
                    index = userSelect;
                    imgSet();
                }
            }
        }
        private void OnRandomClicked(object sender, EventArgs e)
        {
            index = random.Next() % 10;
            imgSet();
        }
        private void OnNextClicked(object sender, EventArgs e)
        {
            if (index == 9) index = 0;
            else index++;
            imgSet();
        }
        private void OnPrevClicked(object sender, EventArgs e)
        {
            if (index == 0) index = 9;
            else index--;
            imgSet();
        }
    }

}
