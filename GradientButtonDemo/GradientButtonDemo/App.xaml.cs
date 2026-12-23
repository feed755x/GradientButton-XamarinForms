using System;
using GradientButtonDemo.Views;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace GradientButtonDemo
{
    /// <summary>
    /// Punto de entrada de la aplicación Xamarin.Forms.
    /// Carga los recursos de App.xaml y establece MainPage como página inicial.
    /// Los métodos de ciclo de vida quedan vacíos porque el demo no necesita lógica extra.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Inicializa la aplicación y asigna la página principal.
        /// MainPage vive en el espacio de nombres GradientButtonDemo.Views.
        /// </summary>
        public App()
        {
            InitializeComponent();

            MainPage = new MainPage();
        }

        /// <summary>
        /// Se invoca cuando la aplicación pasa a primer plano por primera vez.
        /// En este demo no realiza ninguna acción adicional.
        /// </summary>
        protected override void OnStart()
        {
        }

        /// <summary>
        /// Se invoca cuando la aplicación pasa a segundo plano.
        /// En este demo no persiste estado ni libera recursos.
        /// </summary>
        protected override void OnSleep()
        {
        }

        /// <summary>
        /// Se invoca cuando la aplicación vuelve a primer plano.
        /// En este demo no restaura estado adicional.
        /// </summary>
        protected override void OnResume()
        {
        }
    }
}
