using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 商场ID/商户ID查询用户列表入参
    /// </summary>
    public class GetUserListByMIDParam : BasePageParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 状态查询  默认为1正常
        /// </summary>
        public int? Status { get; set; } = 1;

        /// <summary>
        /// 用户类型
        /// 支持用户类型查询，不传值默以MallID查询商场用户，以ShopID查询商户用户
        /// </summary>
        public List<int> identityType { get; set; }
    }
}
