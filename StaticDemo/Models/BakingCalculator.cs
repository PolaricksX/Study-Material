namespace StaticDemo.Models
{
    static class BakingCalculator
    {
        //constants
        public const int BAKING_TIME = 1;

        //Full static property
        private static double _sugarConversionRate;

        public static double SugarConversionRate
        {
            get { return _sugarConversionRate; }
            set
            {
                if (value > 0) _sugarConversionRate = value;
            }
        }

        //Short static property
        public static string MeasuringUnit { get; set; }

        //static constructor: no access modifies or parameters
        static BakingCalculator()
        {
            MeasuringUnit = "Metric";
            SugarConversionRate = 0.8;
        }

        //static method
        public static double GramsToTeaspoons(double grams)
        {
            return grams * _sugarConversionRate;
        }

    }
}
