using Mc.Park.Entity;
using Mc.Park.ThirdParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.AuthEnterTask
{
    /// <summary>
    /// 支付宝
    /// </summary>
    public class AliPayAuthEnterHandle : IAuthEnterTaskHandle
    {
        AuthChannelsEnterNodeTaskService authChannelsEnterNodeTaskService = RepositoryContainer.Resolve<AuthChannelsEnterNodeTaskService>();
        ParkOpenService parkOpenService = RepositoryContainer.Resolve<ParkOpenService>();

        public async Task<Tuple<bool, string>> EventHandle(AuthChannelsEnterNodeTask authChannelsEnterNodeTask)
        {
            bool flag = false;
            string message = string.Empty;
            try
            {
                //渠道为支付宝
                AlipayParkService alipayParkService = new AlipayParkService(mallID: authChannelsEnterNodeTask.MallID, appid: "", privatekey: "", publickey: "");

                //支付宝车辆驶入通知
                string car_color = WXPayPonitService.getPlateNoColor(authChannelsEnterNodeTask.PlateNo);
                var enterInfoNotify = await alipayParkService.EnterInfoNotify(parking_id: authChannelsEnterNodeTask.ThirdPayParkID
                    , car_number: authChannelsEnterNodeTask.PlateNo, in_time: authChannelsEnterNodeTask.InTime, car_color, authChannelsEnterNodeTask.DelayTime);
                if (enterInfoNotify.Code == 1)
                {
                    flag = true;
                    //更新入场id
                    await parkOpenService.UpdateEnterAuthInfo(authChannelsEnterNodeTask.MallID, authChannelsEnterNodeTask.PlateNo
                        , authChannelsEnterNodeTask.GlobalSerialNumber, authChannelsEnterNodeTask.AuthChannel, enterInfoNotify.Data);
                    // 关闭任务，更新授权信息
                    await authChannelsEnterNodeTaskService.CloseTask(authChannelsEnterNodeTask);
                }
                else
                {
                    message = enterInfoNotify.Message;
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
