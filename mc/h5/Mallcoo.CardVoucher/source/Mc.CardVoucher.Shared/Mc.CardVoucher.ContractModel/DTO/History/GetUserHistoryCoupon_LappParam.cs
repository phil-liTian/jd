using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 获取商场下用户历史券数据【C端接口】
    /// </summary>
    public class GetUserHistoryCoupon_LappParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long uid { get; set; }
        /// <summary>
        /// 每页显示的数量
        /// </summary>
        public int pageSize { get; set; }
        /// <summary>
        /// 当前页最小ID[因为是倒序](首页则填写0)
        /// </summary>
        public long minID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetUserHistoryCoupon_LappParam()
        {
            pageSize = 10;
            minID = 0;
        }
    }
}
