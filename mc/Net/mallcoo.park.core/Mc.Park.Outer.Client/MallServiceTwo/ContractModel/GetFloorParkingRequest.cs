using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.MallServiceTwo.Service.ContractModel
{
    /// <summary>
    /// 获取楼层信息
    /// </summary>
    public class GetFloorParkingRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public string floorName { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{mallID}_{floorName}";
        }
    }

    public class GetFloorParkingResponse: ResponseModel<GetFloorParkingDataWrap>
    {
        
    }

    public class GetFloorParkingDataWrap 
    {
        public int bizCode { get; set; }
        public string msg { get; set; }
        public GetFloorParkingDataFloor data { get; set; }
    }

    public class GetFloorParkingDataFloor
    { 
        public int floorId { get; set; }
        public List<GetFloorParkingData> parkingDTOS { get; set; }
    }


    /// <summary>
    /// 
    /// </summary>
    public class GetFloorParkingData
    {
        /// <summary>
        /// 标识
        /// </summary>
        public int id { get; set; }

        /// <summary>
        /// 区域ID
        /// </summary>
        public string mapAreaID { get; set; }

        /// <summary>
        /// 区域名称
        /// </summary>
        public string area { get; set; }

        /// <summary>
        /// 停车位
        /// </summary>
        public string parkingNo { get; set; }
    }



}
