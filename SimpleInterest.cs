namespace CalculatorSimpleInterest
{
    public class SimpleInterest
    {
        public double Calculate(double principal, double roiInterest, double year)
        {
            return (principal * roiInterest * year) / 100;
        }
    }
}
