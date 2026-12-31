using Mc.Custom.ClientApp.Service.ContractModel.PayCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
   /// <summary>
   /// 支付相关
   /// </summary>
    public class PayCenterService
    {
        #region 消息订阅处理
        /// <summary>
        /// 消息订阅 - 商圈积分通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> MQOfflineConsumeNotify(MQOfflineConsumeNotifyRequest request)
        {
            switch (request.MallType)
            {
                case "CBJT":
                    return await CBJTService.MQOfflineConsumeNotify(request.Data);
                   
            }
            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }
        #endregion
    }
}
