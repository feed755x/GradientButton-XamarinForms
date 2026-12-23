using System;

using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Android.OS;
using NControl.Droid;

namespace GradientButtonDemo.Droid
{
    /// <summary>
    /// Actividad principal de Android y punto de arranque de la aplicación.
    /// Inicializa Xamarin.Forms, Xamarin.Essentials y el renderer de NControl.
    /// Después carga la aplicación compartida definida en <see cref="App"/>.
    /// </summary>
    [Activity(Label = "GradientButtonDemo", Icon = "@mipmap/icon", Theme = "@style/MainTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation)]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        /// <summary>
        /// Configura los recursos de pestañas y barra, e inicializa las plataformas.
        /// NControlViewRenderer.Init es obligatorio para que GradientButton reciba toques.
        /// Al final se carga la aplicación Xamarin.Forms.
        /// </summary>
        /// <param name="savedInstanceState">Estado previamente guardado de la actividad, si existe.</param>
        protected override void OnCreate(Bundle savedInstanceState)
        {
            TabLayoutResource = Resource.Layout.Tabbar;
            ToolbarResource = Resource.Layout.Toolbar;

            base.OnCreate(savedInstanceState);

            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            global::Xamarin.Forms.Forms.Init(this, savedInstanceState);
            NControlViewRenderer.Init();
            LoadApplication(new App());
        }

        /// <summary>
        /// Reenvía el resultado de una solicitud de permisos a Xamarin.Essentials.
        /// Después delega el manejo restante a la implementación base de la actividad.
        /// </summary>
        /// <param name="requestCode">Código de la solicitud de permisos.</param>
        /// <param name="permissions">Permisos solicitados al usuario.</param>
        /// <param name="grantResults">Resultado de concesión o denegación de cada permiso.</param>
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}
