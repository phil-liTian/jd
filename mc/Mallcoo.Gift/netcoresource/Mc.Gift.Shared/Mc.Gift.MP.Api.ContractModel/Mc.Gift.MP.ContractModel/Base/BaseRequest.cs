using Raven.Rpc.IContractModel;
using System;

namespace Mc.Gift.MP.ContractModel.Base
{
    public class BaseRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// tracingr日志的Key
        /// </summary>
        /// <returns></returns>
        public virtual string GetSearchKey()
        {
            return string.Empty;
        }
    }
}
