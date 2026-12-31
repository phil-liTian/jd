using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.Options
{
    public class RestaurantOptions
    {
        /// <summary>
        /// 是否启用签到距离限制(0:不启用，1启用)
        /// </summary>
        public int ISCheckinDistanceLimit { get; set; }
    }
}
