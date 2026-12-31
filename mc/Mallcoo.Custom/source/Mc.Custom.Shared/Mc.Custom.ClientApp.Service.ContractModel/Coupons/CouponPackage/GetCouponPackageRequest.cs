using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponPackage
{
    /// <summary>
    /// 查询大礼包
    /// </summary>
    public class GetCouponPackageRequest : BaseMallIdRequest, ISearchKey
    {
        /// <summary>
        /// 礼包ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mallID:{Mallid},ID:{ID}";
        }
    }

    /// <summary>
    /// 购买大礼包
    /// </summary>
    public class BuyCouponPackageRequest : BaseMallIdRequest, ISearchKey
    {
        /// <summary>
        /// 礼包ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 购买的大礼包集合
        /// </summary>
        public List<BuyPackageModel> BuyPackages { get; set; }

        /// <summary>
        /// 支付成功回调页
        /// </summary>
        public string CallbackUrl { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mallID:{Mallid},ID:{ID}";
        }


    }

    public class BuyPackageModel
    {
        /// <summary>
        /// 礼包ID
        /// </summary>
        public string PackageID { get; set; }

        /// <summary>
        /// 个数(从指定可选券中选择的券的个数，可不传默认为1)
        /// </summary>
        public int Num { get; set; } = 1;

        /// <summary>
        /// 购买的券ID集合
        /// </summary>
        public List<long> CouponIDs { get; set; }
    }

    /// <summary>
    /// 取消订单
    /// </summary>
    public class CancelOrderRequest:RequestModel,ISearchKey {
        public long ID { get; set; }

        public string GetSearchKey()
        {
            return $"{ID}";
        }
    }

    /// <summary>
    /// 取消订单
    /// </summary>
    public class OrderDetailRequest : BaseMallIdRequest, ISearchKey
    {
        public long ID { get; set; }

        public string GetSearchKey()
        {
            return $"{ID}";
        }
    }

    public class PackageOrderModel {
        /// <summary>
        /// 礼包名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 业务ID
        /// </summary>
        public string BussinessID { get; set; }

        ///// <summary>
        ///// 礼包券
        ///// </summary>
        //public List<OrderCouponModel> OrderCoupons { get; set; }
    }

    public class OrderCouponModel
    {
        /// <summary>
        /// 套餐名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 券详情
        /// </summary>
        public List<OrderCouponDetailModel> CouponDetails { get; set; }
    }

    public class OrderCouponDetailModel
    {
        /// <summary>
        /// 业务ID
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
    }
}
