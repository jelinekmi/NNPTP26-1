using NNPTPZ1.Mathematics;

namespace NNPTPZ1
{
    public sealed class FractalSettings
    {
        private readonly double realStep;
        private readonly double imaginaryStep;

        public int Width { get; }
        public int Height { get; }
        public ComplexPlaneBounds Bounds { get; }

        public FractalSettings(int width, int height, ComplexPlaneBounds bounds)
        {
            Width = width;
            Height = height;
            Bounds = bounds;
            realStep = (bounds.MaxReal - bounds.MinReal) / width;
            imaginaryStep = (bounds.MaxImaginary - bounds.MinImaginary) / height;
        }

        public ComplexNumber GetPoint(int column, int row) => new ComplexNumber
        {
            Real = Bounds.MinReal + column * realStep,
            Imaginary = (float)(Bounds.MinImaginary + row * imaginaryStep)
        };
    }
}
