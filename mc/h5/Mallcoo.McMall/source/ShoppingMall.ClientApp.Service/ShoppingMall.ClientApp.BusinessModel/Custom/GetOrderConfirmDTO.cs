using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom
{
    /// <summary>
    /// 订单确认接口返回DTO
    /// </summary>
    public class GetOrderConfirmDTO
    {
        /// <summary>
        /// 商品信息相关
        /// </summary>
        public List<COrderConfirmProductBModel> ProductBModels { get; set; }

        /// <summary>
        /// 用户地址
        /// </summary>
        public UserAddress UserAddress { get; set; }

        /// <summary>
        /// 运费相关信息
        /// </summary>
        public Dictionary<string, List<OrderConfirmDeliverBModel>> DeliverBModelDict { get; set; }

        /// <summary>
        /// 订单确认的各种判断存储
        /// </summary>
        public OrderConfirmJudgeBModel OrderConfirmJudgeBModel { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 配送方式
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 储存方式ID
        /// </summary>
        public string DepositUniqueID { get; set; }

        /// <summary>
        /// 定制天数
        /// </summary>
        public int CustomDays { get; set; }

        /// <summary>
        /// 购物车数据
        /// </summary>
        public List<DShoppingCart> ShoppingCarts { get; set; }

        public GetOrderConfirmDTO()
        {
            ShoppingCarts=new List<DShoppingCart>();
            OrderConfirmJudgeBModel=new OrderConfirmJudgeBModel();
            UserAddress = new UserAddress();
            ProductBModels = new List<COrderConfirmProductBModel>();
            DeliverBModelDict = new Dictionary<string, List<OrderConfirmDeliverBModel>>();
        }
    }
}
