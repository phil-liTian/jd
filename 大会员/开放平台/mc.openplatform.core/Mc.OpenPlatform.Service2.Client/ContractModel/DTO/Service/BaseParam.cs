using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service2.ContractModel.DTO.Service
{
    /// <summary>
    /// 基础参数
    /// </summary>
    [DataContract]
    public class BaseParam : Raven.Rpc.IContractModel.RequestModel
    {
        [DataMember(Name = "Header")]
        public override Header Header { get => base.Header; set => base.Header = value; }
    }
}
