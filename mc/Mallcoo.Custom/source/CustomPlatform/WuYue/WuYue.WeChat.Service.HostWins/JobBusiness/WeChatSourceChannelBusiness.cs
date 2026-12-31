using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Service.HostWins.JobBusiness
{
  public class WeChatSourceChannelBusiness
    {
        public static async Task WeChatSourceChannelCount(string beginDate, string endDate)
        {
            //获取订阅号列表
            var mallList = await MallInfoService.GetSubMallInfoList();
            if (mallList.Count > 0)
            {
                foreach (var mall in mallList)
                {
                    if (mall.HasSub == true)
                    {
                        //获取AccessToken
                        var accessToken = await WeChatAccessTokenService.GetAccessToken(mall.MallID, 1);
                        var res = await WeChatSourceChannelCountService.GetAndSaveSubData(new ContractModel.WeChat.BaseWeChatRequest(accessToken)
                        {
                            MallID = mall.MallID,
                            begin_date = beginDate,
                            end_date = endDate
                        });
                        //Mc.Util.LocalLog.GetInstance.LogInfo(res + "");
                    }
                }
            }
        }
    }
}
