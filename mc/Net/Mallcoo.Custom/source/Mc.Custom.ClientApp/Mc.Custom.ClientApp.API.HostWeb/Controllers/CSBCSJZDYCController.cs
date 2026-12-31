using Mc.ClientUser.Service.ContractModel;
using Mc.Content.Service.Code;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Repository.CSBCSJZDYC;
using Mc.Custom.ClientApp.Repository.FYZHLS;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.CSBCSJZDYC;
using Mc.Custom.ClientApp.Service.ContractModel.FYZHLS;
using Mc.Custom.Entity.CSBCSJZDYC;
using Mc.MallCardHelper;
using Mc.OpenPlatform.ClientApp.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 【11703】【长沙北辰三角洲大悦城】
    /// </summary>
    public class CSBCSJZDYCController : BaseApiController
    {
        private static CSBCSJZDYCTabBarRepo _tabBarRepo => RepositoryContainer.Resolve<CSBCSJZDYCTabBarRepo>();

        /// <summary>
        ///  获取tabbars
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<CSBCSJZDYCTabBar>> GetTabBars(CSBCSJZDYCTabBarRequest request)
        {
            var result = await _tabBarRepo.GetAsync(d => d.MallID == request.MallID && d.IsDel == false);
            return new ResponseModel<CSBCSJZDYCTabBar> {Code=(int)ClientCode.Success, Data = result };
        }

    }
}
