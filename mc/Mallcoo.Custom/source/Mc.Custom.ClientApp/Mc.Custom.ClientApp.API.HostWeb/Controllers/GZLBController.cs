using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class GZLBController : BaseApiController
    {
        static Service.GZLBService service => new Service.GZLBService();
        /// <summary>
        /// 积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<MVip.Contract.Model.GetBonusListModel>> GetBonusList(Custom.ClientApp.Service.ContractModel.GZLB.GetBonusListRequest request)
        {
            return await service.GetBonusList(request, UID);
        }

        /// <summary>
        /// 查询总积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>> QueryBonus(QueryTotalBonusRequest request)
        {
            request.UID = UID;
            return await service.QueryBonus(request);
        }
    }
}
