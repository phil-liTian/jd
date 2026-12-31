using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 商户实体类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Shop : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 补充名称(门店名称)(别名)
        /// </summary>
        public string SecondaryName { get; set; }

        /// <summary>
        /// 快速查询号
        /// </summary>
        public string SearchNum { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 商家编号
        /// </summary>
        public string ShopCode { get; set; }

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
        /// 商户类型
        /// </summary>
        public ShopType ShopType { get; set; }
        /// <summary>
        /// 商户模式
        /// </summary>
        public ShopMode ShopMode { get; set; }

        /// <summary>
        /// 商户租赁方式
        /// </summary>
        public ShopLeaseType ShopLeaseType { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        ///商户、品牌宣传图片(头图)
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        ///商户电话（建议弃用，改用TelphoneList）
        /// </summary>
        [Obsolete]
        public string Telphone { get; set; }

        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }
        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 人均消费
        /// </summary>
        public double PerCost { get; set; }

        /// <summary>
        /// 营业状态
        /// </summary>
        public OperatingStatus OpStatus { get; set; }

        /// <summary>
        /// 营业时间
        /// </summary>
        public string BusinessHours { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public int BlockID { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        public string BlockName { get; set; }

        /// <summary>
        /// 商铺和楼层多对多关系列表
        /// </summary>
        public List<ShopFloor> ShopFloorList { get; set; }

        #region 搜索排序字段 后期迁移

        /// <summary>
        /// 排序字段、权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 点赞总数
        /// </summary>
        public int PraiseSum { get; set; }

        /// <summary>
        /// 评论数
        /// </summary>
        public long CommentCount { get; set; }

        /// <summary>
        /// 是否有优惠
        /// </summary>
        public bool HasPromotion { get; set; }

        /// <summary>
        /// 是否有团购
        /// </summary>
        public bool HasGroupon { get; set; }

        /// <summary>
        /// 是否有活动
        /// </summary>
        public bool HasActivity { get; set; }
        #endregion

        /// <summary>
        /// 角标
        /// </summary>
        public string Corner { get; set; }
        /// <summary>
        /// 角标底色
        /// </summary>
        public string ConerColor { get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        public List<string> TagList { get; set; }

        /// <summary>
        /// 室内定位坐标（主入口）
        /// </summary>
        public InnerLoc InnerLocation { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 面积
        /// </summary>
        public double Area { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 商户位置
        /// </summary>
        public Location Location { get; set; }

        /// <summary>
        /// 卡优惠结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PromotionEndTime { get; set; }
        /// <summary>
        /// 卡优惠内容
        /// </summary>
        public string PromotionInfo { get; set; }

        /// <summary>
        /// 商户状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 下架状态(true下架，false未下架)
        /// </summary>
        public bool ShelfOff { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 是否有点菜
        /// </summary>
        public bool HasOrderDishes { get; set; }
        /// <summary>
        /// 关联ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 主数据系统商家id
        /// </summary>
        public string MainID { get; set; }
        /// <summary>
        /// 是否有积分换礼
        /// </summary>
        public Boolean HasGift { get; set; }

        /// <summary>
        /// 是否后台显示
        /// </summary>
        public bool IsShowMP { get; set; }


        public Shop()
        {
            ShopMode = Enum.ShopMode.RealityShop;
            ShopType = ShopType.Noraml;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            TagList = new List<string>();

            HasPromotion = false;
            HasGroupon = false;
            HasActivity = false;
            Area = 0;
            IsShowMP = true;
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
    public class Location {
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
}
