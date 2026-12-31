using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Report
{
    public class KWGShopAndCouponRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public List<long> MallIds { get; set; }
        public List<string> CVRNos { get; set; }
        //public DateTime StartDate { get; set; }
        //public DateTime EndDate { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    /// <summary>
    /// 合景集团 - 店铺和券
    /// </summary>
    public class KWGShopAndCouponResponse : ResponseModel<List<KWGShopAndCouponResponseItem>>
    { }
    public class KWGShopAndCouponResponseItem
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActivityName { get; set; }
        /// <summary>
        /// 活动类型
        /// </summary>
        public string ActivityType { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 券面值
        /// </summary>
        public double CouponAmount { get; set; }
        /// <summary>
        /// 券成本
        /// </summary>
        public double CouponCost { get; set; }
        /// <summary>
        /// 券购买金额
        /// </summary>
        public double CouponPrice { get; set; }
        /// <summary>
        /// 发券数
        /// </summary>
        public int Send { get; set; }
        /// <summary>
        /// 发券总面值
        /// </summary>
        public double SendAmount { get { return Send * CouponAmount; } }
        /// <summary>
        /// 收券数
        /// </summary>
        public int Used { get; set; }
        /// <summary>
        /// 收券总面值
        /// </summary>
        public double UsedAmount { get { return Used * CouponAmount; } }
        /// <summary>
        /// 页面关联ID
        /// </summary>
        public string PageId { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponId { get; set; }
        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CVRNo { get; set; }
    }
}
