using EmitMapper;
using Mc.Content.ClientApp.Repository;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service
{
    public class ServiceModuleService
    {
        private ServiceModuleRepo serviceModuleRepo = new ServiceModuleRepo();
        private ArticleRepo artileRepo = new ArticleRepo();
        public async Task<ServiceModuleListResponse> GetList(ServiceModuleListRequest request)
        {
            var list = await serviceModuleRepo.GetList(request);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<ServiceModule>, List<ServiceModuleDetailModel>>().Map(list);

            var res = new ServiceModuleListResponse();
            res.Data = new ServiceModuleListModel { List = ret};
            return res;
        }

        public async Task<ServiceModuleDetailResponse> GetDetail(ServiceModuleDetailRequest request)
        {
            var model = await serviceModuleRepo.GetDetail(request.ID);
            var service = ObjectMapperManager.DefaultInstance.GetMapper<ServiceModule, ServiceModuleDetailModel>().Map(model);
            var res = new ServiceModuleDetailResponse();
            res.Data = service;
            return res;
        }

        /// <summary>
        /// 根据ID列表查询服务模块
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<ServiceModuleListResponse> GetModuleList(GetModuleListRequest request)
        {
            var list = await serviceModuleRepo.GetModuleList(request.IdList, request.Search);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<ServiceModule>, List<ServiceModuleDetailModel>>().Map(list);
            var res = new ServiceModuleListResponse();
            res.Data = new ServiceModuleListModel { List = ret };
            return res;
        }

        /// <summary>
        /// 查询 ServiceModule 位置列表中匹配商场ID、楼层ID、公共设施标识及位置标题的位置信息
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        public async Task<GetLocationByFacilityResponse> GetLocationByFacility(GetLocationByFacilityRequest request)
        {
            var moduleList = await serviceModuleRepo.GetListByLocationFilter(
                request.MallID, request.FloorID, request.Facility, request.FrontTitle);

            var res = new GetLocationByFacilityResponse();
            if (moduleList == null) return res;

            foreach (var module in moduleList)
            {
                var loc = module.LocationList?.FirstOrDefault(l =>
                    (!request.FloorID.HasValue || l.FloorID == request.FloorID) &&
                    (string.IsNullOrEmpty(request.Facility) || l.Facility == request.Facility) &&
                    (string.IsNullOrEmpty(request.FrontTitle) || l.FrontTitle == request.FrontTitle)
                );
                if (loc != null)
                {
                    res.Data = loc;
                    return res;
                }
            }

            return res;
        }
    }
}
