using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum.Distribution;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository.Distribution
{
    /// <summary>
    /// 分销客户表仓储
    /// </summary>
    public class DistributionCustomerRepository : ShoppingMallBaseRepository_Mongo<DistributionCustomer, long>
    {
        /// <summary>
        /// 获取指定用户绑定的分销员信息
        /// </summary>
        /// <param name="userID">下单用户ID</param>
        /// <returns></returns>
        public DistributionCustomer GetByUserBinding(long userID)
        {
            var filter = Filter.Where(x => x.UID == userID && x.BindingStatus == DisBindingStatus.Binding && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return Get(filter, GetBaseProjection());
        }

        /// <summary>
        /// 将对应用户和分销员永久绑定
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="distributerNo"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public DistributionCustomer Bingding(long userID, string distributerNo, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.UID == userID && x.DistributerNo == distributerNo && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var update = Update.Set(x => x.BindingStatus, DisBindingStatus.Binding).Set(x => x.BindingStartTime, DateTime.Now)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 新增客户与分销员对应关系
        /// </summary>
        /// <param name="entity"></param>
        public void Add(DistributionCustomer entity)
        {
            Insert(entity);
        }

        private ProjectionDefinition<DistributionCustomer> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }
    }
}
