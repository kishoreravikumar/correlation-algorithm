using System;
using System.Collections.Generic;
using System.Linq;

namespace CorrelationAlgorithm
{
    /// <summary>
    /// Implementation of Pearson Correlation Coefficient algorithm
    /// </summary>
    public static class PearsonCorrelation
    {
        /// <summary>
        /// Calculates the Pearson correlation coefficient between two datasets
        /// </summary>
        /// <param name="x">First dataset</param>
        /// <param name="y">Second dataset</param>
        /// <returns>Pearson correlation coefficient (-1 to 1)</returns>
        /// <exception cref="ArgumentException">Thrown when datasets have different lengths or are empty</exception>
        /// <exception cref="ArgumentNullException">Thrown when datasets are null</exception>
        public static double Calculate(IEnumerable<double> x, IEnumerable<double> y)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            if (y == null) throw new ArgumentNullException(nameof(y));

            var xArray = x.ToArray();
            var yArray = y.ToArray();

            if (xArray.Length == 0 || yArray.Length == 0)
                throw new ArgumentException("Datasets cannot be empty");

            if (xArray.Length != yArray.Length)
                throw new ArgumentException("Datasets must have the same length");

            return CalculateCorrelation(xArray, yArray);
        }

        /// <summary>
        /// Internal method to calculate Pearson correlation coefficient
        /// </summary>
        private static double CalculateCorrelation(double[] x, double[] y)
        {
            int n = x.Length;
            
            // Calculate means
            double meanX = x.Average();
            double meanY = y.Average();

            // Calculate numerator and denominators
            double numerator = 0;
            double sumSquaredDeviationsX = 0;
            double sumSquaredDeviationsY = 0;

            for (int i = 0; i < n; i++)
            {
                double deviationX = x[i] - meanX;
                double deviationY = y[i] - meanY;

                numerator += deviationX * deviationY;
                sumSquaredDeviationsX += deviationX * deviationX;
                sumSquaredDeviationsY += deviationY * deviationY;
            }

            // Calculate denominator
            double denominator = Math.Sqrt(sumSquaredDeviationsX * sumSquaredDeviationsY);

            // Handle edge case where one or both variables have zero variance
            if (Math.Abs(denominator) < double.Epsilon)
                return 0;

            return numerator / denominator;
        }

        /// <summary>
        /// Interprets the correlation coefficient value
        /// </summary>
        /// <param name="correlation">The correlation coefficient</param>
        /// <returns>String description of the correlation strength</returns>
        public static string InterpretCorrelation(double correlation)
        {
            double absCorr = Math.Abs(correlation);
            string direction = correlation >= 0 ? "positive" : "negative";

            return absCorr switch
            {
                >= 0.9 => $"Very strong {direction} correlation",
                >= 0.7 => $"Strong {direction} correlation",
                >= 0.5 => $"Moderate {direction} correlation",
                >= 0.3 => $"Weak {direction} correlation",
                >= 0.1 => $"Very weak {direction} correlation",
                _ => "No correlation"
            };
        }
    }
}
