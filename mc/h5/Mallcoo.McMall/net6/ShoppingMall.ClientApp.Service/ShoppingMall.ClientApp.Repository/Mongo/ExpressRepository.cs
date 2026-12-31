using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class ExpressRepository : ShoppingMallBaseRepository_Mongo<Express, long>
    {
        #region 添加用物流
        /// <summary>
        /// 添加用物流
        /// </summary>
        /// <param name="model"></param>
        public void AddOrUpdateExpress(Express model)
        {
        }
        #endregion

        #region 获取物流信息
        /// <summary>
        /// 获取物流信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IEnumerable<Express> GetList(long uid, long orderID, Enum.Express.SourceType sourceType=Enum.Express.SourceType.Shopping)
        {
            return this.GetList(x => x.CreatorID == uid && x.OrderID == orderID && x.SourceType == sourceType);
        }
        #endregion

        /// <summary>
        /// 根据物流单号获取其对应的物流基本信息
        /// </summary>
        /// <param name="companyCode">物流公司编码</param>
        /// <param name="expressNumber">物流单号</param>
        /// <returns></returns>
        //public Express Get(string companyCode, string expressNumber)
        //{
        //    return base.Get(x => x.ExpressNumber == expressNumber && x.CompanyCode == companyCode);
        //}

        /// <summary>
        /// 根据订单Id获取物流信息
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        public Express GetByOrderID(long orderId, Enum.Express.SourceType sourceType = Enum.Express.SourceType.Shopping) {
            return base.Get(x => x.OrderID == orderId && x.SourceType == sourceType);
        }
        /// <summary>
        /// 根据订单Id获取物流信息
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        public List<Express> GetListByOrderID(long orderId, Enum.Express.SourceType sourceType = Enum.Express.SourceType.Shopping)
        {
            return base.GetList(x => x.OrderID == orderId && x.SourceType == sourceType).ToList();
        }

        /// <summary>
        /// 根据订单Id获取物流信息
        /// </summary>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        public List<Express> GetListByOrderID(List<long> orderIds, Enum.Express.SourceType sourceType = Enum.Express.SourceType.Shopping)
        {
            return base.GetList(x => orderIds.Contains(x.OrderID) && x.SourceType == sourceType).ToList();
        }

    }
}
