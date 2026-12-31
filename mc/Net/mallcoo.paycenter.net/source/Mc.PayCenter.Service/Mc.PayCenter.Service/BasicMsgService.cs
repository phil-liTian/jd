using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IBasicMsgService))]
    public class BasicMsgService: IBasicMsgService
    {
        private IServiceCollection services = null;

        public BasicMsgService(IServiceCollection _services)
        {
            services = _services;
        }

        /// <summary>
        /// 获取基础信息相关接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<string>> GetBasicMessage(GetBasicMessageRequest request)
        {
            IBasicProvider provider = Util.ObjectFactory.GetInstance<IBasicProvider>(services,(int)request.ApplyCategories);
            if (provider == null)
            {
                throw new McPayMpException(ResponseCode.ChannelNotSupportFund);
            }

            var response = await provider.GetBasicMessage(request.MallId, request.MsgType, request.Body);
            return PayResponse<string>.Success(response);
        }
    }
}
