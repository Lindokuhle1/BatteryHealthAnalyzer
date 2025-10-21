using BatteryHealthAnalyzer.Domain;
using BatteryHealthAnalyzer.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatteryHealthAnalyzer.Application.Service_Implementation
{
    public class BatteryAnalyzerService : IBatteryAnalyzer
    {
        public BatteryHealthResult Analyze(BatteryReading reading)
        {
            // Simple scoring logic
            double score = 100;

            // Voltage check
            if (reading.Voltage < 3.2) score -= 30;
            else if (reading.Voltage < 3.5) score -= 10;

            // Current check
            if (Math.Abs(reading.Current) > 5) score -= 20;

            // Temperature check
            if (reading.Temperature > 45 || reading.Temperature < 0) score -= 30;
            else if (reading.Temperature > 40) score -= 10;

            // Determine alert
            string alert = score > 70 ? "Normal" : score > 40 ? "Warning" : "Critical";

            return new BatteryHealthResult
            {
                HealthScore = Math.Max(0, score),
                Alert = alert
            };
        }
    }
}
