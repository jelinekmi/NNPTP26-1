using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NNPTPZ1;

namespace NNPTPZ1Tests
{
    [TestClass]
    public class CommandLineTests
    {
        [DataTestMethod]
        [DataRow("en-US", "-2.5", "2.5")]
        [DataRow("cs-CZ", "-2,5", "2,5")]
        public void ParsingUsesTheCurrentCulture(string culture, string minimum, string maximum)
        {
            CultureInfo original = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
                var options = CommandLineOptions.Parse(new[] { "8", "8", minimum, maximum, "-2", "2", "out.png" });
                Assert.AreEqual(-2.5, options.Settings.Bounds.MinReal);
                Assert.AreEqual(2.5, options.Settings.Bounds.MaxReal);
            }
            finally
            {
                CultureInfo.CurrentCulture = original;
            }
        }

        [TestMethod]
        public void MissingAndMalformedArgumentsKeepTheirOriginalExceptionTypes()
        {
            Assert.ThrowsException<IndexOutOfRangeException>(() => CommandLineOptions.Parse(new string[0]));
            Assert.ThrowsException<NullReferenceException>(() => CommandLineOptions.Parse(null));
            Assert.ThrowsException<FormatException>(() => CommandLineOptions.Parse(
                new[] { "invalid", "8", "-2", "2", "-2", "2", "out.png" }));
            Assert.ThrowsException<OverflowException>(() => CommandLineOptions.Parse(
                new[] { "2147483648", "8", "-2", "2", "-2", "2", "out.png" }));
        }

        [TestMethod]
        public void DoesNotAddArgumentValidationOrRejectExtraArguments()
        {
            var options = CommandLineOptions.Parse(new[] { "0", "-1", "2", "-2", "2", "-2", "", "extra" });
            Assert.AreEqual(0, options.Settings.Width);
            Assert.AreEqual(-1, options.Settings.Height);
            Assert.AreEqual("", options.OutputPath);
        }

        [TestMethod]
        public void ApplicationSavesTheOriginalImageDimensions()
        {
            string output = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".png");
            try
            {
                Program.Main(new[] { "16", "16", "-2", "2", "-2", "2", output });
                using (Image image = Image.FromFile(output))
                {
                    Assert.AreEqual(16, image.Width);
                    Assert.AreEqual(16, image.Height);
                }
            }
            finally
            {
                File.Delete(output);
            }
        }
    }
}
