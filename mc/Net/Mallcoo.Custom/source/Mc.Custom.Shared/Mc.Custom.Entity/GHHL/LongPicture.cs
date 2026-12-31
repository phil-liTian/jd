using Mc.Custom.Enum.GHHL;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.GHHL
{
    /// <summary>
    /// 瀑布流长图
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class LongPicture : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户logo
        /// </summary>
        public string ShopLogo { get; set; }

        /// <summary>
        /// 商户楼层铺位号
        /// </summary>
        public string ShopDoorNo { get; set; }

        /// <summary>
        /// 展示标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 外部链接
        /// </summary>
        public string OuterLinkUrl { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;

        /// <summary>
        /// 展示时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ShowTimeStart { get; set; }

        /// <summary>
        /// 展示时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ShowTimeEnd { get; set; }

        /// <summary>
        /// 展示图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
   

        /// <summary>
        /// 构造函数
        /// </summary>
        public LongPicture()
        {
            CreateTime = DateTime.Now;
        }
    }

    public class ShopInfo
    {
        //
        // 摘要:
        //     /// 所在楼层 ///
        public string FloorName;

        //
        // 摘要:
        //     /// 铺位号 ///
        public string DoorNo { get; set; }

        //
        // 摘要:
        //     /// 地址 ///
        public string Address { get; set; }

        //
        // 摘要:
        //     /// Logo ///
        public string Logo { get; set; }
  
        //
        // 摘要:
        //     /// 商户ID ///
        public long ShopID { get; set; }
       
        //
        // 摘要:
        //     /// 商户名称 ///
        public string ShopName { get; set; }

        //
        // 摘要:
        //     /// 商铺和楼层多对多关系列表 ///
        public List<ShopFloor> ShopFloorList { get; set; }


    }

    //
    // 摘要:
    //     /// 商户楼层 ///
    public class ShopFloor
    {
        //
        // 摘要:
        //     /// 铺位号 ///
        public string DoorNo;
        //
        // 摘要:
        //     /// 楼层系统id ///
        public int FloorID;
        //
        // 摘要:
        //     /// 所在楼层 ///
        public string FloorName;
        //
        // 摘要:
        //     /// 室内定位坐标X ///
        public double InnerLocationX;
        //
        // 摘要:
        //     /// 室内定位坐标Y ///
        public double InnerLocationY;
        //
        // 摘要:
        //     /// 平面图中区域ID ///
        public string MapAreaID;

    }

}
