using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service.ContractModel.Event;
using Mc.Custom.ClientApp.Service.MQEvent;
using Mc.Custom.Entity.Event;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.Service.ContractModel;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers.MQEvent
{
    public class MQEventController : BaseApiController
    {
        private MQEventService  mQEventService => new MQEventService();

        [HttpPost]
        public async Task<ResponseModel<Tuple<List<AutoEventConfig>, long>>> SearchAutoEventConfig(SearchAutoEventConfigRequest request)
        {
            return await GetResult2(mQEventService.SearchAutoEventConfig, request); 
        }


        [HttpPost]
        public async Task<ResponseModel<bool>> EditEventConfig(EditEventConfigRequest request)
        {
            return await GetResult2(mQEventService.EditEventConfig, request);
        }
    }
}