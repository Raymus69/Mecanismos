using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Calculadora_Velocidad_angular
{

    [DesignTimeVisible(false)]
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            if ((!string.IsNullOrEmpty(l2.Text) &&
                !string.IsNullOrEmpty(a2.Text))

                &&

                (!string.IsNullOrEmpty(l3.Text) &&
                !string.IsNullOrEmpty(a3.Text))

                &&

                (!string.IsNullOrEmpty(l4.Text) &&
                !string.IsNullOrEmpty(a4.Text))

                &&

                (!string.IsNullOrEmpty(Velocidad12.Text)))

            {
              
                var w12 = double.Parse(Velocidad12.Text);
                var L2 = double.Parse(l2.Text);
                var A2 = double.Parse(a2.Text);
                var L3 = double.Parse(l3.Text);
                var A3 = double.Parse(a3.Text);
                var L4 = double.Parse(l4.Text);
                var A4 = double.Parse(a4.Text);

                //Math.Sin( * Math.PI / 180);

                
/*
                var A2R = A2 * (Math.PI / 180);
                var A3R = A3 * (Math.PI / 180);
                var A4R = A4 * (Math.PI / 180);
*/
                var A2RX = (Math.Cos(A2));
                var A2RY = (Math.Sin(A2));
                var A3RX = (Math.Cos(A3));
                var A3RY = (Math.Sin(A3));
                var A4RX = (Math.Cos(A4));
                var A4RY = (Math.Sin(A4));


                var z2x = L2 * A2RX;
                var z2y = L2 * A2RY;
                var z3x = L3 * A3RX;
                var z3y = L3 * A3RY;
                var z4x = L4 * A4RX;
                var z4y = L4 * A4RY;



                var w3 = w12 * ((z2x * z4y) - (z2y * z4x) / (z3y * z4x) - (z3x * z4y));
               // var w4 = w12 * ((z2y * z3x) - (z2x * z3y) / (z3y * z4x) - (z3x * z4y));
                var w4 = A4RX;



                W3.Text = w3.ToString();
                W4.Text = w4.ToString();



                /*
                string comparacion = "";

                if (re < 18.5)
                {
                    comparacion = "Tienes bajo peso";
                }
                else if (imc >= 18.5 && imc <= 24.9)
                {
                    comparacion = "Tu peso es normal";
                }
                else if (imc >= 25 && imc <= 29.9)
                {
                    comparacion = "Tienes sobrepreso";
                }
                else
                {
                    comparacion = "Tienes obesidad, ¡Cuídate!";
                }

                DisplayAlert("Resultado", comparacion, "Ok");
                */
            }
            else
            {
                DisplayAlert("Datos erróneos",
                    "Por favor, llena toda la información",
                    "Ok");
            }
        }


        private void Button_Clicked2(object sender, EventArgs e)
        {
            var GRADOS = double.Parse(Conversor.Text);
            var RADIANES = GRADOS * (Math.PI / 180);

            Radianes.Text = RADIANES.ToString();


        }

    }
}