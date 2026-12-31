using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Repository
{
    public class ServiceModuleRepo : ContentBaseRepository_Mongo<ServiceModule, long>
    {
        /// <summary>
        /// 分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<ServiceModule>> GetList(ServiceModuleListRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.Status == Mall.Enum.Status.Normal);
            var list = await GetListAsync(filter, null, Sort.Descending(c => c.Sort));
            return list;
        }

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceModule> GetDetail(long id)
        {
            var filter = Filter.Where(c => c.Status == Mall.Enum.Status.Normal && c.ID == id);
            var category = await GetAsync(filter);
            return category;
        }
        /// <summary>
        /// 获取有效的商场服务列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="searchType">【0、所有；1、查询已配置位置信息的服务】</param>
        /// <returns></returns>
        public async Task<List<ServiceModule>> GetModuleList(long mallID,int searchType=0)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.Status, Mall.Enum.Status.Normal)
                );
            if(searchType == 1)
            {
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.LocationList != null && x.LocationList.Count > 0)
                    );
            }

            var sort = Sort.Descending(x => x.Sort);
            return await base.GetListAsync(filter:filter,sort:sort);
        }


    }
}
