using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Entity;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    public class WeixinShareAppService
    {
        private readonly WeixinShareAppRepo wxShareAppRepo;

        public WeixinShareAppService(WeixinShareAppRepo wxShareAppRepo)
        {
            this.wxShareAppRepo = wxShareAppRepo;
        }

        public async Task<GetWeixinShareAppResponse> GetByMallIDList(List<long> midList)
        {
            GetWeixinShareAppResponse result = new GetWeixinShareAppResponse();
            result.Data = new List<WeixinShareAppModel>();

            var res = await wxShareAppRepo.GetListByMallIDList(midList);
            if (res != null && res.Count>0)
            {
                List<WeixinShareAppModel> wxShareAppModelList = new List<WeixinShareAppModel>();
                foreach(var item in res)
                {
                    wxShareAppModelList.Add(ModelConverter.ConvertObject<WeixinShareApp, WeixinShareAppModel>(item));
                }
                result.Data = wxShareAppModelList;
            }
            return result;
        }
    }
}
