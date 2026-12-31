using Mc.PayCenter.ProviderEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 积分同步类的provider
    /// </summary>
    public interface IPointsProvider
    {
        /// <summary>
        /// 同步微信积分
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        Task<SyncPointsResponse> DoSyncPoints<T>(T account, PointsSyncRequest Data);
    }
}
