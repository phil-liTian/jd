using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.Order
{
    /// <summary>
    /// 付费会员确认订单 入参DTO
    /// </summary>
    public class OrderConfirmRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 兑换码
        /// </summary>
        public string RedeemCode { get; set; }

        /// <summary>
        /// 指定卡级ID,可为空
        /// </summary>
        public long? CardLevelID { get; set; }
    }

    /// <summary>
    /// 获取当前卡级下价格规格
    /// </summary>
    public class GetPriceSpecRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        ///  兑换码规格ID，大于0时表示当前是兑换码兑换
        /// </summary>
        public long SpecifiedSkuID { get; set; }

        /// <summary>
        /// 卡级信息
        /// </summary>
        public long CardLevelID { get; set; }

    }
}
