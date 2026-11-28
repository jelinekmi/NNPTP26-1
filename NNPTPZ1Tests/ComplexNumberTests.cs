using System;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1.Mathematics;

namespace NNPTPZ1Tests
{
    [TestClass]
    public class ComplexNumberTests
    {
        [TestMethod]
        public void ArithmeticDoesNotMutateOperands()
        {
            var first = new ComplexNumber { Real = 10, Imaginary = 20 };
            var second = new ComplexNumber { Real = 1, Imaginary = 2 };
            Assert.AreEqual(new ComplexNumber { Real = 11, Imaginary = 22 }, first.Add(second));
            Assert.AreEqual(new ComplexNumber { Real = 9, Imaginary = 18 }, first.Subtract(second));
            Assert.AreEqual(new ComplexNumber { Real = -30, Imaginary = 40 }, first.Multiply(second));
            Assert.AreEqual(new ComplexNumber { Real = 10 }, first.Divide(second));
            Assert.AreEqual(new ComplexNumber { Real = 10, Imaginary = 20 }, first);
            Assert.AreEqual(new ComplexNumber { Real = 1, Imaginary = 2 }, second);
        }

        [TestMethod]
        public void DivisionPreservesTheOriginalComplexResultAndZeroHandling()
        {
            ComplexNumber result = new ComplexNumber { Real = 3, Imaginary = 2 }
                .Divide(new ComplexNumber { Real = 1, Imaginary = -1 });
            Assert.AreEqual(0.5, result.Real);
            Assert.AreEqual(2.5f, result.Imaginary);
            ComplexNumber dividedByZero = result.Divide(ComplexNumber.Zero);
            Assert.IsTrue(double.IsNaN(dividedByZero.Real));
            Assert.IsTrue(float.IsNaN(dividedByZero.Imaginary));
        }

        [TestMethod]
        public void ZeroRemainsASharedValue()
        {
            Assert.AreSame(ComplexNumber.Zero, ComplexNumber.Zero);
        }

        [TestMethod]
        public void EqualityPreservesTheOriginalNaNBehavior()
        {
            var number = new ComplexNumber { Real = double.NaN };
            Assert.IsFalse(number.Equals(number));
            Assert.IsFalse(number.Equals(null));
            Assert.IsFalse(number.Equals("text"));
            Assert.AreEqual(new ComplexNumber { Real = 1, Imaginary = -1 },
                            new ComplexNumber { Real = 1, Imaginary = -1 });
        }

        [DataTestMethod]
        [DataRow(1.0, 1.0, 0.7853981633974483)]
        [DataRow(-1.0, 1.0, -0.7853981633974483)]
        [DataRow(-1.0, -1.0, 0.7853981633974483)]
        [DataRow(1.0, -1.0, -0.7853981633974483)]
        public void AngleRetainsTheOriginalAtanCalculation(double real, double imaginary, double expected)
        {
            var number = new ComplexNumber { Real = real, Imaginary = (float)imaginary };
            Assert.AreEqual(expected, number.GetAngleInRadians(), 1e-15);
        }

        [TestMethod]
        public void ComputesMagnitude()
        {
            Assert.AreEqual(5.0, new ComplexNumber { Real = 3, Imaginary = 4 }.GetMagnitude());
        }

        [DataTestMethod]
        [DataRow("en-US", "(1.5 + -2.5i)")]
        [DataRow("cs-CZ", "(1,5 + -2,5i)")]
        public void FormattingUsesTheCurrentCulture(string culture, string expected)
        {
            CultureInfo original = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
                Assert.AreEqual(expected, new ComplexNumber { Real = 1.5, Imaginary = -2.5f }.ToString());
                Assert.AreEqual("(0 + 0i)", ComplexNumber.Zero.ToString());
            }
            finally
            {
                CultureInfo.CurrentCulture = original;
            }
        }

        [TestMethod]
        public void NullOperandsKeepTheirOriginalExceptionType()
        {
            var number = new ComplexNumber();
            Assert.ThrowsException<NullReferenceException>(() => number.Add(null));
            Assert.ThrowsException<NullReferenceException>(() => number.Subtract(null));
            Assert.ThrowsException<NullReferenceException>(() => number.Multiply(null));
            Assert.ThrowsException<NullReferenceException>(() => number.Divide(null));
        }
    }
}
