using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{

    public class GetPromotionPriceRequest : RequestModel
    {
        public string ExtendIn { get; set; }

        public List<string> VCodes { get; set; }

        public string DiscountList { get; set; }

        /// <summary>
        /// 用户选择的收货地址ID
        /// </summary>
        public long? addrId { get; set; }

        /// <summary>
        /// 使用的积分
        /// </summary>
        public decimal UseBonus { get; set; }

        /// <summary>
        /// 0 获取用户可抵扣最大 积分  1 获取用户手动输入积分抵扣金额
        /// </summary>
        public int Type { get; set; }

        public long gaID { get; set; }
        public long gLadderID { get; set; }
        public long gOrderID { get; set; }
    }
}
