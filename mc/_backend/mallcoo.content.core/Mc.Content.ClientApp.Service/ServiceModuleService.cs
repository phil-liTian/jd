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
    }
}
