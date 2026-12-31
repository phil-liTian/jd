using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class EnterExitNotify : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        /// 车场区域编号
        /// </summary>
        public string ParkAreaCode { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public string Time { get; set; }
        /// <summary>
        /// 0=出场，1=进场
        /// </summary>
        public int Type { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},plateNo:{PlateNo}";
        }
    }
}
