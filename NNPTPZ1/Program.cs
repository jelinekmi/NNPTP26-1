using System;
using System.Drawing;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1
{
    internal static class Program
    {
        private const string DefaultOutputPath = "../../../out.png";

        internal static void Main(string[] args)
        {
            GenerateFractal(CommandLineOptions.Parse(args));
        }

        private static void GenerateFractal(CommandLineOptions options)
        {
            using (var bitmap = new Bitmap(options.Settings.Width, options.Settings.Height))
            {
                Polynomial polynomial = CreateDefaultPolynomial();
                Console.WriteLine(polynomial);
                Console.WriteLine(polynomial.Differentiate());

                var renderer = new NewtonFractalRenderer(new NewtonSolver(polynomial));
                renderer.Render(bitmap, options.Settings);
                bitmap.Save(options.OutputPath ?? DefaultOutputPath);
            }
        }

        private static Polynomial CreateDefaultPolynomial()
        {
            var polynomial = new Polynomial();
            polynomial.Add(new ComplexNumber { Real = 1 });
            polynomial.Add(ComplexNumber.Zero);
            polynomial.Add(ComplexNumber.Zero);
            polynomial.Add(new ComplexNumber { Real = 1 });
            return polynomial;
        }
    }
}
