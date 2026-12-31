using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum.Express;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class ExpressRepository : ShoppingMallBaseRepository_Mongo<Express, long>
    {
        /// <summary>
        /// 根据 OrderId 或者 returenOrderId 查找
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="returnOrderId"></param>
        /// <param name="sourceType"></param>
        /// <returns></returns>
        public List<Express> GetListByOrderId(long orderId,long returnOrderId,SourceType sourceType=SourceType.Shopping) {

            if (orderId == 0 && returnOrderId == 0) {
                return new List<Express>();
            }
            var filter = Filter.Where(o=>o.SourceType== sourceType);
            if (orderId != 0) {
                filter = Filter.And(Filter.Where(o => o.OrderID == orderId));
            } else if (returnOrderId!=0) {
                filter = Filter.And(Filter.Where(o => o.ReturnOrderID == orderId));
            }
           return GetList(filter);
        }
        /// <summary>
        /// 根据快递公司code与快递单号 查询
        /// </summary>
        /// <param name="expressCompanyCode"></param>
        /// <param name="expressNumber"></param>
        /// <param name="sourceType"></param>
        /// <returns></returns>
        public List<Express> GetListByExpressNumber(string expressCompanyCode,string expressNumber, SourceType sourceType = SourceType.Shopping) {
            if (string.IsNullOrEmpty(expressNumber)&&string.IsNullOrEmpty(expressCompanyCode))
            {
                return new List<Express>();
            }
            var filter = Filter.Where(o => o.SourceType == sourceType&& o.CompanyCode==expressCompanyCode&&o.ExpressNumber==expressNumber);
            return GetList(filter);
        }

        /// <summary>
        /// 根据Id 获取
        /// </summary>
        /// <param name="expressId"></param>
        /// <returns></returns>
        public Express GetListByID(long expressId) {
            return Get(o=>o.ID==expressId);
        }
        public void Success(Express express)
        {
            this.UpdateOne(r => r.ID == express.ID, r => r.Set(t => t.CheckStatus, Enum.ExpressCheckStatus.Successed)
                                                       .Set(t => t.UpdateTime, DateTime.Now)
                                                       .Set(t => t.Updator, express.Updator)
                                                       .Set(t => t.UpdatorID, express.UpdatorID));
        }
    }
}
