using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 券信息
    /// </summary>
    public class CouponMergeSearchParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

       
        /// <summary>
        /// 旧用户ID
        /// </summary>
        public long oldUserID { get; set; }

        /// <summary>
        /// 新用户ID
        /// </summary>
        public long newUserID { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string userName { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string nickName { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string cardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }
    }
}
