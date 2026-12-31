using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Mc.MemberPro.MP.Repository
{
    /// <summary>
    /// 卡级 异步 仓储
    /// </summary>
    public class CardLevelRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<CardLevel, long>
    {
        #region 查询
        /// <summary>
        /// 获取指定商场在下拉框使用的集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="keywrod">关键字</param>
        /// <returns></returns>
        public async Task<List<CardLevel>> GetListForDDL(long mallID, string keywrod)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            if (!string.IsNullOrWhiteSpace(keywrod))
            {
                filter &= Filter.Where(x => x.CardLevelName.Contains(keywrod));
            }
            var sort = Sort.Descending(x => x.Weight).Descending(x => x.ID);
            var projection = Projection.Include(x => x.ID).Include(x => x.CardLevelName);

            return await GetListAsync(filter, projection, sort, 10);
        }

        /// <summary>
        /// 获取当前商场的所有卡级
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<CardLevel>> GetAll(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            var sort = Sort.Ascending(p => p.Del).Descending(p => p.Status).Descending(x => x.Weight).Descending(x => x.ID);


            return await GetListAsync(filter: filter, sort: sort);
        }

        /// <summary>
        /// 获取卡级
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<CardLevel> GetByID(long mallID, long ID)
        {
            return await GetAsync(A => A.MallID == mallID && A.ID == ID);
        }

        // <summary>
        /// 获取卡级
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="IDs"></param>
        /// <returns></returns>
        public async Task<List<CardLevel>> GetByIDs(long mallID, List<long> IDs)
        {
            return await GetListAsync(A => A.MallID == mallID && IDs.Contains(A.ID));
        }

        /// <summary>
        /// 获取指定卡级名称
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<string> GetNameByID(long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var projection = Projection.Include(x => x.CardLevelName);

            CardLevel cardLevel = await GetAsync(filter, projection);
            return cardLevel != null ? cardLevel.CardLevelName : "";
        }

        /// <summary>
        /// 根据ID集合获取对应的卡级名称集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<CardLevel>> GetNamesByIDs(long mallID, IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.MallID == mallID);
            var projection = Projection.Include(x => x.ID).Include(x => x.CardLevelName);

            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 操作

        /// <summary>
        /// 更新卡级
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateOneAsync(CardLevel model)
        {
            if (model.ID > 0)
            {
                UpdateDefinition<CardLevel> update = Update
                    .Set(nameof(CardLevel.CardLevelName), model.CardLevelName)
                    .Set(nameof(CardLevel.ExchangeCardList), model.ExchangeCardList)
                    .Set(nameof(CardLevel.IsExchangeCompensate), model.IsExchangeCompensate)
                    .Set(nameof(CardLevel.ExchangeCompensateList), model.ExchangeCompensateList)
                    .Set(nameof(CardLevel.EstSavedMoney), model.EstSavedMoney)
                    .Set(nameof(CardLevel.Photo), model.Photo)
                    .Set(nameof(CardLevel.Weight), model.Weight)
                    .Set(nameof(CardLevel.UpdateTime), model.UpdateTime)
                    .Set(nameof(CardLevel.Updator), model.Updator)
                    .Set(nameof(CardLevel.UpdatorID), model.UpdatorID);

                //修改数据
                await this.UpdateOneAsync(p => p.ID == model.ID, update: update);

            }
        }

        /// <summary>
        /// 禁用启用卡级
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
