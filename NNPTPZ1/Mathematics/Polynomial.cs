using System.Collections.Generic;
using System.Text;

namespace NNPTPZ1.Mathematics
{
    /// <summary>Coefficients are ordered from the constant term upwards.</summary>
    public class Polynomial
    {
        public List<ComplexNumber> Coefficients { get; set; } = new List<ComplexNumber>();

        public void Add(ComplexNumber coefficient) => Coefficients.Add(coefficient);

        public Polynomial Differentiate()
        {
            var derivative = new Polynomial();
            for (int power = 1; power < Coefficients.Count; power++)
                derivative.Add(Coefficients[power].Multiply(new ComplexNumber { Real = power }));
            return derivative;
        }

        public ComplexNumber Evaluate(double point) => Evaluate(new ComplexNumber { Real = point });

        public ComplexNumber Evaluate(ComplexNumber point)
        {
            ComplexNumber result = ComplexNumber.Zero;
            for (int power = 0; power < Coefficients.Count; power++)
                result = result.Add(EvaluateTerm(Coefficients[power], point, power));
            return result;
        }

        private static ComplexNumber EvaluateTerm(ComplexNumber coefficient, ComplexNumber point, int power)
        {
            if (power == 0) return coefficient;

            ComplexNumber poweredPoint = point;
            for (int factor = 1; factor < power; factor++)
                poweredPoint = poweredPoint.Multiply(point);
            return coefficient.Multiply(poweredPoint);
        }

        public override string ToString()
        {
            var result = new StringBuilder();
            for (int power = 0; power < Coefficients.Count; power++)
            {
                if (power > 0) result.Append(" + ");
                result.Append(Coefficients[power]);
                result.Append('x', power);
            }
            return result.ToString();
        }
    }
}
