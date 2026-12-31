using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.Abstract
{
    /// <summary>
    /// 资金服务
    /// </summary>
    public interface IMoneyService
    {
        /// <summary>
        /// 创建支付地址
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="mallId"></param>
        /// <param name="payRecordId"></param>
        /// <param name="fee"></param>
        /// <returns></returns>
        Task<ResponseModel<string, int>> CreatePayUrlAsync(PayType channel, long mallId, string payRecordId, double fee);
    }
}
