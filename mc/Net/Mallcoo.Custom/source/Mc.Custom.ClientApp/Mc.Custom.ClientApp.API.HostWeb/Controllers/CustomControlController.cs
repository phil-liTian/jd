using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.CustomControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class CustomControlController : BaseApiController
    {
        public async Task<WYHomeControlResponse> WYHomeControl(WYHomeControlRequest request)
        {
            return await CustomControlService.WYHomeControl(request);
        }

        public async Task<TabHomeControlResponse> TabHomeControl(TabHomeControlRequest request)
        {
            return await CustomControlTabService.TabHomeControl(request);
        }

        public async Task<TabHomeControlResponse> TabModuleConfig(TabHomeControlRequest request)
        {
            return await CustomControlTabService.TabModuleConfig(request);
        }
        [HttpPost]
        public async Task<TabModelShoppingListResponse> GetTabModuleShoppingList(TabModelShoppingListRequest request)
        {
            return await CustomControlTabService.GetTabModuleShoppingList(request);
        }
    }
}