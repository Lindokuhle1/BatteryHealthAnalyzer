using BatteryHealthAnalyzer.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatteryHealthAnalyzer.Infrastructure
{
    public class InMemoryBatteryStore
    {
        private readonly List<BatteryReading> _readings = new();
        public void Add(BatteryReading reading) => _readings.Add(reading);
        public IEnumerable<BatteryReading> GetAll() => _readings;
    }
}
