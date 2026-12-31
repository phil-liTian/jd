using Mc.Mall.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 订单sku映射关系
    /// </summary>
    public class OrderSkuMappingBusiness
    {
        #region GetInstance

        private static Lazy<OrderSkuMappingBusiness> _instance = new Lazy<OrderSkuMappingBusiness>(() => new OrderSkuMappingBusiness());
        public static OrderSkuMappingBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region Repository

        OrderSkuMappingRepository orderSkuMappingRep
        {
            get { return RepositoryContainer.Resolve<OrderSkuMappingRepository>(); }
        }

        #endregion

       /// <summary>
       /// 获取模拟的物流信息
       /// </summary>
       /// <param name="orderId"></param>
       /// <returns></returns>
        public List<Express> GetMonitorExpresstByOrderId(long orderId)
        {
            List<Express> expressList = new List<Express>();

            var skuMappingList= orderSkuMappingRep.GetList(x => x.OrderID == orderId);

            foreach (var skuMapping in skuMappingList)
            {
                Express express = new Express()
                {
                    ID=Convert.ToInt64(skuMapping.ThirdPartyOrderNo),//第三方订单ID作为Express.ID
                    OrderID=skuMapping.OrderID,
                    CompanyName="京东自营",
                    CompanyCode="jdzy",
                    ExpressNumber=skuMapping.OrderDetailID.ToString(),
                };
                expressList.Add(express);
            }
            return expressList; 
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<OrderSkuMapping> GetListByOrderId(long orderId)
        {
            return orderSkuMappingRep.GetList(x => x.OrderID == orderId);
        }

        /// <summary>
        /// 获取一天明细映射关系
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderDetailId"></param>
        /// <param name="productSource3TP"></param>
        /// <returns></returns>
        public OrderSkuMapping GetByOrderDetailId(long orderId, long orderDetailId, ProductSource3TP productSource3TP)
        {
            return orderSkuMappingRep.Get(x => x.OrderID == orderId && x.OrderDetailID == orderDetailId && x.ProductSource3TP == productSource3TP);
        }
    }
}
