using System;
using System.Collections.Generic;
using System.Drawing;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1
{
    public sealed class NewtonFractalRenderer
    {
        private const double RootDistanceSquared = 0.01;
        private const int ShadingPerIteration = 2;
        private const int MaxColorChannel = 255;
        private static readonly Color[] Palette =
        {
            Color.Red, Color.Blue, Color.Green, Color.Yellow, Color.Orange,
            Color.Fuchsia, Color.Gold, Color.Cyan, Color.Magenta
        };
        private readonly NewtonSolver solver;

        public NewtonFractalRenderer(NewtonSolver solver)
        {
            this.solver = solver;
        }

        public void Render(Bitmap bitmap, FractalSettings settings)
        {
            var roots = new List<ComplexNumber>();
            // Keep the original traversal, including its rectangular-image limitation.
            for (int row = 0; row < settings.Width; row++)
            {
                for (int column = 0; column < settings.Height; column++)
                {
                    ComplexNumber point = settings.GetPoint(column, row);
                    bitmap.SetPixel(column, row, GetPixelColor(point, roots));
                }
            }
        }

        private Color GetPixelColor(ComplexNumber point, List<ComplexNumber> roots)
        {
            float iterations;
            ComplexNumber root = solver.FindRoot(point, out iterations);
            int rootIndex = FindOrAddRoot(roots, root);
            return Shade(Palette[rootIndex % Palette.Length], iterations);
        }

        private static int FindOrAddRoot(List<ComplexNumber> roots, ComplexNumber root)
        {
            int match = -1;
            for (int index = 0; index < roots.Count; index++)
                if (SquaredDistance(root, roots[index]) <= RootDistanceSquared) match = index;
            if (match >= 0) return match;

            roots.Add(root);
            // Retain the original index for a newly encountered root.
            return roots.Count;
        }

        private static double SquaredDistance(ComplexNumber first, ComplexNumber second) =>
            Math.Pow(first.Real - second.Real, 2) + Math.Pow(first.Imaginary - second.Imaginary, 2);

        private static Color Shade(Color color, float iterations)
        {
            int shade = (int)iterations * ShadingPerIteration;
            return Color.FromArgb(ClampChannel(color.R - shade),
                                  ClampChannel(color.G - shade),
                                  ClampChannel(color.B - shade));
        }

        private static int ClampChannel(int value) => Math.Min(Math.Max(0, value), MaxColorChannel);
    }
}
