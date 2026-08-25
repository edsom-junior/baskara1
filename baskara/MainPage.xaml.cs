using System;
using Microsoft.Maui.Controls;

namespace baskara
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btCalcular_Clicked(object sender, EventArgs e)
        {
            float numA = float.Parse(txNumA.Text);
            float numB = float.Parse(txNumB.Text);
            float numC = float.Parse(txNumC.Text);
            float delta = (float)Math.Pow(numB, 2) - 4 * numA * numC;
            txValorDelta.Text = String.Format("{0:f2}", delta);

            if (delta >= 0)
            {
                float raiz1 = (float)((-numB + Math.Sqrt(delta)) / (2 * numA));
                float raiz2 = (float)((-numB - Math.Sqrt(delta)) / (2 * numA));
                txRaiz1.Text = String.Format("{0:f2}", raiz1);
                txRaiz2.Text = String.Format("{0:f2}", raiz2);
            }
            else
            {
                txValorDelta.Text = "A equação não possui raízes reais.";
            }
        }
    }
}