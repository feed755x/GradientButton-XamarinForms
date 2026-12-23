using MagicGradients;
using NControl.Abstractions;
using NGraphics;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;
using Rect = NGraphics.Rect;

namespace GradientButtonDemo.Controls
{
    /// <summary>
    /// Control personalizado de Xamarin.Forms que representa un botón con fondo degradado.
    /// Hereda de <see cref="NControlView"/> para capturar toques y dibujar con NGraphics.
    /// Internamente compone un <see cref="Frame"/>, un <see cref="GradientView"/> y un <see cref="Label"/>.
    /// </summary>
    class GradientButton : NControlView
    {
        /// <summary>
        /// Contenedor visual del botón.
        /// Aplica el radio de borde y recorta el contenido al área redondeada.
        /// </summary>
        private Frame _frame;

        /// <summary>
        /// Etiqueta centrada que muestra el texto visible del botón.
        /// Se superpone al degradado dentro del <see cref="Grid"/> interno.
        /// </summary>
        private Label _label;

        /// <summary>
        /// Vista de MagicGradients encargada de pintar el fondo degradado.
        /// Recibe el estilo CSS definido en <see cref="GradientStyle"/>.
        /// </summary>
        private GradientView _gradientView;

        /// <summary>
        /// Radio de las esquinas del botón, en unidades de Xamarin.Forms.
        /// Al cambiar el valor se invalida el control para volver a dibujarlo.
        /// </summary>
        public float BorderRadius
        {
            get => (float)GetValue(BorderRadiusProperty); 
            set
            {
                SetValue(BorderRadiusProperty, value);
                Invalidate();
            }
        }

        /// <summary>
        /// Valor inicial del radio de borde cuando no se especifica en XAML o código.
        /// Coincide con el <c>CornerRadius</c> asignado al <see cref="Frame"/> en el constructor.
        /// </summary>
        static float initialRadius = 15;

        /// <summary>
        /// Propiedad enlazable de <see cref="BorderRadius"/>.
        /// Permite asignar el radio desde XAML, código o un binding.
        /// El valor por defecto es <see cref="initialRadius"/>.
        /// </summary>
        public static BindableProperty BorderRadiusProperty =
            BindableProperty.Create(nameof(BorderRadius),
                typeof(float),
                typeof(GradientButton),
                initialRadius,
                propertyChanged: (b, o, n) =>
                { 
                    var control = (GradientButton)b;
                    control.BorderRadius = (float)n;
                });


        /// <summary>
        /// Texto que se muestra en el centro del botón.
        /// Al cambiar el valor se invalida el control para actualizar la etiqueta.
        /// </summary>
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set
            {
                SetValue(TextProperty, value);
                Invalidate();
            }
        }

        /// <summary>
        /// Propiedad enlazable de <see cref="Text"/>.
        /// El valor por defecto es una cadena vacía.
        /// Se puede establecer desde XAML o mediante binding.
        /// </summary>
        public static BindableProperty TextProperty =
            BindableProperty.Create(nameof(Text),
                typeof(string),
                typeof(GradientButton),
                "",
                propertyChanged: (b, o, n) =>
                {
                    var control = (GradientButton)b;
                    control.Text = (string)n;
                });

        /// <summary>
        /// Estilo CSS del degradado de fondo, por ejemplo un <c>linear-gradient</c>.
        /// MagicGradients interpreta esta cadena y la aplica a <see cref="_gradientView"/>.
        /// </summary>
        public string GradientStyle
        {
            get => (string)GetValue(GradientStyleProperty);
            set
            {
                SetValue(GradientStyleProperty, value);
                Invalidate();
            }
        }

        /// <summary>
        /// Propiedad enlazable de <see cref="GradientStyle"/>.
        /// El valor por defecto es un degradado lineal cian-azul a 37 grados.
        /// Permite cambiar el fondo del botón desde XAML o código.
        /// </summary>
        public static BindableProperty GradientStyleProperty =
            BindableProperty.Create(nameof(GradientStyle),
                typeof(string),
                typeof(GradientButton),
                "linear-gradient(37deg, rgb(32, 218, 233),rgb(40, 21, 236))",
                propertyChanged: (b, o, n) =>
                {
                    var control = (GradientButton)b;
                    control.GradientStyle = (string)n;
                });

        /// <summary>
        /// Comando que se ejecuta cuando el usuario suelta el toque sobre el botón.
        /// Solo se invoca si no es nulo y <see cref="ICommand.CanExecute"/> devuelve verdadero.
        /// </summary>
        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set
            {
                SetValue(CommandProperty, value);
                Invalidate();
            }
        }

        /// <summary>
        /// Propiedad enlazable de <see cref="Command"/>.
        /// Usa modo de enlace bidireccional para poder asignarla desde un binding.
        /// En la práctica se utiliza como el comando de un botón de Xamarin.Forms.
        /// </summary>
        public static BindableProperty CommandProperty =
            BindableProperty.Create(nameof(Command),
                typeof(ICommand),
                typeof(GradientButton),
                defaultBindingMode:BindingMode.TwoWay,
                propertyChanged: (b, o, n) =>
                {
                    var control = (GradientButton)b;
                    control.Command = (ICommand)n;
                });

        /// <summary>
        /// Inicializa el botón y construye su árbol visual interno.
        /// Crea la etiqueta, el degradado por defecto y el marco redondeado.
        /// El contenido final del control queda asignado a <see cref="NControlView.Content"/>.
        /// </summary>
        public GradientButton() 
        {
            _label = new Label
            {
                Text = "Hola",
                TextColor = Xamarin.Forms.Color.White,
                VerticalTextAlignment = Xamarin.Forms.TextAlignment.Center,
                HorizontalTextAlignment = Xamarin.Forms.TextAlignment.Center
            };

            _gradientView = new GradientView
            {
                GradientSource = new CssGradientSource
                { 
                    Stylesheet = "linear-gradient(37deg, rgb(32, 218, 233),rgb(40, 21, 236))"
                }
            };

            _frame = new Frame
            {
                Content = new Grid
                {
                    Children =
                   {
                        _gradientView,
                        _label
                   }
                },
                Padding = 0,
                CornerRadius = 15f
            };

            Content = _frame;
        }

        /// <summary>
        /// Se ejecuta cuando comienza un toque sobre el control.
        /// Reduce ligeramente la escala para dar retroalimentación visual de pulsación.
        /// Devuelve <c>true</c> para indicar que el toque fue manejado.
        /// </summary>
        /// <param name="points">Puntos de contacto reportados por NControl.</param>
        /// <returns><c>true</c> si el evento fue consumido por este control.</returns>
        public override bool TouchesBegan(IEnumerable<NGraphics.Point> points)
        {
            this.ScaleTo(0.96, 65, Easing.CubicInOut);
            return true;
        }

        /// <summary>
        /// Se ejecuta cuando el sistema cancela el toque en curso.
        /// Restaura la escala original del botón.
        /// Devuelve <c>true</c> para indicar que el evento fue manejado.
        /// </summary>
        /// <param name="points">Puntos de contacto reportados por NControl.</param>
        /// <returns><c>true</c> si el evento fue consumido por este control.</returns>
        public override bool TouchesCancelled(IEnumerable<NGraphics.Point> points)
        {
            this.ScaleTo(1, 65, Easing.CubicInOut);
            return true;
        }

        /// <summary>
        /// Se ejecuta cuando el usuario suelta el toque sobre el control.
        /// Restaura la escala y, si corresponde, ejecuta <see cref="Command"/>.
        /// Devuelve <c>true</c> para indicar que el toque fue manejado.
        /// </summary>
        /// <param name="points">Puntos de contacto reportados por NControl.</param>
        /// <returns><c>true</c> si el evento fue consumido por este control.</returns>
        public override bool TouchesEnded(IEnumerable<NGraphics.Point> points)
        {
            this.ScaleTo(1, 65, Easing.CubicInOut);
            if (Command != null && Command.CanExecute(null)) 
            {
                Command.Execute(null);
            }
            return true;
        }

        /// <summary>
        /// Ciclo de dibujo de NControl.
        /// Sincroniza el radio del marco, el texto de la etiqueta y el estilo del degradado
        /// con los valores actuales de las propiedades enlazables.
        /// </summary>
        /// <param name="canvas">Lienzo de NGraphics sobre el que se podría dibujar.</param>
        /// <param name="rect">Rectángulo que delimita el área de dibujo del control.</param>
        public override void Draw(ICanvas canvas, Rect rect)
        {
            /**
             *             canvas.DrawLine(rect.Left, rect.Top, rect.Width, rect.Height,
                            NGraphics.Colors.Red);
            canvas.DrawLine(rect.Width, rect.Top, rect.Left, rect.Height,
                NGraphics.Colors.Green);**/

            _frame.CornerRadius = BorderRadius;
            _label.Text = Text;
            _gradientView.GradientSource = new CssGradientSource { 
                Stylesheet = this.GradientStyle
            };
        }


    }
}
