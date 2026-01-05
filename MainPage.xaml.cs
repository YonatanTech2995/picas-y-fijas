namespace picas_y_fijas
{
    public partial class MainPage : ContentPage
    {
        public string[] numeroMaquina =
        {
            "0","1","2","3"
        };
        int intentos = 0;
        public MainPage()
        {
            InitializeComponent();
            btnNuevoJuego_Clicked(null,null);
            

        }

        private void btnVerfificar_Clicked(object sender, EventArgs e)
        {
            if (entNumeroUsuario.Text.Length != 4) //verifica que el numero tenga 4 digitos 
            {
                DisplayAlert("Error", "El numero debe tener 4 digitos", "OK");
                return;
            }
            else
            {
                try
                {
                    bool esNumero = int.TryParse(entNumeroUsuario.Text, out int n); // verifica que el dato ingresao sea numerico
                    if (esNumero)
                    {
                        //verificar que los numeros no se repitan
                        bool tieneRepetidos = entNumeroUsuario.Text.Distinct().Count() < 4;
                        if(tieneRepetidos)
                        {
                            DisplayAlert("Error", "El número no debe tener digitos repetidos", "OK");
                            return;
                        }

                        //Verfificacion fijas
                        int picas = 0;
                        int fijas = 0;
                        for (int i = 0; i < 4; i++)
                        {
                            int n1 = int.Parse(entNumeroUsuario.Text[i].ToString());
                            int n2 = int.Parse(numeroMaquina[i]);
                            if (n1 == n2)
                            {
                                fijas++;
                            }
                            ;
                        }
                        lblFijas.Text = fijas.ToString();
                        

                        //Verficacion picas
                        for (int i = 0; i < entNumeroUsuario.Text.Length; i++)
                        {
                            string n1 = numeroMaquina[i];

                            for (int j = 0; j < entNumeroUsuario.Text.Length; j++)
                            {
                                if (j == i) continue;
                                string n2 = entNumeroUsuario.Text[j].ToString();
                                if(n1 == n2)
                                {
                                    picas++;

                                    continue;
                                }
                              
                            }
                        }
                        lblPicas.Text = picas.ToString();
                        intentos++;
                        lblNumeroIntentos.Text = intentos.ToString();
                        if (fijas == 4)
                        {
                            DisplayAlert("Felicidades", "Has adivinado el número!", "OK");
                            return;
                        }
                    }
                    else
                    {
                        DisplayAlert("Error", "verifique que los 4 sean digitos numéricos", "OK");
                        return;
                    }
                }
                catch
                {

                }
            }
        }

        private void btnNuevoJuego_Clicked(object sender, EventArgs e)
        {
            Random rnd = new Random(DateTime.Now.Millisecond);
            intentos = 0;
            lblNumeroIntentos.Text = intentos.ToString();
            bool contieneRepetidos = true;
            while (contieneRepetidos)
            {
                for (int i = 0; i < 4; i++)
                {
                    numeroMaquina[i] = rnd.Next(0, 10).ToString();
                }
                if (numeroMaquina.Distinct().Count() == 4)
                {
                    contieneRepetidos = false;
                }
            }
            DisplayAlert("Bienvenidos", $"{numeroMaquina[0] + numeroMaquina[1] + numeroMaquina[2] + numeroMaquina[3]}", "OK");

        }
    }
}
