using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.Service.ContractModel.Module.Params;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Service.Repository
{
    /// <summary>
    /// 公共服务
    /// </summary>
    public class ServiceModuleRepo : ContentBaseRepository_Mongo<ServiceModule, long>
    {
        /// <summary>
        /// 获取有效的商场服务列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="searchType">【0、所有；1、查询已配置位置信息的服务】</param>
        /// <returns></returns>
        public async Task<List<ServiceModule>> GetModuleList(long mallID, int searchType = 0)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.Status, Mall.Enum.Status.Normal)
                );
            if (searchType == 1)
            {
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.LocationList != null && x.LocationList.Count > 0)
                    );
            }
            var sort = Sort.Descending(x => x.Sort);
            return await base.GetListAsync(filter: filter, sort: sort);
        }

        /// <summary>
        /// 分页查询服务模块列表
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<List<ServiceModule>> GetModuleListPaged(GetModuleListRequest request)
        {
            var filter = Filter.Eq(x => x.MallID, request.MallID);
            if (request.Status == 1)
            {
                filter = Filter.And(
                    filter,
                    Filter.Eq(x => x.Status, Mall.Enum.Status.Normal)
                );
            }
            else
            {
                filter = Filter.And(
                    filter,
                    Filter.Ne(x => x.Status, Mall.Enum.Status.Deleted)
                );
            }
            var sort = Sort.Descending(x => x.Sort);
            return await base.GetListAsync(filter: filter, sort: sort, limit: request.PageSize, skip: request.PageSize * (request.PageIndex - 1));
        }
    }
}
