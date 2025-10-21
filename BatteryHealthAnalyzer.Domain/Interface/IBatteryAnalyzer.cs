using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatteryHealthAnalyzer.Domain.Interface
{
    public interface IBatteryAnalyzer
    {
        BatteryHealthResult Analyze(BatteryReading reading);
    }
}
