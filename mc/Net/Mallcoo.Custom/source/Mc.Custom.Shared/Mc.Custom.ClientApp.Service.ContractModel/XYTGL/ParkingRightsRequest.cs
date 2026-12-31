using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XYTGL
{
    public class ParkingRightsRequest : RequestModel, ISearchKey
    {
        /// <summary>
        ///  MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// Mobile
        /// </summary>
        public string Mobile { get; set; }
       
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }
    }

    public class ParkingRightsResponse : ResponseModel<ParkingRightsModel>
    {

    }

    public class ParkingRightsModel
    {
        /// <summary>
        /// 会员卡级别
        /// </summary>
        public long TypeID { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string TypeName { get; set; }
        /// <summary>
        /// 权益类型 1:金额 2：时长
        /// </summary>
        public int RightsType { get; set; }

        /// <summary>
        /// 减免值
        /// </summary>
        public int Val { get; set; }
    }
}
