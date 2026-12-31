using Mc.Park.Entity;
using Mc.Park.ThirdParty;
using Mc.PayCenter.Protocol.Std;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.AuthEnterTask
{
    /// <summary>
    /// 微信
    /// </summary>
    public class WeiXinPayAuthEnterHandle : IAuthEnterTaskHandle
    {
        AuthChannelsEnterNodeTaskService authChannelsEnterNodeTaskService = RepositoryContainer.Resolve<AuthChannelsEnterNodeTaskService>();
        ParkService parkService = RepositoryContainer.Resolve<ParkService>();

        public async Task<Tuple<bool, string>> EventHandle(AuthChannelsEnterNodeTask authChannelsEnterNodeTask)
        {
            bool flag = false;
            string message = string.Empty;
            try
            {
                PayAccountWxMpRequest payRequest = new PayAccountWxMpRequest()
                {
                    MallId = authChannelsEnterNodeTask.MallID,
                    PayTarget = 3,
                    RouteParam = new Dictionary<string, string>() { }
                };
                payRequest.RouteParam = new Dictionary<string, string>();
                payRequest.RouteParam.Add("ParkID", authChannelsEnterNodeTask.ParkID.ToString());
                payRequest.RouteParam.Add("parkingid", authChannelsEnterNodeTask.ParkID.ToString());

                //获取微信无感支付账号信息 
                var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountWxMpAsync(payRequest);

                if (account.Code == 1)
                {
                    //微信渠道
                    WeChatPayService wechatParkService = null;
                    if (account.Data.IsSubAccount)
                    {
                        wechatParkService = new WeChatPayService(authChannelsEnterNodeTask.MallID, account.Data.ParentAppId, account.Data.ParentMchId, account.Data.AppId, account.Data.MchId);
                    }
                    else
                    {
                        wechatParkService = new WeChatPayService(authChannelsEnterNodeTask.MallID, account.Data.AppId, account.Data.MchId, "", "");
                    }

                    var parkT = await parkService.Detail(authChannelsEnterNodeTask.ParkID);
                    var park = parkT.Data;
                    //微信车辆驶入通知
                    var enterInfoNotify = await wechatParkService.EnterInfoNotify(plateNo: authChannelsEnterNodeTask.PlateNo, inTime: authChannelsEnterNodeTask.InTime, parkName: park.ParkName);
                    if (enterInfoNotify.Code == 1)
                    {
                        flag = true;
                        // 关闭任务，更新授权信息
                        await authChannelsEnterNodeTaskService.CloseTask(authChannelsEnterNodeTask);
                    }
                    else
                    {
                        message = enterInfoNotify.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                flag = false;
            }

            return new Tuple<bool, string>(flag, message);
        }
    }
}
