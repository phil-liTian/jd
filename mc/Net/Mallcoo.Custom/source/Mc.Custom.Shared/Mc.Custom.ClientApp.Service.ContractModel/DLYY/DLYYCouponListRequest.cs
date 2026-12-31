using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.DLYY
{
    public class DLYYCouponListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// 券状态(2全部,1可用)
        /// </summary>
        public string CouponStatus { get; set; }
        /// <summary>
        /// 会员ID
        /// </summary>
        public string cardID { get; set; }
        /// <summary>
        /// 是否显示余额为0
        /// </summary>
        public int balanceType { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int pageIndex { get; set; }
        /// <summary>
        /// 单页数量
        /// </summary>
        public int pageSize { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
}
