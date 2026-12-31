using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.WeChat.API.Filter;
using WuYue.WeChat.API.Util;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.Service;

namespace WuYue.WeChat.API.Controllers
{
    public class AppMemberActiveHourlyCountV2Controller : ApiController
    {
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<AppMemberActiveHourlyV2Response> GetRegisterUserDailyList(AppMemberActiveHourlyV2Request request)
        {
            return await AppMemberActiveHourlyCountV2Service.GetAppMemberActiveHourlyV2List(request);
        }
    }
}
