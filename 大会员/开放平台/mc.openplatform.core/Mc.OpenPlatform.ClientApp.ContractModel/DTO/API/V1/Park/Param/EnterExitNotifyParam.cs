using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param
{
    public class EnterExitNotifyParam : BaseParam, ISearchKey
    {
        /// <summary>
        /// 区域编号
        /// </summary>
        public string ParkAreaCode { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// 时间（yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string Time { get; set; }
        /// <summary>
        /// 出入场类型（0为出场，1为进场
        /// </summary>
        public int Type { get; set; }


        public string GetSearchKey()
        {
            return $"EnterExitNotifyParam_{ParkAreaCode}_{PlateNo}";
        }
    }
}
