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
    [RoutePrefix("UserRegisterDaily")]
    public class UserRegisterDailyController : BaseAPIController
    {

        AppUserRegisterDailyCountService appUserRegisterDailyCountService => new AppUserRegisterDailyCountService();
        AppUserRegisterDailyCountSubService appUserRegisterDailyCountSubService => new AppUserRegisterDailyCountSubService();
        /// <summary>
        /// 用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("alluserlist")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<UserListResponse> GetAllUserList(WeChatRequest request)
        {
            switch (request.WeChatType)
            {
                case 1:
                    return await appUserRegisterDailyCountSubService.GetAllUserList(request);
                case 2:
                    return await appUserRegisterDailyCountService.GetAllUserList(request);
                default:
                    var dic1 = await appUserRegisterDailyCountSubService.GetAllUserDic(request);
                    var dic2 = await appUserRegisterDailyCountService.GetAllUserDic(request);
                    foreach (var item in dic2)
                    {
                        if (dic1.ContainsKey(item.Key))
                        {
                            dic1[item.Key].CancelCount += item.Value.CancelCount;
                            dic1[item.Key].FollowCount += item.Value.FollowCount;
                            dic1[item.Key].InstallCount += item.Value.InstallCount;
                            dic1[item.Key].RegisterCount += item.Value.RegisterCount;
                            dic1[item.Key].CardCount += item.Value.CardCount;
                            dic1[item.Key].RegRate += item.Value.RegRate;
                            dic1[item.Key].WXCount += item.Value.WXCount;
                            dic1[item.Key].Date = item.Value.Date;
                            dic1[item.Key].MallName = item.Value.MallName;
                            dic1[item.Key].CardOpenCount += item.Value.CardOpenCount;
                            dic1[item.Key].CardBindCount += item.Value.CardBindCount;
                            dic1[item.Key].NetFollowCount += item.Value.NetFollowCount;
                            dic1[item.Key].CardRate += item.Value.CardRate;
                        }
                        else
                        {
                            dic1.Add(item.Key, item.Value);
                        }
                    }
                    return new UserListResponse() { Data = dic1.Values };
            }
        }

        /// <summary>
        /// 用户日注册列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<RegisterUserDailyV2Response> GetRegisterUserDailyList(RegisterUserDailyV2Request request)
        {
            return await RegisterUserDailyCountV2Service.GetRegisterUserDailyList(request);
        }
    }
}
