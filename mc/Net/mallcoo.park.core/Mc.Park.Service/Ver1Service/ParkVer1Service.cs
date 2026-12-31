using Mc.Park.Service.ContractModel;
using Mc.Park.ThirdParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    /// <summary>
    /// 1.0车场服务
    /// </summary>
    public class ParkVer1Service
    {
        /// <summary>
        /// 执行车场接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="method"></param>
        /// <param name="requestParams"></param>
        /// <returns></returns>
        public async Task<InvokeMethodResponse> InvokeMethod(long mallID, string method, List<string> requestParams)
        {
            InvokeMethodResponse result = new InvokeMethodResponse();

            var parkService = await ParkServiceFactory.CreateParkService(mallID);
            var invokeResult = await parkService.InvokeMethod(method, requestParams);
            if (invokeResult.Code != 1)
            {
                result.Code = invokeResult.Code;
                result.Message = invokeResult.Message;
                return result;
            }

            result.Data = invokeResult.Data;
            return result;
        }
    }
}
