using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// 商场楼层平面图实体
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MallFloorPlan:IEntity<string>
    {
        /// <summary>
        /// 
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 楼层索引(-2、-1、0、1、2、3等)
        /// </summary>
        public int FloorID { get; set; }

        /// <summary>
        /// SVG XML文本
        /// </summary>
        public string SVG { get; set; }

        /// <summary>
        /// 地图区域铺位号列表
        /// </summary>
        public List<FloorMapArea> MapAreaList { get; set; }

        /// <summary>
        /// 入驻商户列表
        /// </summary>
        public List<FloorShop> ShopList { get; set; }

        /// <summary>
        /// 入驻商户列表
        /// </summary>
        public List<FloorParking> ParkingList { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long? UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 同步状态【-1:失败 0:同步中 1:同步成功】
        /// </summary>
        public int SyncStatus { get; set; }

        /// <summary>
        /// 同步操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LastSyncTime { get; set; }

        /// <summary>
        /// 正北偏移角度
        /// </summary>
        public double OffsetAngle { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        public MallFloorPlan()
        {
            ParkingList = new List<FloorParking>();
            ShopList = new List<FloorShop>();
            MapAreaList = new List<FloorMapArea>();
            UpdateTime = DateTime.Now;
            SyncStatus = 1;
            OffsetAngle = 0.0;
        }
    }

    /// <summary>
    /// 楼层平面图入驻商家实体
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class FloorShop
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ID;

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 平面图中区域ID
        /// </summary>
        public string MapAreaID;

        /// <summary>
        /// svg显示优先级 数字越大，优先级越高
        /// </summary>
        public long Priority;

        public FloorShop()
        {
            Priority = 0;
        }
    }

    /// <summary>
    /// 楼层平面图停车场车位实体
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class FloorParking
    {
        /// <summary>
        /// 车位ID
        /// </summary>
        public long ID;

        /// <summary>
        /// 平面图中区域ID
        /// </summary>
        public string MapAreaID;

        /// <summary>
        /// 区域名称
        /// </summary>
        public string Area;

        /// <summary>
        /// 车位号
        /// </summary>
        public string ParkingNo;

    }

    /// <summary>
    /// 楼层平面图地图区域
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class FloorMapArea
    {
        /// <summary>
        /// 地图区域ID
        /// </summary>
        public string ID;

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo;

        /// <summary>
        /// 铺位主入口
        /// </summary>
        public InnerLoc DoorLoc;

        ///// <summary>
        ///// 铺位门入口
        ///// </summary>
        //public List<InnerLoc> DoorList;

        /// <summary>
        /// 构造函数
        /// </summary>
        public FloorMapArea()
        {
            DoorLoc = new InnerLoc();
            //DoorList = new List<InnerLoc>();
        }

    }


    /// <summary>
    /// 室内定位坐标
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InnerLoc
    {
        /// <summary>
        /// x轴
        /// </summary>
        public double X;
        /// <summary>
        /// y轴
        /// </summary>
        public double Y;

        /// <summary>
        /// 
        /// </summary>
        public InnerLoc() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public InnerLoc(double x, double y)
        {
            X = x;
            Y = y;
        }
    }
}
