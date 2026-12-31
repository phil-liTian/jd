using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.Util
{
    public static class DiagnoseHelper
    {
        public static List<KeyValuePair<string, DateTime>> CreateEventTimes()
        {
            List<KeyValuePair<string, DateTime>> eventTimes = new List<KeyValuePair<string, DateTime>>();
            eventTimes.Add(new KeyValuePair<string, DateTime>("start", DateTime.Now));
            return eventTimes;
        }

        public static string PrintEventTimes(List<KeyValuePair<string, DateTime>> eventTimes)
        {
            StringBuilder info = new StringBuilder();

            eventTimes.Add(new KeyValuePair<string, DateTime>("stop", DateTime.Now));
            info.AppendLine(string.Format("total used {0}ms", (eventTimes[eventTimes.Count - 1].Value - eventTimes[0].Value).TotalMilliseconds));

            for (int i = 0; i < eventTimes.Count - 1; i++)
            {
                KeyValuePair<string, DateTime> e1 = eventTimes[i];
                KeyValuePair<string, DateTime> e2 = eventTimes[i + 1];
                string eventName = e1.Key;
                TimeSpan usedTime = e2.Value - e1.Value;
                info.AppendLine(string.Format("{0} used {1}ms", eventName, usedTime.TotalMilliseconds));
            }

            return info.ToString();
        }
    }
}
