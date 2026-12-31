using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class FreeSpaceNumModel
    {
        /// <summary>
        /// 停车场id
        /// </summary>
        public int ParkID { get; set; }

        /// <summary>
        /// 停车场编码
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 空余车位数
        /// </summary>
        public int FreeSpaceNum { get; set; }
    }

    public class GetFreeSpaceNumRequest : RequestModel, ISearchKey
    {
        /// <summary>
        ///  商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 停车场id
        /// </summary>
        public int ParkID { get; set; }

        /// <summary>
        /// 停车场编码
        /// </summary>
        public string ParkCode { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}";
        }
    }

    public class GetFreeSpaceNumResponse : ResponseModel<List<FreeSpaceNumModel>>
    {

    }
}
