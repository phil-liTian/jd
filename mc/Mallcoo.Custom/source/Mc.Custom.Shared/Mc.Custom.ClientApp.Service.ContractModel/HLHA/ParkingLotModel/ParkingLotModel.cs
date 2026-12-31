using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HLHA
{
    public class ParkingLotModel
    {
        public int ID { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkingName { get; set; }

        /// <summary>
        /// 总车位数
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 剩余车位数
        /// </summary>
        public int Remain { get; set; }
    }
}
