using Mc.Mall.Enum;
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
    /// 商户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Shop : IAutoIncr<long>
    {
        /// <summary>
        /// 商户主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }  
        
        /// <summary>
        /// 商户别名
        /// </summary>
        public string SecondaryName { get; set; }

        /// <summary>
        ///地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 商户类型
        /// </summary>
        public ShopType ShopType { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        public string CommercialTypeName { get; set; }
        /// <summary>
        /// 业态ID 二级
        /// </summary>
        public int SubCommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        ///logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        ///photo
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        ///Telphone
        /// </summary>
        public string Telphone { get; set; }

        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }

        /// <summary>
        /// 商铺和楼层多对多关系列表
        /// </summary>
        public List<ShopFloor> ShopFloorList { get; set; }

        /// <summary>
        /// 面积
        /// </summary>
        public double Area { get; set; }

        /// <summary>
        /// 商户自定义编号
        /// </summary>
        public string ShopCode { get; set;}

        /// <summary>
        /// 商户位置
        /// </summary>
        public Location Location { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public Shop()
        {
            Area = 0;
        }

    }

    #region 增加商铺楼层多对多关系
    /// <summary>
    ///商户实体类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopFloor
    {
        /// <summary>
        /// 楼层系统id
        /// </summary>
        public int FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName;

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo;

        /// <summary>
        /// 室内定位坐标X
        /// </summary>
        public double InnerLocationX;

        /// <summary>
        /// 室内定位坐标Y
        /// </summary>
        public double InnerLocationY;

        /// <summary>
        /// 平面图中区域ID
        /// </summary>
        public string MapAreaID;

        /// <summary>
        /// 是否删除
        /// </summary>
        public Boolean DelLoc;

        /// <summary>
        /// 初始化默认值
        /// </summary>
        public ShopFloor()
        {
            InnerLocationX = 0;
            InnerLocationY = 0;
            DelLoc = false;
        }

    }
    #endregion

    #region 商户位置
    /// <summary>
    /// 全球经纬度位置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Location
    {
        /// <summary>
        /// 经度
        /// </summary>
        public double longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        public double latitude { get; set; }
    }
    #endregion


    #region 商户电话
    public class TelPhone
    {
        /// <summary>
        /// 号码说明
        /// </summary>
        public string PhoneRemark { get; set; }
        /// <summary>
        /// 固定电话号码
        /// </summary>
        public string Phone { get; set; }
    }
    #endregion



}
