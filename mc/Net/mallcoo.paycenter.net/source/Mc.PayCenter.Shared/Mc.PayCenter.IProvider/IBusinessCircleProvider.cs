using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.ProviderEntity.BusinessCircle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IProvider
{
    public interface IBusinessCircleProvider
    {
        /// <summary>
        /// 同步停车状态
        /// </summary>
        /// <param name="x509"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        Task<SyncParkingStateResponse> DoSyncParkingState<T>(T account, SyncParkingStateRequest Data);
    }
}
