using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatteryHealthAnalyzer.Domain
{
    public class BatteryReading
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public double Voltage { get; set; } // Voltage in Volts
        public double Current { get; set; } 
     
        public double Temperature { get; set; } // Temperature in Celsius
    }
}
