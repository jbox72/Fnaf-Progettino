using System;
using System.Windows;

namespace fnaf_demo
{
    public partial class Tutorial : Window
    {
        public Tutorial()
        {
            InitializeComponent();
        }

        private void Spiega_Click(object sender, RoutedEventArgs e)
        {
            SpiegaTesto.Text =
                "La batteria si consuma nel tempo e più in \nfretta se tieni accese le luci " +
                "o chiuse le porte: usale solo quando ti servono davvero.\n" +
                "Gli animatronici (Procione, Rana e Fenicottero) \nsi muovono stanza per stanza verso il tuo ufficio. " +
                "Controlla le telecamere per sapere dove si trovano: se uno di loro arriva troppo vicino, " +
                "chiudi la porta dal suo lato o accendi la luce \ncorrispondente per tenerlo a bada. " +
                "Se arrivano fino a te, scatta il jumpscare e la notte finisce.\n\n" +
                "Sopravvivi fino alle 6:00 per vincere la notte.";

            SpiegaTesto.Visibility = Visibility.Visible;
        }

        private void TornaAlMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}