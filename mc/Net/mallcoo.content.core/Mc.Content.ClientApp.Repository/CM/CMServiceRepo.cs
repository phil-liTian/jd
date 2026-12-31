using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.CM;
using Mc.Content.Enum.Common;
using MongoDB.Driver;

namespace Mc.Content.ClientApp.Repository.CM
{
    public class CMServiceRepo : ContentBaseRepository_Mongo<CMService, long>
    {
        /// <summary>
        /// 获取服务记录详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<CMService> GetCMServiceDetial(long ID)
        {
            var filterList = new List<FilterDefinition<CMService>>() { Filter.Eq(t => t.ID, ID) };
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            var filter = Filter.And(filterList);

            var result = await GetAsync(filter);

            return result;
        }


        /// <summary>
        /// 获取客户经理下服务记录列表(根据是否已完成分页)
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="mallId"></param>
        /// <param name="isComplete">true查已完成，false查未完成，null查所有</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="isByManager">true|取客户经理下的 false|取用户下的</param>
        /// <returns></returns>
        public async Task<List<CMService>> GetCMServiceList(long userID,long mallId,bool? isComplete, int pageIndex = 1, int pageSize = 10, bool isByManager = true)
        {
            var filterList = new List<FilterDefinition<CMService>>() { Filter.Eq(t => t.MallID, mallId) };
            
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            if (isComplete.HasValue && isComplete.Value)
            {
                filterList.Add(Filter.Eq(t => t.ServiceStatus, ServiceStatus.Completed));
            }
            else if(isComplete.HasValue && !isComplete.Value) {
                filterList.Add(Filter.Eq(t => t.ServiceStatus, ServiceStatus.NoComplete));
            }
            if (isByManager)
            {
                filterList.Add(Filter.Eq(t => t.CmsUserID, userID));
            }
            else {
                filterList.Add(Filter.Eq(t => t.UserID, userID));
            }
            var filter = Filter.And(filterList);
            SortDefinition<CMService> sort = Sort.Descending(t => t.ID);

            var result = await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);

            return result;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<long> InsertCMServiceAsync(CMService entity)
        {
            await InsertAsync(entity);
            return entity.ID;

        }

        /// <summary>
        /// 修改服务记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> ModifyCMService(CMService entity)
        {
            var filter = Filter.Eq(nameof(CMService.ID), entity.ID);

            var update = Update.Set(nameof(CMService.Description), entity.Description)
                               .Set(nameof(CMService.PhotoList), entity.PhotoList)
                               .Set(nameof(CMService.ServiceEndTime), entity.ServiceEndTime)
                               .Set(nameof(CMService.ServiceStatus), entity.ServiceStatus)
                               .Set(nameof(CMService.UpdatorID), entity.UpdatorID)
                               .Set(nameof(CMService.Updator), entity.Updator)
                               .Set(nameof(CMService.UpdateTime), entity.UpdateTime);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }

        /// <summary>
        /// 服务记录图片时时保存
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> ModifyCMServicePhoto(CMService entity)
        {
            var filter = Filter.Eq(nameof(CMService.ID), entity.ID);

            var update = Update.Set(nameof(CMService.PhotoList), entity.PhotoList);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }


    }
}
