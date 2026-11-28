using System;

namespace NNPTPZ1.Mathematics
{
    public class ComplexNumber
    {
        public static readonly ComplexNumber Zero = new ComplexNumber();

        public double Real { get; set; }
        public float Imaginary { get; set; }

        public ComplexNumber Add(ComplexNumber other) => new ComplexNumber
        {
            Real = Real + other.Real,
            Imaginary = Imaginary + other.Imaginary
        };

        public ComplexNumber Subtract(ComplexNumber other) => new ComplexNumber
        {
            Real = Real - other.Real,
            Imaginary = Imaginary - other.Imaginary
        };

        public ComplexNumber Multiply(ComplexNumber other) => new ComplexNumber
        {
            Real = Real * other.Real - Imaginary * other.Imaginary,
            Imaginary = (float)(Real * other.Imaginary + Imaginary * other.Real)
        };

        internal ComplexNumber Divide(ComplexNumber other)
        {
            ComplexNumber numerator = Multiply(new ComplexNumber { Real = other.Real, Imaginary = -other.Imaginary });
            double denominator = other.Real * other.Real + other.Imaginary * other.Imaginary;
            return new ComplexNumber
            {
                Real = numerator.Real / denominator,
                Imaginary = (float)(numerator.Imaginary / denominator)
            };
        }

        public double GetMagnitude() => Math.Sqrt(Real * Real + Imaginary * Imaginary);

        // The name reflects the original atan calculation, which returns radians.
        public double GetAngleInRadians() => Math.Atan(Imaginary / Real);

        public override bool Equals(object obj)
        {
            if (obj is ComplexNumber other)
                return other.Real == Real && other.Imaginary == Imaginary;
            return base.Equals(obj);
        }

        // Preserve the original identity hash behavior rather than change the equality contract.
        public override int GetHashCode() => base.GetHashCode();

        public override string ToString() => $"({Real} + {Imaginary}i)";
    }
}
