using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 分账相关参数
    /// </summary>
    public class OrderSharingRequest : RequestModel, ISearchKey
    {
        public string GetSearchKey()
        {
            throw new NotImplementedException();
        }
    }
}
