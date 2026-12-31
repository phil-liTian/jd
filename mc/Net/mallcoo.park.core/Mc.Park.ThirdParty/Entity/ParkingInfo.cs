using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 停车场信息
    /// </summary>
    public class ParkingInfo
    {
        /// <summary>
        /// 停车场id
        /// </summary>
        public int ParkID { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 总车位数
        /// </summary>
        public int TotalSpaceNum { get; set; }

        /// <summary>
        /// 剩余车位数
        /// </summary>
        public int FreeSpaceNum { get; set; }
    }

    /// <summary>
    /// 停车场楼层
    /// </summary>
    public class ParkingFloor
    {

        /// <summary>
        /// 楼层id
        /// </summary>
        public int FloorID { get; set; }

        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 楼层地图URL
        /// </summary>
        public string FloorMap { get; set; }
    }

    /// <summary>
    /// 区域
    /// </summary>
    public class ParkingArea
    {
        /// <summary>
        /// 楼层id
        /// </summary>
        public int FloorID { get; set; }

        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 区域ID
        /// </summary>
        public int AreaID { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public string AreaName { get; set; }
    }

    /// <summary>
    /// 车辆位置信息
    /// </summary>
    public class CarLocInfo
    {
        /// <summary>
        /// 停车场id
        /// </summary>
        public int ParkID { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 楼层名称 (第三方必须返回)
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 停车位编号 (第三方必须返回)
        /// </summary>
        public string SpaceNo { get; set; }

        /// <summary>
        /// 车辆图片 (第三方必须返回)
        /// </summary>
        public string CarImage { get; set; }

        /// <summary>
        /// 进场时间 (第三方必须返回)
        /// </summary>
        public string EntryTime { get; set; }

        /// <summary>
        /// 已停放时长(HH:mm:ss)
        /// </summary>
        public string ParkingMinutes { get; set; }
    }

    /// <summary>
    /// 停车位状态
    /// </summary>
    public class ParkingSpaceStatus
    {
        /// <summary>
        /// 停车场id
        /// </summary>
        public int ParkID { get; set; }

        /// <summary>
        /// 停车位编号
        /// </summary>
        public string SpaceNo { get; set; }

        /// <summary>
        /// 状态(0: 未占用；1：占用)
        /// </summary>
        public int Status { get; set; }
    }

    /// <summary>
    /// 空余车位信息
    /// </summary>
    public class FreeSpaceNumInfo
    {
        /// <summary>
        /// 停车场id   用ParkCode替代
        /// </summary>
        public int ParkID { get; set; }

        /// <summary>
        ///  停车场编号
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

    /// <summary>
    /// 空车位推荐列表
    /// </summary>
    public class NoCarplaceList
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
        /// 预定订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 预定时间
        /// </summary>
        public DateTime BookTime { get; set; }

        /// <summary>
        /// 预定时长
        /// </summary>
        public int TimeLength { get; set; }
    }

    public class CarPlaceHistory
    {
        /// <summary>
        /// 车位编号
        /// </summary>
        public string SpaceNo { get; set; }

        /// <summary>
        /// 过期预留时间
        /// </summary>
        public DateTime ObligateTime { get; set; }

        /// <summary>
        /// 预订状态
        ///0：预订中
        ///1：预订成功
        ///2：预订失败
        /// </summary>
        public int Status { get; set; }
    }
}