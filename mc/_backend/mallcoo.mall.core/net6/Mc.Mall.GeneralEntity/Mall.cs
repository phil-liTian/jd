using Mc.Mall.Enum;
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
    /// 商场信息表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Mall : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///LOGO
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        ///英文名称
        /// </summary>
        public string ENName { get; set; }

        /// <summary>
        ///地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        ///所在城市
        /// </summary>
        public string City { get; set; }
        
        /// <summary>
        /// 联系电话
        /// </summary>
        public string Telphone { get; set; }

        /// <summary>
        /// 联系方式
        /// </summary>
        public string Contacts { get; set; }

        public Status Status { get; set; }


        /// <summary>
        /// 地图坐标
        /// </summary>
        public Loc Location { get; set; }

        /// <summary>
        ///楼层
        /// </summary>
        public List<Floor> FloorList { get; set; }

        #region 集团组织结构
        /// <summary>
        /// 集团ID
        /// </summary>
        public long? GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long? SubGroupID { get; set; }
        /// <summary>
        /// 子集团名称
        /// </summary>
        public string SubGroupName { get; set; }
        #endregion
    }

    /// <summary>
    /// 地理位置类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Loc
    {
        /// <summary>
        ///经度
        /// </summary>
        public double longitude;

        /// <summary>
        ///纬度
        /// </summary>
        public double latitude;

        /// <summary>
        /// 
        /// </summary>
        public Loc()
        { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="longitude">经度</param>
        /// <param name="latitude">纬度</param>
        public Loc(double longitude, double latitude)
        {
            this.latitude = latitude;
            this.longitude = longitude;
        }
    }


    /// <summary>
    /// 楼层实体类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Floor
    {
        /// <summary>
        /// 楼层编号
        /// </summary>
        public int ID;

        /// <summary>
        ///楼层
        /// </summary>
        public string Name;

        /// <summary>
        ///楼层业态，多个以/分隔
        /// </summary>
        public string Tag;

        /// <summary>
        /// 是否有停车场
        /// </summary>
        public bool IsHavePark;

        /// <summary>
        /// 是否有商户
        /// </summary>
        public bool IsHaveShop;

        /// <summary>
        /// 是否是入口楼层
        /// </summary>
        public bool IsEntrance;

        /// <summary>
        /// 构造函数
        /// </summary>
        public Floor()
        {
            IsHavePark = false;
            IsHaveShop = true;
            IsEntrance = false;
        }
    }
}
