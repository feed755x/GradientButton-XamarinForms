# GradientButton para Xamarin.Forms

<p align="center">
  <strong>Botón personalizado con fondo degradado, esquinas redondeadas y comando enlazable.</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Xamarin.Forms-4.8-3498DB?style=for-the-badge&logo=xamarin&logoColor=white" alt="Xamarin.Forms 4.8" />
  <img src="https://img.shields.io/badge/.NET%20Standard-2.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET Standard 2.0" />
  <img src="https://img.shields.io/badge/Android-API%2021+-3DDC84?style=for-the-badge&logo=android&logoColor=white" alt="Android API 21+" />
  <img src="https://img.shields.io/badge/estado-legacy-orange?style=for-the-badge" alt="Proyecto legacy" />
</p>

Demo de un control `GradientButton` en **Xamarin.Forms**. El botón pinta un degradado CSS, muestra un texto centrado y ejecuta un `ICommand` al tocarlo, con una animación breve de pulsación.

> Proyecto de 2020. Xamarin.Forms ya no tiene soporte oficial; este repositorio se conserva como ejemplo del control y de su estructura.

---

## Características

- Fondo degradado definido con un string CSS (`linear-gradient`, colores `rgb`, ángulo).
- Radio de borde configurable.
- Texto centrado en color blanco.
- Comando enlazable desde XAML (`Command="{Binding ...}"`).
- Retroalimentación visual al pulsar: el control se escala a `0.96` y vuelve a `1`.

---

## Uso

Declara el espacio de nombres del control y colócalo en la página:

```xml
<ContentPage xmlns="http://xamarin.com/schemas/2014/forms"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:controls="clr-namespace:GradientButtonDemo.Controls"
             x:Class="GradientButtonDemo.Views.MainPage">

    <StackLayout>
        <controls:GradientButton WidthRequest="200"
                                 HeightRequest="100"
                                 VerticalOptions="CenterAndExpand"
                                 HorizontalOptions="Center"
                                 BorderRadius="25"
                                 Text="Hello world!"
                                 Command="{Binding Mensaje}" />
    </StackLayout>

</ContentPage>
```

También puedes cambiar el degradado:

```xml
<controls:GradientButton GradientStyle="linear-gradient(37deg, rgb(32, 218, 233), rgb(40, 21, 236))"
                         Text="Continuar"
                         BorderRadius="25" />
```

---

## Propiedades

| Propiedad | Tipo | Valor por defecto | Descripción |
|---|---|---|---|
| `Text` | `string` | `""` | Texto visible en el centro del botón. |
| `BorderRadius` | `float` | `15` | Radio de las esquinas del `Frame` interno. |
| `GradientStyle` | `string` | `linear-gradient(37deg, rgb(32, 218, 233), rgb(40, 21, 236))` | Estilo CSS que MagicGradients aplica al fondo. |
| `Command` | `ICommand` | `null` | Acción que se ejecuta al soltar el toque. |

---

## Cómo funciona

`GradientButton` hereda de `NControlView` y arma este árbol visual:

```
GradientButton (NControlView)
 └── Frame
      └── Grid
           ├── GradientView   ← fondo degradado (MagicGradients)
           └── Label          ← texto del botón
```

Al iniciar el toque, el control se reduce un poco. Al soltarlo, recupera el tamaño y ejecuta el comando si `CanExecute` lo permite.

En Android, `MainActivity` inicializa Forms, Essentials y `NControlViewRenderer`, necesario para que el control reciba los toques.

---

## Estructura del proyecto

```
GradientButton-XamarinForms/
├── README.md
├── GradientButtonDemo.sln
└── GradientButtonDemo/
    ├── GradientButtonDemo/                 Código compartido (netstandard2.0)
    │   ├── App.xaml
    │   ├── App.xaml.cs
    │   ├── Controls/
    │   │   └── GradientButton.cs           Control personalizado
    │   └── Views/
    │       ├── MainPage.xaml               Página del demo
    │       └── MainPage.xaml.cs
    └── GradientButtonDemo.Android/         Host Android
        ├── MainActivity.cs
        ├── Properties/
        └── Resources/
```

| Carpeta / archivo | Responsabilidad |
|---|---|
| `Controls/GradientButton.cs` | Lógica y propiedades del botón. |
| `Views/MainPage.xaml` | UI del demo y binding del comando. |
| `App.xaml.cs` | Arranque de la aplicación Forms. |
| `MainActivity.cs` | Inicialización nativa en Android. |

---

## Requisitos

- Visual Studio 2019 o JetBrains Rider con workload de Xamarin.
- Xamarin.Forms **4.8.0.1451**
- Android SDK con API 21 o superior (el demo apunta a API 28).
- .NET Standard 2.0

### Dependencias NuGet

| Paquete | Versión | Uso |
|---|---|---|
| [Xamarin.Forms](https://www.nuget.org/packages/Xamarin.Forms/4.8.0.1451) | 4.8.0.1451 | UI multiplataforma |
| [Xamarin.Essentials](https://www.nuget.org/packages/Xamarin.Essentials/1.5.3.2) | 1.5.3.2 | APIs de dispositivo |
| [MagicGradients](https://www.nuget.org/packages/MagicGradients/1.1.1) | 1.1.1 | Degradados CSS |
| [NControl](https://www.nuget.org/packages/NControl/0.9.1) | 0.9.1 | Vista base y manejo de toques |

---

## Ejecutar el demo

1. Clona el repositorio:

```bash
git clone https://github.com/feed755x/GradientButton-XamarinForms.git
cd GradientButton-XamarinForms
```

2. Abre `GradientButtonDemo.sln` en Visual Studio o Rider.
3. Restaura los paquetes NuGet.
4. Selecciona `GradientButtonDemo.Android` como proyecto de inicio.
5. Ejecuta en un emulador o dispositivo Android.

Al pulsar el botón deberías ver la alerta **Bienvenido**.

---

## Notas

- El repositorio incluye solo el host **Android**. No hay proyecto iOS.
- `NControl` y `MagicGradients` son dependencias de la época de Xamarin.Forms.
- El código compartido está documentado con comentarios XML `summary`.

---

<p align="center">
  Hecho con Xamarin.Forms · Demo de control personalizado
</p>
