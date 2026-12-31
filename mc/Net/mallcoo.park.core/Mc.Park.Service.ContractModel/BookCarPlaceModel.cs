using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 预定车位
    /// </summary>
    public class BookCarPlaceModel
    {
        /// <summary>
        /// 楼层名
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 区域名
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 车位编号
        /// </summary>
        public string SpaceNo { get; set; }

        /// <summary>
        /// 预定时间
        /// </summary>
        public DateTime BookTime { get; set; }

        /// <summary>
        /// 过期预留时间
        /// </summary>
        public DateTime ObligateTime { get; set; }

        /// <summary>
        /// 预定时长
        /// </summary>
        public int TimeLength { get; set; }
    }

    public class BookCarPlaceRequest : RequestModel, ISearchKey
    {
        public long mallID { get; set; }

        /// <summary>
        /// 车场编号
        /// </summary>
        public long parkCode { get; set; }

        /// <summary>
        /// 车位号
        /// </summary>
        public string spaceNo { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string plateNo { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string userName { get; set; }

        /// <summary>
        /// 预定开始时间
        /// </summary>
        public string beginTime { get; set; }

        /// <summary>
        /// 预定结束时间
        /// </summary>
        public string endTime { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string orderNo { get; set; }

        public string GetSearchKey()
        {
            return $"{mallID}_{plateNo}_{orderNo}";
        }
    }

    public class GetCarPlaceListRequest : RequestModel, ISearchKey
    {
        public long mallID { get; set; }

        /// <summary>
        /// 需要返回的空车位数
        /// </summary>
        public int carPlaceNum { get; set; }

        /// <summary>
        /// 车场编号
        /// </summary>
        public long parkCode { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string plateNo { get; set; }

        public string GetSearchKey()
        {
            return $"{mallID}_{plateNo}";
        }
    }


    public class GetCarPlaceResponse : ResponseModel<BookCarPlaceModel>
    {

    }
    public class GetCarPlaceListResponse : ResponseModel<List<BookCarPlaceModel>>
    {

    }

    public class BookCarPlaceResponse : ResponseModel<bool>
    {

    }
}
