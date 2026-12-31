using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    /// 获取分账比例
    /// </summary>
    public class DistributeRateModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long ProjectID { get; set; }

        /// <summary>
        /// 平台佣金比例
        /// </summary>
        public PlatformInfoModel PlatformInfo { get; set; }

        /// <summary>
        /// 商品分账信息列表
        /// </summary>
        public List<DistProductModel> Products { get; set; }

        /// <summary>
        /// 分享人Id
        /// </summary>
        public long SharerID { get; set; }

        /// <summary>
        /// 分享人类型
        /// </summary>
        public int SharerType { get; set; }
    }

    /// <summary>
    /// 平台佣金比例
    /// </summary>
    public class PlatformInfoModel
    {
        /// <summary>
        /// 平台商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 平台用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 下单抽成
        /// </summary>
        public decimal BkgeRate { get; set; }

        /// <summary>
        /// 包装服务费
        /// </summary>
        public decimal PkgSvcRate { get; set; }

        /// <summary>
        /// 客户复购抽成
        /// </summary>
        public decimal ReBkgeRate { get; set; }
    }

    /// <summary>
    /// 分销商品
    /// </summary>
    public class DistProductModel
    {
        /// <summary>
        /// 分销商品ID
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品Sku ID
        /// </summary>
        public string RefSkuID { get; set; }


        /// <summary>
        /// 分销员比例
        /// </summary>
        public DistributorInfoModel DistributorInfo { get; set; }

        /// <summary>
        /// 上级分销员比例
        /// </summary>
        public SuperiorInfoModel SuperiorInfo { get; set; }
    }


    /// <summary>
    /// 分销员比例
    /// </summary>
    public class DistributorInfoModel {
        /// <summary>
        /// 佣金比例
        /// </summary>
        public decimal BkgeRate { get; set; }

        /// <summary>
        /// 支付账号ID
        /// </summary>
        public long PayID { get; set; }

        /// <summary>
        /// 分销员ID
        /// </summary>
        public long UserID { get; set; }

    }

    /// <summary>
    /// 上级分销员比例
    /// </summary>
    public class SuperiorInfoModel: DistributorInfoModel
    {

    }
}
