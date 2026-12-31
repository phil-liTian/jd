using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 查询第三方券商品详情-request
    /// </summary>
    public class GetThirdCouponProductDetailRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public string ProductId { get; set; }
    }

    /// <summary>
    /// 查询第三方券详情-response
    /// </summary>
    public class GetThirdCouponProductDetailResponse : ResponseModel<ThirdCouponProduct>
    {
    }

    public class ThirdCouponProduct
    {
        public string BeginDate { get; set; }
        public int CouponType { get; set; }
        public string EndDate { get; set; }
        public string Id { get; set; }
        public string IssueBeginDate { get; set; }
        public string IssueEndDate { get; set; }
        public string IssueWay { get; set; }
        public string Name { get; set; }
        public string OrgCode { get; set; }
        public int ReceiptHour { get; set; }
        public string Remark { get; set; }
        public List<string> Shops { get; set; }
        public int SingleLimit { get; set; }
        public int Status { get; set; }
        public int Stock { get; set; }
        public string UseCondition { get; set; }
        public int? UseLimitValue { get; set; }
        public float? Value { get; set; }
    }
}
