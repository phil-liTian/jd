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
    public class PageLocationService
    {
        private PageLocationRepo pageLocationRepo = new PageLocationRepo();
        private SPMallConfigRepo mallConfigRepo = new SPMallConfigRepo();

        public async Task<PageLocationListResponse> GetList(PageLocationRequest request)
        {
            var res = new PageLocationListResponse();

            //判断总开关
            var mallConfig = await mallConfigRepo.GetConfigAsync(request.Mid);
            if (mallConfig==null || !mallConfig.IsOpenAdsMask)
            {
                res.Data = new PageLocationListRes { Enable = false, List = null };
            }
            else
            {
                var list = await pageLocationRepo.GetList();
                var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<PageLocation>, List<PageLocationModel>>().Map(list);

                res.Data = new PageLocationListRes { Enable = true, List = ret };
            }

            return res;
        }

        public async Task<PageLocationListResponse> GetListFloat(PageLocationRequest request)
        {
            var res = new PageLocationListResponse();

            //判断总开关
            var mallConfig = await mallConfigRepo.GetConfigAsync(request.Mid);
            if (mallConfig == null || !mallConfig.IsOpenAdsFloat)
            {
                res.Data = new PageLocationListRes { Enable = false, List = null };
            }
            else
            {
                var list = await pageLocationRepo.GetList();
                var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<PageLocation>, List<PageLocationModel>>().Map(list);

                res.Data = new PageLocationListRes { Enable = true, List = ret };
            }

            return res;
        }
    }
}
