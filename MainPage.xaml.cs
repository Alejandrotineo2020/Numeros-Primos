namespace numero8
{
    public partial class MainPage : ContentPage
    {
       public List<int> MisNumeros { get; set; }

        public MainPage()
        {
            InitializeComponent();
            GenerarNumeros(100);


        }
      

        private void GenerarNumeros (int limite)
        {
            List<int> listaNumeros = new List<int>();

            int i = 2;

            while (i <= limite)
            {
                bool esPrimo = true;

                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        esPrimo = false;
                        break;
                    }
                }
                if (esPrimo)
                {
                    listaNumeros.Add(i);
                }

                i++;
            }

            NumerosListView.ItemsSource = listaNumeros;
        }



    }
}
