using Xamarin.Forms.Xaml;

/// <summary>
/// Habilita la compilación de XAML en tiempo de compilación para el ensamblado compartido.
/// Reduce el trabajo en tiempo de ejecución y detecta errores de marcado al construir.
/// Aplica a todas las páginas y vistas XAML de este proyecto.
/// </summary>
[assembly: XamlCompilation(XamlCompilationOptions.Compile)]
