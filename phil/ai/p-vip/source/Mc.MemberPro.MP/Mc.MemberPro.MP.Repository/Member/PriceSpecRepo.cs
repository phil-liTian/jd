using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Mc.MemberPro.MP.Repository
{
    /// <summary>
    /// 价格规格 异步仓储
    /// </summary>
    public class PriceSpecRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<PriceSpec, long>
    {
        #region 查询
        /// <summary>
        /// 获取指定商场的下拉框规格数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public async Task<List<PriceSpec>> GetListForDDL(long mallID, string keyword)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filter &= Filter.Where(x => x.PriceSpecName.Contains(keyword));
            }
            var projection = Projection.Include(x => x.ID).Include(x => x.PriceSpecName);
            var sort = Sort.Ascending(p => p.Del).Descending(p => p.Status);

            return await GetListAsync(filter, projection, sort, 10);
        }

        /// <summary>
        /// 获取所有的价格规格
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<PriceSpec>> GetAll(long mallID)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(x => x.MallID, mallID));

            return await GetListAsync(filter: filter, sort: Sort.Ascending(p => p.Del).Descending(p => p.Status));
        }

        /// <summary>
        /// 获取卡级关联所有价格规格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardLevelID"></param>
        /// <returns></returns>
        public async Task<List<PriceSpec>> GetListByCardLevel(long mallID, long cardLevelID)
        {
            return await GetListAsync(A => A.MallID == mallID && A.CardLevelID == cardLevelID && A.Del == false && A.Status == 1);
        }

        /// <summary>
        /// 获取价格规格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<PriceSpec> GetByID(long mallID, long ID)
        {
            return await GetAsync(A => A.MallID == mallID && A.ID == ID);
        }

        /// <summary>
        /// 获取价格规格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="IDs"></param>
        /// <returns></returns>
        public async Task<List<PriceSpec>> GetByIDs(long mallID, List<long> IDs)
        {
            return await GetListAsync(A => A.MallID == mallID && IDs.Contains(A.ID));
        }

        #endregion

        #region 操作
        /// <summary>
        /// 更新电子印章
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateOneAsync(PriceSpec model)
        {
            if (model.ID > 0)
            {
                DateTime upDateTime = DateTime.Now;
                UpdateDefinition<PriceSpec> update = Update
                    .Set(nameof(PriceSpec.OriginalPrice), model.OriginalPrice)
                    .Set(nameof(PriceSpec.ReferencePrice), model.ReferencePrice)
                    .Set(nameof(PriceSpec.CashPrice), model.CashPrice)
                    .Set(nameof(PriceSpec.BonusPrice), model.BonusPrice)
                    .Set(nameof(PriceSpec.IndateType), model.IndateType)
                    .Set(nameof(PriceSpec.FixedDateBegin), model.FixedDateBegin)
                    .Set(nameof(PriceSpec.FixedDateEnd), model.FixedDateEnd)
                    .Set(nameof(PriceSpec.ValidDate), model.ValidDate)
                    .Set(nameof(PriceSpec.PriceSpecName), model.PriceSpecName)
                    .Set(nameof(PriceSpec.IsSaleOnClient), model.IsSaleOnClient)
                    .Set(nameof(PriceSpec.Active_StartTime), model.Active_StartTime)
                    .Set(nameof(PriceSpec.Active_EndTime), model.Active_EndTime)
                    .Set(nameof(PriceSpec.Event_StartTime), model.Event_StartTime)
                    .Set(nameof(PriceSpec.Event_EndTime), model.Event_EndTime)
                    .Set(nameof(PriceSpec.SaleCountLimit), model.SaleCountLimit)
                    .Set(nameof(PriceSpec.SumSaleLimit), model.SumSaleLimit)
                    .Set(nameof(PriceSpec.SaleScopeLimits), model.SaleScopeLimits)
                    .Set(nameof(PriceSpec.Rank), model.Rank)
                    .Set(nameof(PriceSpec.Tag), model.Tag)
                    .Set(nameof(PriceSpec.CardLevelID), model.CardLevelID)
                    .Set(nameof(PriceSpec.UpdateTime), model.UpdateTime)
                    .Set(nameof(PriceSpec.Updator), model.Updator)
                    .Set(nameof(PriceSpec.UpdatorID), model.UpdatorID);

                //修改数据
                await this.UpdateOneAsync(p => p.ID == model.ID, update: update);

            }
        }


        /// <summary>
        /// 禁用启用价格规格
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        /// <returns></returns>
        public Task ChangeStatus(long id, int status, long uid, string uname)
        {
            return FindOneAndUpdateAsync((x => x.ID == id),
                u => u.Set(x => x.Status, status)
                .Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.UpdatorID, uid)
                .Set(x => x.Updator, uname));
        }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        /// <returns></returns>
        public Task Del(long id, long uid, string uname)
        {
            return FindOneAndUpdateAsync((x => x.ID == id),
                u => u.Set(x => x.Del, true)
                .Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.UpdatorID, uid)
                .Set(x => x.Updator, uname));
        }

        #endregion

    }
}
