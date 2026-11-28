namespace NNPTPZ1
{
    internal sealed class CommandLineOptions
    {
        internal FractalSettings Settings { get; }
        internal string OutputPath { get; }

        private CommandLineOptions(FractalSettings settings, string outputPath)
        {
            Settings = settings;
            OutputPath = outputPath;
        }

        internal static CommandLineOptions Parse(string[] args)
        {
            int width = int.Parse(args[0]);
            int height = int.Parse(args[1]);
            ComplexPlaneBounds bounds = ParseBounds(args);
            return new CommandLineOptions(new FractalSettings(width, height, bounds), args[6]);
        }

        private static ComplexPlaneBounds ParseBounds(string[] args) => new ComplexPlaneBounds(
            double.Parse(args[2]), double.Parse(args[3]), double.Parse(args[4]), double.Parse(args[5]));
    }
}
