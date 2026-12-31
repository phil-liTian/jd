using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.IFS
{
    /// <summary>
    /// 无牌车
    /// </summary>
    public class NoCarBaseRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 车场编号
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public virtual string GetSearchKey()
        {
            return $"{MallID},{ParkCode}";
        }
    }

    /// <summary>
    /// 无牌车出入场
    /// </summary>
    public class NoCarEnterOrExitRequest: NoCarBaseRequest
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// 时间戳（aes加密）
        /// </summary>
        public string TimeStamp { get; set; }

        /// <summary>
        /// 入场:1，出场：2
        /// </summary>
        public int Type { get; set; } = 1;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"{MallID},{ParkCode},{DeviceId},{OpenID}";
        }
    }
}
