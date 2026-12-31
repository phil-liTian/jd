using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 查询会员权益信息
    /// </summary>
    public class CardLevelRightResponse : ResponseModel<CardLevelRightModel>
    {
    }

    public class CardLevelRightModel
    {
        /// <summary>
        /// 卡级别
        /// </summary>
        public string  CardLevel { get; set; }

        /// <summary>
        /// 停车券时长
        /// </summary>
        public int Hours { get; set; }

        /// <summary>
        /// 券类别
        /// </summary>
        public string CouponType { get; set; } = "停车券";

        /// <summary>
        /// 券说明
        /// </summary>
        public string CouponExp { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string UsefulTime { get; set; }
    }
}
