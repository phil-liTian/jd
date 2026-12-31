using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 酒库
    /// </summary>
    public class WineCellarRepository : ShoppingMallCustomBaseRep_Mongo<WineCellar, long>
    {
        public List<WineCellar> GetList(long mid, long uid, int pi = 1, int ps = 10)
        {
            var filter = GetListFilter(mid, uid);
            return this.GetPageList(filter, pi, ps, Sort.Descending(t => t.CreateTime));
        }

        private FilterDefinition<WineCellar> GetListFilter(long mid, long uid)
        {
            var filterList = new List<FilterDefinition<WineCellar>>();

            filterList.Add(Filter.Where(t => t.MallID == mid && t.Status == Mallcoo.Lib.Enum.Status.Normal 
            && t.UID == uid && t.CellarStatus!=CellarStatus.Transfered   && t.CellarStatus != CellarStatus.Invalid));

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 更新酒窖的quantity，通过利用FindOneAndUpdate原子性操作，可以实现库存锁定的效果
        /// </summary>
        /// <param name="id">酒窖id</param>
        /// <param name="num">操作数量，负数表示扣减，正数表示归还</param>
        /// <param name="max">当num>0时，Quantity最大值；为空时不校验</param>
        /// <returns></returns>
        public WineCellar OperatingQuantity(long id, long num,long? max, CellarStatus? cellarStatus = CellarStatus.Depositing)
        {
            var filter = Filter.And(
                     Filter.Eq(nameof(WineCellar.ID), id));
            if (num < 0)
            {
                filter = Filter.And(filter,
                    Filter.Gte(nameof(WineCellar.Quantity), Math.Abs(num)));
            }
            if (num > 0 && max.HasValue)
            {
                filter = Filter.And(filter,
                    Filter.Lte(nameof(WineCellar.Quantity), max - num));
            }
            var update = Update.Inc(nameof(WineCellar.Quantity), num);
            //若是归还数量，则酒窖状态变成寄存中
            if (num > 0 && cellarStatus.HasValue) {
                update = update.Set(x => x.CellarStatus, cellarStatus.Value);
            }
            return this.FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 获取基础查询字段
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<WineCellar> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator).Exclude(x => x.CreateTime)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime).Exclude(x => x.Status);
        }

        /// <summary>
        /// 获取指定的酒窖信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="cOrderId">定制订单ID</param>
        /// <param name="id">酒窖主键ID</param>
        /// <returns></returns>
        public WineCellar GetById(long mallID, long cOrderId, long uid, long id)
        {
            var filter = Filter.Where(x => x.ID == id && x.COrderID == cOrderId && x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            return Get(filter, GetBaseProjection());
        }

        /// <summary>
        /// 减少已寄存的商品数量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        public WineCellar ReduceStore(long id, int quantity, CellarStatus? cellarStatus = null)
        {
            var filter = Filter.Where(x => x.ID == id && x.Quantity >= quantity && x.CellarStatus == CellarStatus.Depositing 
            && x.RecycleTime > DateTime.Now);
            var update = Update.Inc(x => x.Quantity, -quantity).Set(x => x.UpdateTime, DateTime.Now);
            //需要做状态流转
            if (cellarStatus.HasValue)
            {
                update = update.Set(x => x.CellarStatus, cellarStatus.Value);
            }

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 减少已寄存的商品数量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        public WineCellar ReduceReStore(long id, int quantity, CellarStatus? cellarStatus = null)
        {
            var filter = Filter.Where(x => x.ID == id  && x.RecycleTime > DateTime.Now);
            var update = Update.Inc(x => x.Quantity, quantity).Set(x => x.UpdateTime, DateTime.Now);
            //需要做状态流转
            if (cellarStatus.HasValue)
            {
                update = update.Set(x => x.CellarStatus, cellarStatus.Value);
            }

            return FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 批量获取酒窖数据
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<WineCellar> GetListByIds(long mid, List<long>ids)
        {
            var filter = Filter.Where(x=>x.MallID==mid&&x.Status==Mallcoo.Lib.Enum.Status.Normal&&ids.Contains(x.ID));
            var project = Projection.Include(x => x.ID).Include(x => x.DepositName);
            var sort = Sort.Descending(x => x.CreateTime);
            return this.GetList(filter: filter, projection: project,sort: sort);
        }

    }
}
