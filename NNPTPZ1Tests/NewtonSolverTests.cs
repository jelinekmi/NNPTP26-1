using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1Tests
{
    [TestClass]
    public class NewtonSolverTests
    {
        [DataTestMethod]
        [DataRow(-2.0, 0.0, -1.0, 0.0)]
        [DataRow(1.0, 1.0, 0.5, 0.8660254037844386)]
        [DataRow(1.0, -1.0, 0.5, -0.8660254037844386)]
        public void ConvergesToEachCubicRootUsingTheOriginalStoppingRule(
            double real, double imaginary, double expectedReal, double expectedImaginary)
        {
            float iterations;
            ComplexNumber root = new NewtonSolver(CreateCubic()).FindRoot(
                new ComplexNumber { Real = real, Imaginary = (float)imaginary }, out iterations);
            Assert.AreEqual(expectedReal, root.Real, 0.000001);
            Assert.AreEqual(expectedImaginary, root.Imaginary, 0.000001);
            Assert.IsTrue(iterations >= 30);
        }

        [TestMethod]
        public void PreservesTheOriginalOffsetAtTheOrigin()
        {
            var start = new ComplexNumber();
            float iterations;
            new NewtonSolver(CreateCubic()).FindRoot(start, out iterations);
            Assert.AreEqual(0.0001, start.Real);
            Assert.AreEqual(0.0001f, start.Imaginary);
        }

        [TestMethod]
        public void NonFiniteCorrectionsRetainTheOriginalStoppingRule()
        {
            var constant = new Polynomial();
            constant.Add(new ComplexNumber { Real = 1 });
            float iterations;
            ComplexNumber root = new NewtonSolver(constant).FindRoot(
                new ComplexNumber { Real = 1, Imaginary = 1 }, out iterations);
            Assert.AreEqual(30f, iterations);
            Assert.IsTrue(double.IsNaN(root.Real));
            Assert.IsTrue(float.IsNaN(root.Imaginary));
        }

        [TestMethod]
        public void PolynomialIsNotReplacedByASnapshot()
        {
            var polynomial = new Polynomial();
            polynomial.Add(new ComplexNumber { Real = -1 });
            polynomial.Add(new ComplexNumber { Real = 1 });
            var solver = new NewtonSolver(polynomial);
            polynomial.Coefficients[0].Real = -2;
            float iterations;
            ComplexNumber root = solver.FindRoot(new ComplexNumber { Real = 1, Imaginary = 1 }, out iterations);
            Assert.AreEqual(2.0, root.Real);
        }

        internal static Polynomial CreateCubic()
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
