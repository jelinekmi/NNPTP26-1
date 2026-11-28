using System;
using System.Drawing;
using System.Security.Cryptography;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1Tests
{
    [TestClass]
    public class FractalTests
    {
        [TestMethod]
        public void MapsCoordinatesWithTheOriginalStepsAndPrecision()
        {
            var settings = new FractalSettings(8, 4, new ComplexPlaneBounds(-2, 2, -1, 1));
            Assert.AreEqual(new ComplexNumber { Real = -2, Imaginary = -1 }, settings.GetPoint(0, 0));
            Assert.AreEqual(new ComplexNumber { Real = 1.5, Imaginary = 0.5f }, settings.GetPoint(7, 3));
        }

        [DataTestMethod]
        [DataRow(8, 4)]
        [DataRow(4, 8)]
        public void RectangularImagesKeepTheOriginalFailure(int width, int height)
        {
            var renderer = new NewtonFractalRenderer(new NewtonSolver(NewtonSolverTests.CreateCubic()));
            using (var bitmap = new Bitmap(width, height))
            {
                var settings = new FractalSettings(width, height, new ComplexPlaneBounds(-2, 2, -2, 2));
                Assert.ThrowsException<ArgumentOutOfRangeException>(() => renderer.Render(bitmap, settings));
            }
        }

        [TestMethod]
        public void PreservesTheOriginalRootColorIndexing()
        {
            var renderer = new NewtonFractalRenderer(new NewtonSolver(NewtonSolverTests.CreateCubic()));
            using (var bitmap = new Bitmap(2, 2))
            {
                renderer.Render(bitmap, new FractalSettings(2, 2, new ComplexPlaneBounds(-1, -0.8, 0, 1)));
                Assert.AreEqual(Color.FromArgb(0, 0, 195).ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
                Assert.AreEqual(Color.FromArgb(195, 0, 0).ToArgb(), bitmap.GetPixel(1, 0).ToArgb());
            }
        }

        [TestMethod]
        public void SquareImageMatchesTheOriginalPixelDigest()
        {
            var renderer = new NewtonFractalRenderer(new NewtonSolver(NewtonSolverTests.CreateCubic()));
            using (var bitmap = new Bitmap(32, 32))
            {
                renderer.Render(bitmap, new FractalSettings(32, 32, new ComplexPlaneBounds(-2, 2, -2, 2)));
                Assert.AreEqual("E1A879DD6042DF1CBFA22A616BE8B014925BBE502DC8A85EB0C25D4D13B97536",
                                GetPixelDigest(bitmap));
            }
        }

        private static string GetPixelDigest(Bitmap bitmap)
        {
            var pixels = new byte[bitmap.Width * bitmap.Height * 3];
            int offset = 0;
            for (int row = 0; row < bitmap.Height; row++)
            {
                for (int column = 0; column < bitmap.Width; column++)
                {
                    Color color = bitmap.GetPixel(column, row);
                    pixels[offset++] = color.R;
                    pixels[offset++] = color.G;
                    pixels[offset++] = color.B;
                }
            }
            using (var hash = SHA256.Create())
                return BitConverter.ToString(hash.ComputeHash(pixels)).Replace("-", "");
        }
    }
}
