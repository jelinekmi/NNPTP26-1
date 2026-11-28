namespace NNPTPZ1
{
    public sealed class ComplexPlaneBounds
    {
        public double MinReal { get; }
        public double MaxReal { get; }
        public double MinImaginary { get; }
        public double MaxImaginary { get; }

        public ComplexPlaneBounds(double minReal, double maxReal, double minImaginary, double maxImaginary)
        {
            MinReal = minReal;
            MaxReal = maxReal;
            MinImaginary = minImaginary;
            MaxImaginary = maxImaginary;
        }
    }
}
