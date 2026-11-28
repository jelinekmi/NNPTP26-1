using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1Tests
{
    [TestClass]
    public class PolynomialTests
    {
        [DataTestMethod]
        [DataRow(0, 1)]
        [DataRow(1, 2)]
        [DataRow(2, 5)]
        public void EvaluatesRealPolynomial(double point, double expected)
        {
            Assert.AreEqual(new ComplexNumber { Real = expected }, CreateQuadratic().Evaluate(point));
        }

        [TestMethod]
        public void EvaluatesComplexPolynomial()
        {
            var polynomial = new Polynomial();
            polynomial.Add(new ComplexNumber { Real = 1, Imaginary = 2 });
            polynomial.Add(new ComplexNumber { Real = 3, Imaginary = 4 });
            polynomial.Add(new ComplexNumber { Real = 5, Imaginary = 6 });
            Assert.AreEqual(new ComplexNumber { Real = -8, Imaginary = -1 },
                            polynomial.Evaluate(new ComplexNumber { Imaginary = 1 }));
        }

        [TestMethod]
        public void DerivativeDoesNotChangeOriginalPolynomial()
        {
            Polynomial original = CreateQuadratic();
            Polynomial derivative = original.Differentiate();
            Assert.AreEqual(new ComplexNumber { Real = 6 }, derivative.Evaluate(3));
            Assert.AreEqual(new ComplexNumber { Real = 10 }, original.Evaluate(3));
            derivative.Coefficients[1].Real = 99;
            Assert.AreEqual(1.0, original.Coefficients[2].Real);
        }

        [TestMethod]
        public void EmptyPolynomialAndConstantDerivativeReturnSharedZero()
        {
            Assert.AreSame(ComplexNumber.Zero, new Polynomial().Evaluate(2));
            var constant = new Polynomial();
            constant.Add(new ComplexNumber { Real = 7 });
            Assert.AreSame(ComplexNumber.Zero, constant.Differentiate().Evaluate(2));
        }

        [TestMethod]
        public void FormatsCoefficientsInAscendingOrder()
        {
            Assert.AreEqual("(1 + 0i) + (0 + 0i)x + (1 + 0i)xx", CreateQuadratic().ToString());
        }

        [TestMethod]
        public void CoefficientCollectionRetainsItsOriginalMutability()
        {
            var polynomial = new Polynomial();
            polynomial.Coefficients = new List<ComplexNumber> { new ComplexNumber { Real = 7 } };
            Assert.AreEqual(new ComplexNumber { Real = 7 }, polynomial.Evaluate(2));
            polynomial.Add(null);
            Assert.IsNull(polynomial.Coefficients[1]);
        }

        private static Polynomial CreateQuadratic()
        {
            var polynomial = new Polynomial();
            polynomial.Add(new ComplexNumber { Real = 1 });
            polynomial.Add(ComplexNumber.Zero);
            polynomial.Add(new ComplexNumber { Real = 1 });
            return polynomial;
        }
    }
}
