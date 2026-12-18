using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace fnaf_demo
{
    public partial class MainWindow : Window
    {
        GameEngine gameEngine;

        bool premutocar = false;
        public MainWindow() : this(20, 15, 10) { }

        public MainWindow(int aggProcione, int aggRana, int aggFenicottero)
        {
            InitializeComponent();

            gameEngine = new GameEngine(aggProcione, aggRana, aggFenicottero);

            gameEngine.Tick += Tick_gioco;
            gameEngine.imgjumpscare = imgjumpscare;
            gameEngine.AnimatronicsMoved += GameEngine_AnimatronicsMoved;
            gameEngine.FineGioco += GameEngine_FineGioco;

        }


        private void AggiornaConsumo()
        {
            int attivi = 0;

            if (gameEngine.ufficio.portaDX == true)
            {
                attivi = attivi +2 ;
            }
            if (gameEngine.ufficio.portaSX == true)
            {
                attivi = attivi + 2;
            }
            if (gameEngine.ufficio.luceDX == true)
            {
                attivi++;
            }
            if (gameEngine.ufficio.luceSX == true)
            {
                attivi++;
            }

            consumo.Value = attivi;
            if (attivi == 1)
            {
                consumo.Foreground = new SolidColorBrush(Colors.Green);
            }
            else if (attivi <= 2)
            {
                consumo.Foreground = new SolidColorBrush(Colors.YellowGreen);
            }
            else if (attivi <= 3)
            {
                consumo.Foreground = new SolidColorBrush(Colors.Gold);
            }
            else if (attivi <= 5)
            {
                consumo.Foreground = new SolidColorBrush(Colors.OrangeRed);
            }
            else
            {
                consumo.Foreground = new SolidColorBrush(Colors.Red);
            }
        }
        private DispatcherTimer flashTimer;

        private void AvviaFlashBlackout()
        {
            if (flashTimer != null) return;

            flashTimer = new DispatcherTimer();
            flashTimer.Interval = TimeSpan.FromMilliseconds(10);
            int contatore = 0;

            flashTimer.Tick += (s, e) =>
            {
                overlayBlack.Visibility = (overlayBlack.Visibility == Visibility.Visible)
                    ? Visibility.Collapsed
                    : Visibility.Visible;

                contatore++;
                if (contatore >= 100)
                {
                    flashTimer.Stop();
                    flashTimer = null;
                    overlayBlack.Visibility = Visibility.Collapsed;
                    gameEngine.killProcione();

                }
            };

            flashTimer.Start();
        }
        private void GameEngine_FineGioco(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GameEngine_AnimatronicsMoved(object sender, int stanzaPrecedente, int stanzaSuccessiva)
        {
            if (sender is Procione)
            {
                AggiornaLuceSX();
            }

            if (sender is Rana)
            {
                AggiornaLuceDX();
            }
        }

        private void AggiornaLuceDX()
        {
            if (gameEngine.ufficio.luceDX == false)
            {
                LuceDX_img.Visibility = Visibility.Collapsed;
                return;
            }

            LuceDX_img.Visibility = Visibility.Visible;

            if (gameEngine.rana_anim.stanzaAttuale == 10)
            {
                LuceDX_img.Source = new BitmapImage(new Uri("/immagini/UfficioLuceDX.jpg", UriKind.Relative));
            }
            else
            {
                LuceDX_img.Source = new BitmapImage(new Uri("/immagini/LuceDX_nessuno.jpg", UriKind.Relative));
            }
        }

        private void AggiornaLuceSX()
        {
            if (gameEngine.ufficio.luceSX == false)
            {
                LuceSX_img.Visibility = Visibility.Collapsed;
                return;
            }

            LuceSX_img.Visibility = Visibility.Visible;

            if (gameEngine.procione_anim.stanzaAttuale == 9)
            {
                LuceSX_img.Source = new BitmapImage(new Uri("/immagini/UfficioLuceSX.jpg", UriKind.Relative));
            }
            else
            {
                LuceSX_img.Source = new BitmapImage(new Uri("/immagini/LuceSX_nessuno.jpg", UriKind.Relative));
            }
        }

        private void Tick_gioco(object sender, EventArgs e)
        {

            CarillonBar.Value = gameEngine.ufficio.carillon;

            if (gameEngine.ufficio.carillon > 50)
            {
                CarillonBar.Foreground = Brushes.Cyan;
            }
            else if (gameEngine.ufficio.carillon > 20)
            {
                CarillonBar.Foreground = Brushes.Gold;
            }
            else
            {
                CarillonBar.Foreground = Brushes.Red;
            }
            float Ba = gameEngine.ufficio.getBatteria();
            int iBa = (int)Ba;
            float Or = gameEngine.ufficio.getOrario();
            int iOR = (int)Or;

            Batteria_text.Text = iBa.ToString() + "%";
            Orario.Text = iOR.ToString() + ":00";
            if (Or >= 6f)
            {
                gameEngine.T.Stop();
                MessageBox.Show("Ce l'hai fatta! È arrivata l'alba, la notte è superata!");
                Menu menu = new Menu();
                menu.Show();
                this.Close();
                return;
            }
            if (CameraMenuGrid.Visibility == Visibility.Visible)
            {
                AggiornaVistaCamera();
            }
            if (gameEngine.VerificaBatteria())
            {
                AvviaFlashBlackout();
                gameEngine.BlackoutFine();
            }
        }

        private void AggiornaVistaCamera()
        {
            string percorsoImmagine = gameEngine.camere.OttieniImmagine(
                gameEngine.procione_anim,
                gameEngine.rana_anim,
                gameEngine.fenicottero_anim);

            imgCamera.Source = new BitmapImage(new Uri(percorsoImmagine, UriKind.Relative));

            if (gameEngine.camere.cameraAttuale == 4)
            {
                CarillonBar.Visibility = Visibility.Visible;
            }
            else
            {
                CarillonBar.Visibility = Visibility.Collapsed;
            }
        }

        private void Camere_click(object sender, RoutedEventArgs e)
        {
            if (CameraMenuGrid.Visibility == Visibility.Visible)
            {
                CameraMenuGrid.Visibility = Visibility.Collapsed;
                CarillonBar.Visibility = Visibility.Collapsed;
            }
            else
            {
                flashTimer = new DispatcherTimer();
                flashTimer.Interval = TimeSpan.FromMilliseconds(10);
                int contatore = 0;

                {
                }
                CameraMenuGrid.Visibility = Visibility.Visible;
                AggiornaVistaCamera();
            }
        }
        private void Palco(object sender, RoutedEventArgs e)
        {
            gameEngine.camere.RichiestaCamera(2);
            AggiornaVistaCamera();
        }

        private void Saloneclc(object sender, RoutedEventArgs e)
        {
            gameEngine.camere.RichiestaCamera(8);
            AggiornaVistaCamera();
        }

        private void CucinaKlic(object sender, RoutedEventArgs e)
        {
            gameEngine.camere.RichiestaCamera(3);
            AggiornaVistaCamera();
        }

        private void RistorazioneKlc(object sender, RoutedEventArgs e)
        {
            gameEngine.camere.RichiestaCamera(1);
            AggiornaVistaCamera();
        }

        private void PiratiKlc(object sender, RoutedEventArgs e)
        {
            gameEngine.camere.RichiestaCamera(4);
            AggiornaVistaCamera();
        }

        private void RetroKlc(object sender, RoutedEventArgs e)
        {
            gameEngine.camere.RichiestaCamera(5);
            AggiornaVistaCamera();
        }

        private void Servizio_sx(object sender, RoutedEventArgs e)
        {
            gameEngine.camere.RichiestaCamera(6);
            AggiornaVistaCamera();
        }

        private void Salone_dx(object sender, RoutedEventArgs e)
        {
            gameEngine.camere.RichiestaCamera(7);
            AggiornaVistaCamera();
        }

        private void Shock_clck(object sender, RoutedEventArgs e)
        {
            gameEngine.fenicottero_anim.TestShock(true);
            gameEngine.ufficio.shock = false;
        }

        private void Porta_DX_clck(object sender, RoutedEventArgs e)
        {
            if (gameEngine.ufficio.portaDX == false)
            {
                gameEngine.ufficio.chiudiPortaDX();
                portaDX_img.Visibility = Visibility.Visible;
            }
            else
            {
                gameEngine.ufficio.apriPortaDX();
                portaDX_img.Visibility = Visibility.Collapsed;
            }

            AggiornaConsumo();
        }

        private void PortaSX_clck(object sender, RoutedEventArgs e)
        {
            if (gameEngine.ufficio.portaSX == false)
            {
                gameEngine.ufficio.chiudiPortaSX();
                portaSX_img.Visibility = Visibility.Visible;
            }
            else
            {
                portaSX_img.Visibility = Visibility.Collapsed;
                gameEngine.ufficio.apriPortaSX();
            }

            AggiornaConsumo();
        }

        private void LuceDX_Clck(object sender, RoutedEventArgs e)
        {
            if (gameEngine.ufficio.luceDX == false)
            {
                gameEngine.ufficio.accendiLeceDX();
            }
            else
            {
                gameEngine.ufficio.spegniLeceDX();
            }

            AggiornaLuceDX();
            AggiornaConsumo();
        }

        private void LuceSX_Clck(object sender, RoutedEventArgs e)
        {
            if (gameEngine.ufficio.luceSX == false)
            {
                gameEngine.ufficio.accendiLeceSX();
            }
            else
            {
                gameEngine.ufficio.spegniLeceSX();
            }

            AggiornaLuceSX();
            AggiornaConsumo();
        }



        private DispatcherTimer ricaricaTimer;

        private void Carillon_Click(object sender, MouseButtonEventArgs e)
        {
            premutocar = true;
            CarillonBtn.CaptureMouse();

            if (ricaricaTimer == null)
            {
                ricaricaTimer = new DispatcherTimer();
                ricaricaTimer.Interval = TimeSpan.FromMilliseconds(80);
                ricaricaTimer.Tick += (s, ev) =>
                {
                    if (!premutocar)
                    {
                        ricaricaTimer.Stop();
                        return;
                    }

                    gameEngine.ufficio.RicaricaCarillon();
                    CarillonBar.Value = gameEngine.ufficio.carillon;
                };
            }

            ricaricaTimer.Start();
            e.Handled = true;
        }

        private void Carillon_Click_esk(object sender, MouseEventArgs e)
        {
            premutocar = false;
            if (CarillonBtn.IsMouseCaptured)
            {
                CarillonBtn.ReleaseMouseCapture();
            }
            ricaricaTimer?.Stop();
            e.Handled = true;
        }
    }
}