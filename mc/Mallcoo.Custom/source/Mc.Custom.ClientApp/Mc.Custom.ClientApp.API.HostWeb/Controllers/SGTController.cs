using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.SGT;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class SGTController:BaseApiController
    {
        static SGTService sgtService => new SGTService();

        [HttpPost]
        public async Task<MallFloorResponse> GetFloor(SGTMallRequest request)
        {
            var res = await sgtService.GetFloor(request);
            return res;

        }
        [HttpPost]
        public async Task<GetMallCateListResponse> GetMallCategoryList(SGTMallRequest request)
        {
            var res = await sgtService.GetMallCategoryList(request);
            return res;
        }

        /// <summary>
        /// 获取全部商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
       [HttpPost]
        public async Task<MallShopListResponse> GetMallShopList(MallShopListRequest request)
        {
            var res = await sgtService.GetMallShopList(request);
            return res;
        }

        /// <summary>
        /// 获取全部美食商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallShopListResponse> GetMallCateShopList(MallShopListRequest request)
        {
            var res = await sgtService.GetMallCateShopList(request);
            return res;
        }
        /// <summary>
        /// 获取商场所有的会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallMemberPrivilegeResponse> GetMallMemberPrivilege(SGTMallRequest request)
        {
            var res = await sgtService.GetMallMemberPrivilege(request);
            return res;
        }
    }
}
