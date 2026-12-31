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
    public class CardMemberDailyController : ApiController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<CardMemberDailyResponse> GetRegisterUserDailyList(CardMemberDailyRequest request)
        {
            return await CardMemberDailyCountService.GetAppRegisterUserDailyList(request);
        }
    }
}
