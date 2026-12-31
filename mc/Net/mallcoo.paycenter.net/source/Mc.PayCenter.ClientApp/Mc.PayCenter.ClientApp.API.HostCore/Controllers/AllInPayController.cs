using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 通联支付回调
    /// </summary>
    public class AllInPayController: BaseCallBackController
    {
        public AllInPayController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {

        }

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <returns></returns>
        public async Task<string> WxCallBack()
        {
            return await base.CallBack(PayChannel.AllInWxPay);
        }
    }
}
