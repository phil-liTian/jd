using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    /// <summary>
    /// 无内容返回，Code=1
    /// </summary>
    public class MQNoResultResponse : ResponseModel
    {
        public MQNoResultResponse()
        {
            Code = 1;
        }

        /// <summary>
        /// 默认成功的结果
        /// </summary>
        /// <returns></returns>
        public static MQNoResultResponseSuccess MQNoResultResponseSuccess()
        {
            return success;
        }

        readonly static MQNoResultResponseSuccess success = new MQNoResultResponseSuccess();

        /// <summary>
        /// 失败的结果
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static MQNoResultResponseFail MQNoResultResponseFail(string message)
        {
            return new MQNoResultResponseFail(message);
        }
    }
    /// <summary>
    /// 成功的结果
    /// </summary>
    public sealed class MQNoResultResponseSuccess : MQNoResultResponse
    {
        public override int Code { get => 1; }
        public override string Message { get => base.Message; }
    }
    /// <summary>
    /// 失败的结果
    /// </summary>
    public sealed class MQNoResultResponseFail : MQNoResultResponse
    {
        public override int Code { get => 0; }
        public MQNoResultResponseFail(string message)
        {
            Message = message;
        }
    }
}
