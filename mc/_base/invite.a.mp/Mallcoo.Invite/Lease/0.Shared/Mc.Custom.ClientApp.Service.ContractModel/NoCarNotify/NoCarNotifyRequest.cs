using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.ClientApp.Service.ContractModel.NoCarNotify
{
    /// <summary>
    /// 无车进出场
    /// </summary>
    public class NoCarNotifyRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// openid
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 停车场 Code
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// 进场和出场 1：进场  2：出场
        /// </summary>
        public int Type { get; set; } = 1;

        /// <summary>
        /// pk:帕克  kt：科拓
        /// </summary>
        public string Supplier { get; set; } = "pk";

        /// <summary>
        /// 楼幢
        /// </summary>
        public string Building { get; set; } = "";

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardNo { get; set; }


        public string GetSearchKey()
        {
            return string.Format($"MallID:{MallID},ParkID:{ParkCode},OpenID:{OpenID}");
        }
    }
}
