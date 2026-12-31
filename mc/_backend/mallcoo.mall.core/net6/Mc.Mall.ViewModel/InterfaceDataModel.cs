using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ViewModel
{
    /// <summary>
    /// 抽奖、活动、优惠弹出
    /// </summary>
    public class InterfaceDataModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        public int TypeID { get; set; }

        public string Url { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 活动时间
        /// </summary>
        public string TicketTime { get; set; }

        /// <summary>
        /// 展示时间
        /// </summary>
        public string DisplayTime { get; set; }

        /// <summary>
        /// 是否报名
        /// </summary>
        public string IsSignUp { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

    }

    /// <summary>
    /// 抽奖
    /// </summary>
    public class LotterModel
    {
        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 抽奖名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 抽奖名称
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 显示开始时间
        /// </summary>
        public DateTime? ListDisplayTimeBegin { get; set; }

        /// <summary>
        /// 显示结束时间
        /// </summary>
        public DateTime? ListDisplayTimeEnd { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime DisplayTimeBegin { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime DisplayTimeEnd { get; set; }

    }
}
