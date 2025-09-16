namespace CalculatorLib
{
    /// <summary>
    /// A Shared Calculator class
    /// </summary>
    public class SharedCalc
    {
        /// <summary>
        /// Adds two numbers, in this case doubles, together
        /// </summary>
        /// <param name="num1">First Number</param>
        /// <param name="num2">Second Number</param>
        /// <returns>double</returns>
        public double add(double num1, double num2)
        {
            return (num1 + num2);
        }

        /// <summary>
        /// Subtracts two numbers
        /// </summary>
        /// <param name="num1">First number</param>
        /// <param name="num2">Second number</param>
        /// <returns>double</returns>
        public double minus(double num1, double num2)
        {
            return (num1 - num2);
        }

        /// <summary>
        /// Multiplies one number by another
        /// </summary>
        /// <param name="num1">First number</param>
        /// <param name="num2">Second number</param>
        /// <returns>double</returns>
        public double times(double num1, double num2)
        {
            return (num1 * num2);
        }

        /// <summary>
        /// Divides a number against another
        /// </summary>
        /// <param name="num1">First number</param>
        /// <param name="num2">Second number</param>
        /// <returns>double</returns>
        public double divide(double num1, double num2)
        {
            return (num1 / num2);
        }

        /// <summary>
        /// Calculates the squareroot of a number
        /// </summary>
        /// <param name="num1">The number</param>
        /// <returns>double</returns>
        public double Squareroot(double num1)
        {
            return (Math.Sqrt(num1));
        }

        /// <summary>
        /// Calculates the NthRoot of a number
        /// </summary>
        /// <param name="num1">The Number</param>
        /// <param name="num2">The Root</param>
        /// <returns>double</returns>
        public double Numroot(double num1, double num2)
        {
            return Math.Pow(num1, 1.0 / num2);
        }

        /// <summary>
        /// Calculates a number to the power of another number
        /// </summary>
        /// <param name="num1">The number</param>
        /// <param name="num2">The exponent</param>
        /// <returns>double</returns>
        public double Exponent(double num1, double num2)
        {
            return Math.Pow(num1, num2);
        }

        /// <summary>
        /// Calculates the percentile of a number
        /// </summary>
        /// <param name="num1">The number</param>
        /// <param name="num2">The percent</param>
        /// <returns>double</returns>
        public double Percent(double num1, double num2)
        {
            return ((num2/100)*num1);
        }
    }
}
