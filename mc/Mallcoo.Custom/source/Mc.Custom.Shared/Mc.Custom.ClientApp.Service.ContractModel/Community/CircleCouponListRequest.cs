using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 获取券列表的请求体
    /// </summary>
    public class CircleCouponListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 排序字段
        /// </summary>
        public string SortBy { get; set; }
        /// <summary>
        /// 券种类
        /// </summary>
        public List<CouponCenter.Enum.CardVoucherType> Type { get; set; } = new List<CouponCenter.Enum.CardVoucherType>();
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long CircleID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    /// <summary>
    ///获取券列表的返回体
    /// </summary>
    public class CircleCouponListResponse :ResponseModel< List<CircleCouponModel>>{ }
}
