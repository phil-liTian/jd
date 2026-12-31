using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Enum;

namespace WuYue.BI.ContractModel.MP
{
    public class GetParkingFeeRequest : RequestModel
    {
        public long ID { get; set; }
    }

    public class AddParkingFeeRequest : RequestModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 缴费信息
        /// </summary>
        public string ParkingFeeInfo { get; set; }

    }

    public class GetParkingFeeListRequest : PageRequestModel
    {

    }
}
