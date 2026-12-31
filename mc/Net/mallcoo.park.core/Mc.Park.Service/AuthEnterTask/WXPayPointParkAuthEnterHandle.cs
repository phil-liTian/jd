using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.AuthEnterTask
{
    /// <summary>
    /// 微信支付分
    /// </summary>
    public class WXPayPointParkAuthEnterHandle : IAuthEnterTaskHandle
    {
        AuthChannelsEnterNodeTaskService authChannelsEnterNodeTaskService = RepositoryContainer.Resolve<AuthChannelsEnterNodeTaskService>();
        WXPayPonitService wxPayPonitService = RepositoryContainer.Resolve<WXPayPonitService>();
        ParkService parkService = RepositoryContainer.Resolve<ParkService>();
        ParkOpenService parkOpenService = RepositoryContainer.Resolve<ParkOpenService>();

        public async Task<Tuple<bool, string>> EventHandle(AuthChannelsEnterNodeTask authChannelsEnterNodeTask)
        {
            bool flag = false;
            string message = string.Empty;
            try
            {
                var parkT = await parkService.Detail(authChannelsEnterNodeTask.ParkID);
                var park = parkT.Data;
                var wxpointRes = await wxPayPonitService.EnterInfoNotify(authChannelsEnterNodeTask.MallID, park.ID, plateNo: authChannelsEnterNodeTask.PlateNo
                            , inTime: authChannelsEnterNodeTask.InTime, parkName: park.ParkName, outParkingNo: authChannelsEnterNodeTask.GlobalSerialNumber);
                if (wxpointRes.Code == 1)
                {
                    flag = true;
                    //更新入场id
                    await parkOpenService.UpdateEnterAuthInfo(authChannelsEnterNodeTask.MallID, authChannelsEnterNodeTask.PlateNo
                        , authChannelsEnterNodeTask.GlobalSerialNumber, authChannelsEnterNodeTask.AuthChannel, wxpointRes.Data);
                    // 关闭任务，更新授权信息
                    await authChannelsEnterNodeTaskService.CloseTask(authChannelsEnterNodeTask);
                }
                else
                {
                    flag = false;
                    message = wxpointRes.Message;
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
