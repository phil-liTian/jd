using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 商户展示配置DTO
    /// </summary>
    public class ShopShowConfigModel
    {
        /// <summary>
        /// 商户展示配置集合
        /// </summary>
        public List<ShopShowListModel> ShopShowListModelList { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        public string Page { get; set; }

        public ShopShowConfigModel()
        {
            ShopShowListModelList=new List<ShopShowListModel>();
        }
    }

    public class ShopShowListModel
    {
        /// <summary>
        /// 商户首页配置信息主键ID
        /// </summary>
        public long SSLID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户Code
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 商户合同编号
        /// </summary>
        public string ContractNo { get; set; }

        /// <summary>
        /// C端商户列表中是否启用该商户（True：启用，False：禁用）
        /// </summary>
        public bool IsShowOnShopList { get; set; }

        /// <summary>
        /// C端商户列表中显示该商户的排序号
        /// </summary>
        public int ShowOnShopListSortNum { get; set; }

        /// <summary>
        /// 是否消费积分
        /// </summary>
        public bool IsConsume { get; set; }

        /// <summary>
        /// 商场审核退款
        /// </summary>
        public bool CanApproveReturn { get; set; }

        /// <summary>
        /// 是否配置了分账比例
        /// </summary>
        public bool IsRebateConfiged { get; set; }

        /// <summary>
        /// 是否为商场自营商户，只有开启了商场自营商户，才能售卖猫酷券等虚拟商品
        /// </summary>
        public bool IsMallShop { get; set; }

        /// <summary>
        /// 商场抽佣比例
        /// </summary>
        public double MallBrokerageScale { get; set; }

        /// <summary>
        /// 第三方来源，用来标记第三方渠道
        /// </summary>
        public ProductSource3TP Source3TP { get; set; }

        /// <summary>
        /// 是否需要商品审核上下架
        /// </summary>
        public bool IsProductChangeOnSale { get; set; }

        /// <summary>
        /// 是否开启企微客服
        /// </summary>
        public bool OpenQwKf { get; set; }

        /// <summary>
        /// 企微客服 userID
        /// </summary>
        public string QwKfID { get; set; }

        /// <summary>
        /// 是否开启微信物流助手
        /// </summary>
        public bool OpenWxExpress { get; set; }

        /// <summary>
        /// 微信物流助手类型 1 商场签约  2 商户签约
        /// </summary>
        public int WxExpressType { get; set; }

        /// <summary>
        /// 微信物流对应的物流公司编码
        /// </summary>
        public List<string> DeliveryIdList { get; set; }

    }
}
