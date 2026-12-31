using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    public class XTDBigScreenLoginRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        /// 设备号
        /// </summary>
        public string DeviceNo { get; set; }
        /// <summary>
        /// 流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},dev:{DeviceNo},trade:{TradeSerialNo}";
        }
    }
}
