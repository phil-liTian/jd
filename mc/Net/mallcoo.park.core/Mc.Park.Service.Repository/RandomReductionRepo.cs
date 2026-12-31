using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 车场随机立减
    /// </summary>
    public class RandomReductionRepo : BaseRepository<ParkRandomReduction, long>
    {
        public RandomReductionRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }


    }

    /// <summary>
    /// 随机立减使用记录表
    /// </summary>
    public class RandomReductionUseInfoRepo : BaseRepository<RandomReductionUseInfo, string>
    {
        public RandomReductionUseInfoRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 获取某商场下使用记录
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UUID"></param>
        /// <returns></returns>
        public async Task<List<RandomReductionUseInfo>> GetListByUUID(long MallID, string UUID)
        {
            var filter = GetFilter(MallID, UUID);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID));
            return list;
        }

        public FilterDefinition<RandomReductionUseInfo> GetFilter(long MallID, string UUID)
        {
            List<FilterDefinition<RandomReductionUseInfo>> filterList = new List<FilterDefinition<RandomReductionUseInfo>>();
            filterList.Add(Filter.Where(x => x.MallID == MallID && x.UUID == UUID && x.UID == 0 && x.CreateTime > DateTime.Now.AddMonths(-6)));

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 添加记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<RandomReductionUseInfo> AddModel(RandomReductionUseInfo entity)
        {
            await InsertAsync(entity);
            return entity;
        }

        /// <summary>
        /// 获取记录,包含正常和已核销的
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UID"></param>
        /// <param name="UUID"></param>
        /// <returns></returns>
        public async Task<RandomReductionUseInfo> GetModel(long MallID, long UID, string UUID, DateTime? createTime = null)
        {
            var filter = GetFilter(MallID, UID, UUID, 0, createTime);
            return await GetAsync(filter: filter);
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<RandomReductionUseInfo> GetFilter(long mallID, long uid, string UUID, long shopID = 0, DateTime? createTime = null, DateTime? useResetTime = null)
        {
            List<FilterDefinition<RandomReductionUseInfo>> filterList = new List<FilterDefinition<RandomReductionUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && !x.isByOther && x.Status == Status.Normal));
            if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid || (x.UUID == UUID && UUID != null && UUID != "")));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.UUID == UUID && UUID != null && UUID != ""));
            }
            //filterList.Add(Filter.Where(x => x.ShopID == shopID));
            if (createTime.HasValue)
                filterList.Add(Filter.Where(x => x.CreateTime >= createTime.Value));
            if (useResetTime.HasValue)
                filterList.Add(Filter.Where(x => x.CreateTime >= useResetTime));
            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 获取该日使用数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<long> GetUseNumber(long mallID, long uid, string UUID, DateTime? createTime = null, DateTime? useResetTime = null)
        {
            var filter = GetFilterUse(mallID, uid, UUID, createTime, useResetTime);
            return await CountAsync(filter: filter);
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<RandomReductionUseInfo> GetFilterUse(long mallID, long uid, string UUID, DateTime? createTime = null, DateTime? useResetTime = null)
        {
            List<FilterDefinition<RandomReductionUseInfo>> filterList = new List<FilterDefinition<RandomReductionUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.Status == Status.Freezed));
            if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.UUID == UUID && UUID != null && UUID != ""));
            }
            //filterList.Add(Filter.Where(x => x.ShopID == shopID));
            if (createTime.HasValue)
                filterList.Add(Filter.Where(x => x.CreateTime >= createTime.Value));
            if (useResetTime.HasValue)
                filterList.Add(Filter.Where(x => x.CreateTime >= useResetTime));
            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UID"></param>
        /// <param name="UUID"></param>
        /// <returns></returns>
        public async Task<RandomReductionUseInfo> GetModelByOther(string ID)
        {
            var filter = GetFilterByOther(ID);
            return await GetAsync(filter: filter);
        }

        public FilterDefinition<RandomReductionUseInfo> GetFilterByOther(string ID)
        {
            List<FilterDefinition<RandomReductionUseInfo>> filterList = new List<FilterDefinition<RandomReductionUseInfo>>();

            filterList.Add(Filter.Where(x => x.ID == ID && x.Status == Status.Normal));
            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UID"></param>
        /// <param name="UUID"></param>
        /// <returns></returns>
        public async Task<List<RandomReductionUseInfo>> GetModelListByOther(long MallID, long UID, string UUID)
        {
            var filter = GetFilterListByOther(MallID, UID, UUID);
            return await GetListAsync(filter: filter);
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<RandomReductionUseInfo> GetFilterListByOther(long mallID, long uid, string UUID)
        {
            List<FilterDefinition<RandomReductionUseInfo>> filterList = new List<FilterDefinition<RandomReductionUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.isByOther && x.Status == Status.Normal));
            if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid || (x.UUID == UUID && UUID != null && UUID != "")));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.UUID == UUID && UUID != null && UUID != ""));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
    // <summary>
    /// 随机立减规则
    /// </summary>
    public class RandomItemRepo : BaseRepository<RandomItem, string>
    {
        public RandomItemRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 查询某商场立减规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<RandomItem>> GetRandomItemList(long mallID)
        {
            var filter = GetFilter(mallID);
            return await GetListAsync(filter: filter);
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<RandomItem> GetFilter(long mallID)
        {
            List<FilterDefinition<RandomItem>> filterList = new List<FilterDefinition<RandomItem>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal));
            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 操作剩余预算
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="Amount"></param>
        /// <param name="isDeduct"></param>
        /// <returns></returns>
        public async Task<bool> OperateRandomItem(string ID, int Amount, bool isDeduct = true)
        {
            var filter = Filter.And(Filter.Eq(x => x.ID, ID), Filter.Eq(x => x.Status, Status.Normal));
            var update = Update.Inc(x => x.LeftBudget, Amount);
            if (isDeduct)
            {
                filter &= Filter.Gte(x => x.LeftBudget, Amount);
                update = Update.Inc(x => x.LeftBudget, -Amount);
            }
            var r = await FindOneAndUpdateAsync(filter, update);
            return r != null;
        }

        /// <summary>
        /// 获取剩余预算大于立减值项
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="Amount"></param>
        /// <param name="isDeduct"></param>
        /// <returns></returns>
        public async Task<bool> GetRandomItem(string ID, int Amount)
        {
            var filter = Filter.And(Filter.Eq(x => x.ID, ID), Filter.Eq(x => x.Status, Status.Normal));
            filter &= Filter.Gte(x => x.LeftBudget, Amount);
            var r = await GetAsync(filter);
            return r != null;
        }

    }

    // <summary>
    /// 随机立减统计表
    /// </summary>
    public class RandomItemBudgetDataRepo : BaseRepository<RandomItemBudgetData, string>
    {
        public RandomItemBudgetDataRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

    }
}
