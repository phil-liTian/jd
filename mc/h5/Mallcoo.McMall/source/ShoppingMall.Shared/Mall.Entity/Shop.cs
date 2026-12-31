using Mallcoo.Lib.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mall.Entity
{
    /// <summary>
    /// 商户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Shop : Repository.IEntity.IAutoIncr<long>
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
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户别名
        /// </summary>
        public string SecondaryName { get; set; }

        /// <summary>
        /// 商户电话
        /// </summary>
        public string Telphone { get; set; }

        //     商铺和楼层多对多关系列表
        public List<ShopFloorModel> ShopFloorList { get; set; }

        ///// <summary>
        ///// 所在楼层
        ///// </summary>
        //public string FloorName { get; set; }

        ///// <summary>
        ///// 所在楼层
        ///// </summary>
        //public long FloorID { get; set; }

        ///// <summary>
        ///// 铺位号
        ///// </summary>
        //public string DoorNo { get; set; }

        /// <summary>
        ///地址
        /// </summary>
        public string Address { get; set; }

        public string PinYin { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 商户头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 商户自定义编号
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 商户位置
        /// </summary>
        public Location Location { get; set; }

        public Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public Shop()
        { }
    }

    [BsonIgnoreExtraElements]
    public class ShopFloorModel {
        //
        // 摘要:
        //     是否删除
        public bool DelLoc;
        //
        // 摘要:
        //     铺位号
        public string DoorNo;
        //
        // 摘要:
        //     楼层系统id
        public int FloorID;
        //
        // 摘要:
        //     所在楼层
        public string FloorName;
        //
        // 摘要:
        //     室内定位坐标X
        public double InnerLocationX;
        //
        // 摘要:
        //     室内定位坐标Y
        public double InnerLocationY;
        //
        // 摘要:
        //     平面图中区域ID
        public string MapAreaID;

        //
        // 摘要:
        //     初始化默认值
        public ShopFloorModel() { }
    }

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
}
