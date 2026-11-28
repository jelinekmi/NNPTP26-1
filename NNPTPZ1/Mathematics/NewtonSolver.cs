using System;

namespace NNPTPZ1.Mathematics
{
    public sealed class NewtonSolver
    {
        private const int RequiredSmallSteps = 30;
        private const double LargeStepThresholdSquared = 0.5;
        private const double RealAxisOffset = 0.0001;
        private const float ImaginaryAxisOffset = 0.0001f;
        private readonly Polynomial polynomial;
        private readonly Polynomial derivative;

        public NewtonSolver(Polynomial polynomial)
        {
            this.polynomial = polynomial;
            derivative = polynomial.Differentiate();
        }

        public ComplexNumber FindRoot(ComplexNumber start, out float iterationCount)
        {
            ComplexNumber root = OffsetAxisPoint(start);
            iterationCount = 0;
            for (int smallSteps = 0; smallSteps < RequiredSmallSteps; smallSteps++)
            {
                ComplexNumber difference = polynomial.Evaluate(root).Divide(derivative.Evaluate(root));
                root = root.Subtract(difference);
                if (IsLargeStep(difference)) smallSteps--;
                iterationCount++;
            }
            return root;
        }

        private static ComplexNumber OffsetAxisPoint(ComplexNumber point)
        {
            if (point.Real == 0) point.Real = RealAxisOffset;
            if (point.Imaginary == 0) point.Imaginary = ImaginaryAxisOffset;
            return point;
        }

        private static bool IsLargeStep(ComplexNumber difference) =>
            Math.Pow(difference.Real, 2) + Math.Pow(difference.Imaginary, 2) >= LargeStepThresholdSquared;
    }
}
