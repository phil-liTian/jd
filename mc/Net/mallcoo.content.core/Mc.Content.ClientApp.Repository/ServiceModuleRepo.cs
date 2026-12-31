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

        /// <summary>
        /// 根据ID列表查询服务模块
        /// </summary>
        /// <param name="idList">ID列表</param>
        /// <param name="search">【0、不过滤状态；1、查询状态正常的】</param>
        /// <returns></returns>
        public async Task<List<ServiceModule>> GetModuleList(List<long> idList, int search = 1)
        {
            var filter = Filter.In(x => x.ID, idList);
            if (search == 1)
            {
                filter = Filter.And(
                    filter,
                    Filter.Eq(x => x.Status, Mall.Enum.Status.Normal)
                );
            }
            var sort = Sort.Descending(x => x.Sort);
            return await base.GetListAsync(filter: filter, sort: sort);
        }

        /// <summary>
        /// 查询位置列表中匹配商场ID、楼层ID、公共设施标识及位置标题的服务模块列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="floorID">楼层ID（可选）</param>
        /// <param name="facility">公共设施标识（可选）</param>
        /// <param name="frontTitle">位置标题（可选）</param>
        /// <returns></returns>
        public async Task<List<ServiceModule>> GetListByLocationFilter(long mallID, int? floorID, string facility, string frontTitle)
        {
            var filter = Filter.And(
                Filter.Eq(x => x.MallID, mallID),
                Filter.Eq(x => x.Status, Mall.Enum.Status.Normal),
                Filter.Where(x => x.LocationList != null && x.LocationList.Count > 0)
            );
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(x => x.Sort));

            // 在内存中进一步过滤 LocationList 中符合条件的记录
            if (list == null || !list.Any())
                return new List<ServiceModule>();

            var result = list.Where(module => module.LocationList.Any(loc =>
                (!floorID.HasValue || loc.FloorID == floorID) &&
                (string.IsNullOrEmpty(facility) || loc.Facility == facility) &&
                (string.IsNullOrEmpty(frontTitle) || loc.FrontTitle == frontTitle)
            )).ToList();

            return result;
        }


    }
}
