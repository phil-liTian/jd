using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商场账号权限配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallAccountConfig : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        public string Account { get; set; }

        /// <summary>
        /// 账号userID
        /// </summary>
        public long AccountUserID {  get; set; }


        /// <summary>
        /// 联系人 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 显示姓名或昵称 
        /// </summary>

        public string Name { get; set; }

        /// <summary>
        /// 1 按楼层 2 按店铺
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 业务模块
        /// </summary>
        public List<BusinessModule> BusinessModuleList { get; set; }


        /// <summary>
        ///管理楼层
        /// </summary>
        public List<FloorInfo> FloorList { get; set; }


        /// <summary>
        ///管理楼层
        /// </summary>
        public List<int> FloorIDList { get; set; }

        /// <summary>
        /// 商户ID集合
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        public MallAccountConfig()
        {
            BusinessModuleList = new List<BusinessModule>();
            FloorList=new List<FloorInfo>();
            Status = Status.Normal;
        }
    }

    /// <summary>
    /// 楼层信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FloorInfo
    {

        /// <summary>
        /// 楼层系统id
        /// </summary>        
        public int FloorID { get; set; }

        /// <summary>
        /// 所在楼层
        /// </summary>
        public string FloorName { get; set; }

        public FloorInfo()
        {
        }

        public FloorInfo(int floorID, string floorName)
        {
            FloorID = floorID;
            FloorName = floorName;
        }
    }
}
