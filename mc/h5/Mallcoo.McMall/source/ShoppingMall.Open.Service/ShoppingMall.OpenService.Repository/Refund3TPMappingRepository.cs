using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.OpenService.Repository
{
    public class Refund3TPMappingRepository : ShoppingMallBaseRepository_Mongo<Refund3TPMapping, long>
    {
        /// <summary>
        /// 获取指定退单对应的所有第三方对应退单关系
        /// </summary>
        /// <param name="returnOrderID"></param>
        /// <returns></returns>
        public List<Refund3TPMapping> GetListByReturnOrder(long returnOrderID)
        {
            var filter = Filter.Where(x => x.ReturnOrderID == returnOrderID);

            return GetList(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 变更指定数据的第三方状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="thirdPartyReturnOrderStatus"></param>
        public void UpdateTPStatusByID(long id, ThirdPartyReturnOrderStatus thirdPartyReturnOrderStatus)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.ThirdPartyReturnOrderStatus, thirdPartyReturnOrderStatus);

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
