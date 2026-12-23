using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace GradientButtonDemo.Views
{
    /// <summary>
    /// Página principal del demo de GradientButton.
    /// Configura el BindingContext con un comando de ejemplo llamado Mensaje.
    /// Al ejecutar ese comando se muestra una alerta de bienvenida.
    /// </summary>
    // Learn more about making custom code visible in the Xamarin.Forms previewer
    // by visiting https://aka.ms/xamarinforms-previewer
    [DesignTimeVisible(false)]
    public partial class MainPage : ContentPage
    {
        /// <summary>
        /// Inicializa la página, carga el XAML y asigna el contexto de enlace.
        /// El comando Mensaje muestra un diálogo modal con el texto de bienvenida.
        /// </summary>
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new
            {
                Mensaje = new Command(() => {
                    DisplayAlert("Mensaje", "Bienvenido", "Ok");
                })
            };
        }
    }
}
