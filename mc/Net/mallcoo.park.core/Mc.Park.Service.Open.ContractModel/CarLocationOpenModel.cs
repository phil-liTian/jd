using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.ContractModel
{
    public class CarLocationOpenModel
    {
        /// <summary>
        /// 停车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 楼层ID
        /// </summary>
        public int FloorID { get; set; }

        /// <summary>
        /// 地图区域ID
        /// </summary>
        public string MapAreaID { get; set; }

        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 停车位编号
        /// </summary>
        public string SpaceNo { get; set; }

        /// <summary>
        /// 车辆图片
        /// </summary>
        public string CarImage { get; set; }
    }

    public class CarLocationOpenRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// 页面大小
        /// </summary>
        public int pageSize { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    [DataContract]
    public class CarLocationOpenResponse : ResponseModel<List<CarLocationOpenModel>>
    {
        /// <summary>
        /// 是否支持车辆快照
        /// </summary>
        [DataMember(Name = "ips")]
        public bool IsSupportCarSnapshot { get; set; }
    }
}
