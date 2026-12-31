using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{
    /// <summary>
    /// 节假日
    /// </summary>
    public class GetHolidayResponse
    {
        /// <summary>
        /// 日期
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 是否工作日
        /// </summary>
        public bool IsWeekday { get; set; }
        /// <summary>
        /// 是否周末
        /// </summary>
        public bool IsWeekend { get; set; }
        /// <summary>
        /// 节假日名称
        /// </summary>
        public string HolidayName { get; set; }
        /// <summary>
        /// 节假日类型
        /// </summary>
        public string HolidayType { get; set; }

        /// <summary>
        /// 星期
        /// </summary>
        public string DayOfWeek { get; set; }


    }


}
