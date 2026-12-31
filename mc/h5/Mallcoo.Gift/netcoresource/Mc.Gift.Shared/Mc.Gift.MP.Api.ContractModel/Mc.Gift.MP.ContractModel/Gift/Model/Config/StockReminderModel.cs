using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Config
{
    public class StockReminderModel
    {
        /// <summary>
        /// 数量 -- 库存低于该值是即提醒对应人员
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 人员手机号码(多个手机号码以逗号分割)
        /// </summary>
        public string MobileList { get; set; } = "";

        /// <summary>
        /// 触发提醒开始时间
        /// </summary>
        public int StartHour { get; set; }

        /// <summary>
        /// 结束提醒时间
        /// </summary>
        public int EndHour { get; set; }
    }
}
