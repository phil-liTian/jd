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
    /// 应用列席
    /// </summary>
    public class AppTypeRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<AppType, long>
    {
        #region 新增

        /// <summary>
        /// 新增应用类型
        /// </summary>
        /// <param name="entity">应用类型</param>
        /// <returns></returns>
        public async Task<bool> AppTypeInsert(AppType entity)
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
        public async Task<bool> AppType_Up(long Id,string name,string updator,long updateID)
        {
            var filter = Filter.Eq(nameof(AppType.ID), Id);
            var update = Update.Set(nameof(AppType.Name), name).Set(nameof(AppType.UpdateID), updateID).Set(nameof(AppType.UpdateName), updator).Set(nameof(AppType.UpdateTime), DateTime.Now);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (findEn != null) return true; else return false;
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
        public async Task<bool> AppType_UpStatus(long Id, Mc.Mall.Enum.Status status, string updator, long updateID)
        {
            var filter = Filter.Eq(nameof(AppType.ID), Id);
            var update = Update.Set(nameof(AppType.State), status).Set(nameof(AppType.UpdateID), updateID).Set(nameof(AppType.UpdateName), updator).Set(nameof(AppType.UpdateTime), DateTime.Now);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (findEn != null) return true; else return false;
        }

        #endregion

        #region 查询

        /// <summary>
        /// 判断类型名称在该开发者管理中是否存在
        /// </summary>
        /// <param name="Id">Id</param>
        /// <param name="devID">开发者Id</param>
        /// <param name="name">类型名称</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long? Id,long devID,string name)
        {
            var filter = Filter.Eq(nameof(AppType.DeveloperInfoID), devID) & Filter.Eq(nameof(AppType.Name), name);
            if(Id.HasValue && Id.Value > 0)
            {
                filter = filter & Filter.Ne(nameof(AppType.ID), Id.Value);                
            }
            var findCount = await base.CountAsync(filter: filter);
            if (findCount > 0) return true; else return false;
        }
        
        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="name">类型名称</param>
        /// <param name="devId">开发者Id</param>
        /// <param name="status">状态</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<AppType>,long>> GetList_Async(string name,long devId, int? status,DateTime? startTime,DateTime? endTime,int pageIndex=1,int pageSize=10)
        {
            var filter = Filter.Eq(nameof(AppType.DeveloperInfoID), devId);
            if (!string.IsNullOrEmpty(name))
            {
                filter = filter & Filter.Eq(nameof(AppType.Name), name);
            }
            if (status.HasValue)
            {
                filter = filter & Filter.Eq(nameof(AppType.State), (Mc.Mall.Enum.Status)status.Value);
            }
            if (startTime.HasValue && startTime.Value>DateTime.MinValue)
            {
                filter = filter & Filter.Gte(nameof(AppType.CreateTime), startTime.Value);
            }
            if (endTime.HasValue && endTime.Value > DateTime.MinValue)
            {
                filter = filter & Filter.Lt(nameof(AppType.CreateTime), endTime.Value.AddDays(1));
            }
            var count = await base.CountAsync(filter: filter);
            var skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(AppType.ID)), limit: pageSize, skip: skip);
            return new Tuple<List<AppType>, long>(list, count);
        }

        #endregion 


    }
}
