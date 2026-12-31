using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Service.Repository.Mongo.Custom.ERP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Custom
{
    /// <summary>
    /// 订单商品 明细
    /// </summary>
    public class CustomOrderSkuBussiness
    {
        #region GetInstance
        private static Lazy<CustomOrderSkuBussiness> _instance = new Lazy<CustomOrderSkuBussiness>(() => new CustomOrderSkuBussiness());

        public static CustomOrderSkuBussiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 订单商品明细
        /// </summary>
        CustomOrderSkuRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();


        #endregion

        /// <summary>
        /// 获取商品订单明细
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="corderID"></param>
        /// <param name="corderDetailID"></param>
        /// <param name="barCode"></param>
        /// <returns></returns>
        public CustomOrderSku GetOrderSku(long mallID,long corderID,long corderDetailID,string barCode) {
            //todo  缺少状态
            var filter = CustomOrderSkuRepository.Filter.Where(x => x.MallID == mallID && x.COrderID == corderID && x.COrderDetailID == corderDetailID && x.BarCode == barCode);
            var project = CustomOrderSkuRepository.Projection.Exclude(x=>x.MallID)
                .Exclude(x => x.CreateTime).Exclude(x => x.CreatorID).Exclude(x => x.Creator)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            return customOrderSkuRep.Get(x => x.MallID == mallID && x.COrderID == corderID && x.COrderDetailID == corderDetailID && x.BarCode == barCode);
        }

      
    }
}
