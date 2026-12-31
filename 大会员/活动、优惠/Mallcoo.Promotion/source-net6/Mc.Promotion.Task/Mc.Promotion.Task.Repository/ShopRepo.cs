using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopRepo : MallSPBaseRepository_Mongo<Shop, long>
    {

        /// <summary>
        /// 调整商户是否有优惠
        /// </summary>
        /// <param name="shopPList">商户ID集合</param>
        /// <returns></returns>
        public async Task UpdatePHas(List<long> shopPList)
        {
            //将所有没有对应关系的商户的是否有优惠调整为false
            await UpdatePGAHas(false, false, false, shopPList);
            //将所有有对应关系的商户的是否有优惠调整为true
            await UpdatePGAHas(true, true, true, shopPList);
        }

        /// <summary>
        /// 调整商户是否有活动
        /// </summary>
        /// <param name="shopAList"></param>
        /// <returns></returns>
        public async Task UpdateShopHasActivity(List<long> shopIDAList)
        {
            //将所有没有对应关系的商户的"是否有活动"调整为false
            await UpdatePGAHas(false, false, false, null, null, shopIDAList);
            //将所有没有对应关系的商户的"是否有活动"调整为true
            await UpdatePGAHas(true, true, true, null, null, shopIDAList);
        }
        /// <summary>
        /// 调整商户是否有团购
        /// </summary>
        /// <param name="shopGList">商户ID集合</param>
        /// <returns></returns>
        public async Task UpdateGHas(List<long> shopGList)
        {
            //将所有没有对应关系的商户的是否有团购调整为false
            await UpdatePGAHas(false, false, false, null, shopGList);
            //将所有没有对应关系的商户的是否有团购调整为true
            await UpdatePGAHas(true, true, true, null, shopGList);
        }

        private async Task UpdatePGAHas(bool hasPromotion, bool hasGroup, bool hasActivity, List<long> shopPList = null, List<long> shopGList = null, List<long> shopIDAList = null)
        {
            List<FilterDefinition<Shop>> filterList = new List<FilterDefinition<Shop>>();
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));

            UpdateDefinition<Shop> update = null;

            #region 优惠
            if (shopPList != null)
            {
                if (hasPromotion)
                {
                    filterList.Add(Filter.Where(x => shopPList.Contains(x.ID)));
                }
                else
                {
                    filterList.Add(Filter.Where(x => !shopPList.Contains(x.ID)));
                }
                update = Update.Set(x => x.HasPromotion, hasPromotion);
            }
            #endregion
            #region 活动
            else if (shopIDAList != null)
            {
                if (hasActivity)
                {
                    filterList.Add(Filter.Where(x => shopIDAList.Contains(x.ID)));
                }
                else
                {
                    filterList.Add(Filter.Where(x => !shopIDAList.Contains(x.ID)));
                }
                update = Update.Set(x => x.HasActivity, hasActivity);
            }
            #endregion
            #region 团购
            else if (shopGList != null)
            {
                if (hasGroup)
                {
                    filterList.Add(Filter.Where(x => shopGList.Contains(x.ID)));
                }
                else
                {
                    filterList.Add(Filter.Where(x => !shopGList.Contains(x.ID)));
                }
                update = Update.Set(x => x.HasGroupon, hasGroup);
            }
            #endregion
            if (update != null)
            {
                var filter = Filter.And(filterList);
                await UpdateManyAsync(filter, update);
            }
        }



        #region 商场下有活动的商户数据改为false
        /// <summary>
        /// 商场下有活动的商户数据改为false
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task ModifyHasActivity(long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.HasActivity, true)
                );
            var update = Update.Set(x => x.HasActivity, false);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 商场下在集合中的商户有活动标签改为true
        public async Task ModifyHasActivity(long mallID, List<long> shopIDList)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.MallID, mallID),
                               Filter.In(x => x.ID, shopIDList)
               );
            var update = Update.Set(x => x.HasActivity, true);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion


        #region 商场下有优惠的商户数据改为false
        /// <summary>
        /// 商场下有优惠的商户数据改为false
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task ModifyHasPromotion(long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.HasPromotion, true)
                );
            var update = Update.Set(x => x.HasPromotion, false);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 商场下在集合中的商户有优惠标签改为true
        /// <summary>
        /// 商场下在集合中的商户有优惠标签改为true
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopIDList">有优惠的商户集合</param>
        /// <returns></returns>
        public async Task ModifyHasPromotion(long mallID, List<long> shopIDList)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.MallID, mallID),
                               Filter.In(x => x.ID, shopIDList)
               );
            var update = Update.Set(x => x.HasPromotion, true);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 商场下有Tuangou的商户数据改为false
        /// <summary>
        /// 商场下有Tuangou的商户数据改为false
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task ModifyHasTuan(long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.HasGroupon, true)
                );
            var update = Update.Set(x => x.HasGroupon, false);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        #region 商场下在集合中的商户有团购标签改为true
        public async Task ModifyHasTuan(long mallID, List<long> shopIDList)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.MallID, mallID),
                               Filter.In(x => x.ID, shopIDList)
               );
            var update = Update.Set(x => x.HasGroupon, true);
            await base.UpdateManyAsync(filter: filter, update: update);
        }
        #endregion

        /// <summary>
        /// 重置所有商户标签
        /// </summary>
        public async Task ModfiyResetShopLabel()
        {
            var filter = Filter.Empty;
            var update = Update.Set(x => x.HasPromotion, false).Set(x => x.HasActivity, false).Set(x => x.HasGroupon, false);
            await base.UpdateManyAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 重置所有商户标签（批量处理方式）
        /// </summary>
        public async Task BatchModfiyResetShopLabel()
        {
            const int batchSize = 1000; // 每批处理的数量
            var filter = Filter.Empty;

            // 先获取总记录数
            var collection = GetCollection();
            //var totalCount = await collection.CountDocumentsAsync(filter);



            var update = Update.Set(x => x.HasPromotion, false)
                              .Set(x => x.HasActivity, false)
                              .Set(x => x.HasGroupon, false);

            // 使用游标获取所有ID
            var idProjection = Projection.Include(x => x.ID);
            var options = new FindOptions<Shop, Shop>
            {
                BatchSize = batchSize,
                Projection = idProjection
            };

            using var cursor = await collection.FindAsync(filter, options);
            var idList = new List<long>(batchSize);

            // 使用游标批量处理
            while (await cursor.MoveNextAsync())
            {
                foreach (var doc in cursor.Current)
                {
                    idList.Add(doc.ID);

                    if (idList.Count >= batchSize)
                    {
                        // 使用基类的UpdateManyAsync方法进行批量更新
                        var b = await UpdateManyAsync(
                            Filter.In(x => x.ID, idList),
                            update
                        );
                        idList.Clear();
                    }
                }
            }

            // 处理剩余的数据
            if (idList.Count > 0)
            {
                await UpdateManyAsync(
                    Filter.In(x => x.ID, idList),
                    update
                );
            }
        }
    }
}
