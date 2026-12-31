using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Response
{
    /// <summary>
    /// 会员查询
    /// </summary>
    public class MemberQueryModel
    {
        /// <summary>
        /// 实体卡
        /// </summary>
        public string cardNo { get; set; }

        /// <summary>
        /// 机构号
        /// </summary>
        public string orgId { get; set; }

        /// <summary>
        /// 余额 单位：元
        /// </summary>
        public string balance { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public string score { get; set; }

    }
}
