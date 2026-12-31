using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 基础信息服务接口
    /// </summary>
    public interface IBasicMsgService
    {
        /// <summary>
        /// 获取基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<string>> GetBasicMessage(GetBasicMessageRequest request);
    }
}
