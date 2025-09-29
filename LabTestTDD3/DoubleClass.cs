using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabTestTDD3
{
    public class RealNumber
    {
        private double number;

        public RealNumber(double initialNumber)
        {
            number = initialNumber;
        }

        public double Value
        {
            get => number;
            set => number = value;
        }

        public void IncreaseByPercent(double percent)
        {
            number += number * percent / 100.0;
        }

        public void DecreaseByPercent(double percent)
        {
            number -= number * percent / 100.0;
        }

        public void Add(double otherNumber)
        {
            number += otherNumber;
        }

        public override string ToString()
        {
            return number.ToString();
        }
    }
}
