using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class MQBaseRequest<TData> : RequestModel, ISearchKey
        where TData : IMQMessageModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string MallType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public TData Data { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual string GetSearchKey()
        {
            return $"mid:{Data.GetMallID()},type:{MallType},uid:{Data.GetUID()}";
        }
    }

    public interface IMQMessageModel
    {
        long GetMallID();
        long GetUID();
    }
}
