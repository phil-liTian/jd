using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Repository.Basic
{
    /// <summary>
    /// 基础应用类型
    /// </summary>
    public class BaseAppTypeRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<BaseAppType, long>
    {
        #region 新增

        /// <summary>
        /// 新增应用类型
        /// </summary>
        /// <param name="entity">应用类型</param>
        /// <returns></returns>
        public async Task<bool> BaseAppTypeInsert(BaseAppType entity)
        {
            entity.State = Mc.Mall.Enum.Status.Normal;
            await base.InsertAsync(entity: entity);
            if (entity.ID > 0) return true; else return false;
        }

        #endregion

        #region 修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="Id">Id</param>
        /// <param name="name">用户名</param>
        /// <param name="updator">更新人</param>
        /// <param name="updateID">更改人ID</param>
        /// <returns></returns>
        public async Task<BaseAppType> BaseAppType_Up(long Id, string name, string updator, long updateID)
        {
            var filter = Filter.Eq(nameof(BaseAppType.ID), Id);
            var update = Update.Set(nameof(BaseAppType.Name), name).Set(nameof(BaseAppType.UpdateID), updateID).Set(nameof(BaseAppType.UpdateName), updator).Set(nameof(BaseAppType.UpdateTime), DateTime.Now);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            //if (findEn != null) return true; else return false;
            return findEn;
        }

        #endregion

        #region  更改状态
        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="Id">Id</param>
        /// <param name="status">状态</param>
        /// <param name="updator">更改人</param>
        /// <param name="updateID">更改人ID</param>
        /// <returns></returns>
        public async Task<BaseAppType> AppType_UpStatus(long Id, Mc.Mall.Enum.Status status, string updator, long updateID)
        {
            var filter = Filter.Eq(nameof(BaseAppType.ID), Id);
            var update = Update.Set(nameof(BaseAppType.State), status).Set(nameof(BaseAppType.UpdateID), updateID).Set(nameof(BaseAppType.UpdateName), updator).Set(nameof(BaseAppType.UpdateTime), DateTime.Now);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            //if (findEn != null) return true; else return false;
            return findEn;
        }

        #endregion

        #region 查询名称是否存在
        /// <summary>
        /// 查询名称是否存在
        /// </summary>
        /// <param name="id">Id</param>
        /// <param name="name">名称</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long? id,string name)
        {
            var filter = Filter.Eq(nameof(BaseAppType.Name), name);
            if(id.HasValue && id.Value > 0)
            {
                filter = filter & Filter.Ne(nameof(BaseAppType.ID), id.Value);
            }
            long count = await base.CountAsync(filter: filter);
            if (count > 0) return true; else return false;            
        }

        #endregion

        #region 查询列表

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="name">类型名称</param>
        /// <param name="status">状态</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        public async Task<Tuple<List<BaseAppType>, long>> GetList_Async(string name, int? status, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(name))
            {
                filter = filter & Filter.Eq(nameof(BaseAppType.Name), name);
            }
            if (status.HasValue)
            {
                filter = filter & Filter.Eq(nameof(BaseAppType.State), (Mc.Mall.Enum.Status)status.Value);
            }
            if (startTime.HasValue && startTime.Value > DateTime.MinValue)
            {
                filter = filter & Filter.Gte(nameof(BaseAppType.CreateTime), startTime.Value);
            }
            if (endTime.HasValue && endTime.Value > DateTime.MinValue)
            {
                filter = filter & Filter.Lt(nameof(BaseAppType.CreateTime), endTime.Value.AddDays(1));
            }
            var count = await base.CountAsync(filter: filter);
            var skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(BaseAppType.ID)), limit: pageSize, skip: skip);
            return new Tuple<List<BaseAppType>, long>(list, count);
        }

        #endregion

        #region 查询所有有效类型
        /// <summary>
        /// 查询所有有效类型
        /// </summary>
        /// <returns></returns>
        public async Task<List<BaseAppType>> GetList_Async()
        {
            var filter = Filter.Eq(nameof(BaseAppType.State), Mall.Enum.Status.Normal);
            return await base.GetListAsync(filter: filter);
        }

        #endregion 
    }
}
