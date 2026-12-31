using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 分销员表
    /// </summary>
    public class DistributerRepository : ShoppingMallBaseRepository_Mongo<Distributer, long>
    {
        /// <summary>
        /// 获取指定C端用户的分销员信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public Distributer GetByUser(long mallID, long userID)
        {
            var filter = Filter.Where(x => x.DistributerID == userID && x.MallID == mallID && x.DistributerType == Enum.DistributerType.User && x.Status == Status.Normal);

            return Get(filter, GetBaseProjection());
        }


        private ProjectionDefinition<Distributer> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }

        /// <summary>
        /// 分销总客户数+1
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="distributerNo"></param>
        public void IncTotalCustomer(long mallID, string distributerNo)
        {
            var filter = Filter.Where(x => x.DistributerNo == distributerNo && x.MallID == mallID);
            var update = Update.Inc(x => x.TotalCustomer, 1);

            UpdateOne(filter, update);
        }
    }
}
