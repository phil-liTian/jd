using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;
using System.Runtime.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class CustomModel
    {
        
    }

    public class CustomResponse : ResponseModel<CustomModel>
    {
        [DataMember(Name = "d")]
        public new string Data { get; set; }
    }

    public class CustomRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public OperType Type { get; set; } = OperType.JdScanPay;

        /// <summary>
        /// 扫码内容
        /// </summary>
        public string Qrc { get; set; }
    }


    /// <summary>
    /// 类型
    /// </summary>
    public enum OperType
    {
        /// <summary>
        /// 京东扫码支付
        /// </summary>
        JdScanPay = 1,
    }
}
