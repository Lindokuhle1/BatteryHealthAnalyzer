using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatteryHealthAnalyzer.Domain
{
    public class BatteryHealthResult
    {
        public double HealthScore { get; set; }
        public string Alert { get; set; }

    }
}
