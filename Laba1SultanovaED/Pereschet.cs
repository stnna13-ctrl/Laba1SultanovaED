using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba1SultanovaED
{
    public class Pereschet
    {
        public decimal Rate { get; }

        public Pereschet(decimal rate)
        {
            Rate = rate;
        }

        public decimal RubToEur(decimal rub)
        {
            return Decimal.Round(rub * Rate, 2, MidpointRounding.AwayFromZero);
        }

        public string Format(decimal value)
        {
            return value.ToString("0.00", CultureInfo.InvariantCulture) + " €";
        }

        public decimal Increase(decimal eurPrice, decimal percent)
        {
            decimal coefficient = 1 + percent / 100m;
            return Decimal.Round(eurPrice * coefficient, 2, MidpointRounding.AwayFromZero);
        }
    }
}

