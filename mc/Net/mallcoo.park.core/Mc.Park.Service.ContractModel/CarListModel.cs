using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class CarListModel
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 车辆状态(0:未入场/已出场，1：已入场)
        /// </summary>
        public int CarStatus { get; set; }

        /// <summary>
        /// 授权渠道
        /// </summary>
        public AuthChannel AuthChannel { get; set; }

        /// <summary>
        /// 车牌输入类别  0  标准， 1  港澳台支持
        /// </summary>
        public int CarInputType { get; set; }
    }

    public class GetCarListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UID 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{ParkID}";
        }
    }

    public class GetCarListResponse : ResponseModel<List<CarListModel>>
    {

    }
}