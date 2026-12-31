using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.Ics;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository.Ics
{
    public class AcountRepo : MallBase_OPLog_Repository_Mongo<IcsAccount, long>
    {
        #region 列表
        public async Task<List<IcsAccount>> GetList(long? mallId, Status? status, RobotType? RobotType, int pageIndex, int pageSize)
        {
            var filter = GetFilter(mallId, status, RobotType);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(long? mallId, Status? status, RobotType? RobotType)
        {
            var filter = GetFilter(mallId, status, RobotType);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<IcsAccount> GetFilter(long? mallId, Status? status, RobotType? robotType)
        {
            List<FilterDefinition<IcsAccount>> filterList = new List<FilterDefinition<IcsAccount>>();

            filterList.Add(Filter.Eq(nameof(IcsAccount.IsDel), false));
            if (mallId.HasValue && mallId > 0)
            {
                filterList.Add(Filter.Eq(nameof(IcsAccount.MallID), mallId));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(IcsAccount.Status), status));
            }
            if (robotType.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(IcsAccount.RobotType), robotType));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        #endregion

        #region 启用/禁用
        /// <summary>
        /// 启用账号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<bool> Enable(long id, long updatorID, string updator)
        {
            var filter = Filter.Eq(nameof(IcsAccount.ID), id);

            var update = Update.Set(nameof(IcsAccount.Status), Status.Normal)
                               .Set(nameof(IcsAccount.UpdatorID), updatorID)
                               .Set(nameof(IcsAccount.Updator), updator)
                               .Set(nameof(IcsAccount.UpdateTime), DateTime.Now);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }

        /// <summary>
        /// 禁用账号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<bool> Freeze(long id, long updatorID, string updator)
        {
            var filter = Filter.Eq(nameof(IcsAccount.ID), id);

            var update = Update.Set(nameof(IcsAccount.Status), Status.Freezed)
                               .Set(nameof(IcsAccount.UpdatorID), updatorID)
                               .Set(nameof(IcsAccount.Updator), updator)
                               .Set(nameof(IcsAccount.UpdateTime), DateTime.Now);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }
        #endregion

        #region 详情
        /// <summary>
        /// 查看单条记录
        /// </summary>
        /// <param name="id">唯一编号</param>
        /// <returns></returns>
        public async Task<IcsAccount> Get(long id)
        {
            var filter = Filter.Eq(nameof(IcsAccount.ID), id);
            return await base.GetAsync(filter: filter);
        }
        #endregion

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> Insert(IcsAccount entity)
        {
            await InsertAsync(entity);
            if (entity.ID > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        #endregion

        #region 修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>

        public async Task<bool> Modify(IcsAccount entity)
        {
            var filter = Filter.Eq(nameof(IcsAccount.ID), entity.ID);

            var update = Update.Set(nameof(IcsAccount.RobotUrl), entity.RobotUrl)
                               .Set(nameof(IcsAccount.AppType), entity.AppType)
                               .Set(nameof(IcsAccount.RobotType), entity.RobotType)
                               .Set(nameof(IcsAccount.UpdateTime), entity.UpdateTime)
                               .Set(nameof(IcsAccount.UpdatorID), entity.UpdatorID)
                               .Set(nameof(IcsAccount.Updator), entity.Updator);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }
        #endregion

        #region 删除
        /// <summary>
        /// 删除账号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public async Task<bool> Delete(long id, long updatorID, string updator)
        {
            var filter = Filter.Eq(nameof(IcsAccount.ID), id);

            var update = Update.Set(nameof(IcsAccount.IsDel), true)
                               .Set(nameof(IcsAccount.UpdatorID), updatorID)
                               .Set(nameof(IcsAccount.Updator), updator)
                               .Set(nameof(IcsAccount.UpdateTime), DateTime.Now);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }
        #endregion

        public async Task<bool> CheckIcsAccountExists(long? id, long mallId, AppType appType)
        {
            List<FilterDefinition<IcsAccount>> filterList = new List<FilterDefinition<IcsAccount>>();
            filterList.Add( Filter.Eq(nameof(IcsAccount.MallID), mallId));
            filterList.Add(Filter.Eq(nameof(IcsAccount.AppType), appType));
            filterList.Add(Filter.Eq(nameof(IcsAccount.IsDel), false));
            if (id != null && id > 0) {
                filterList.Add(Filter.Ne(nameof(IcsAccount.ID), id));
            }
            var filter = Filter.And(filterList);
            var mall = await GetAsync(filter);
            if (mall != null)
            {
                return true;
            }
            return false;
        }
    }
}
