using ShoppingMall.Enum.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 获取批量下单退单列表
    /// </summary>
    public class GetBCustomReturnOrderRequest:PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 批量下单单号
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 下单手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 退单状态
        /// </summary>
        public BCReturnStatus BCReturnStatus { get; set; }

        /// <summary>
        /// 申请时间-开始时间
        /// </summary>
        public DateTime? ApplyStartTime { get; set; }

        /// <summary>
        /// 申请时间-结束时间
        /// </summary>
        public DateTime? ApplyEndTime { get; set; }

        /// <summary>
        /// 退款成功时间-开始时间
        /// </summary>
        public DateTime? CompleteStartTime { get; set; }

        /// <summary>
        /// 退款成功时间-结束时间
        /// </summary>
        public DateTime? CompleteEndTime { get; set; }
    }
}
