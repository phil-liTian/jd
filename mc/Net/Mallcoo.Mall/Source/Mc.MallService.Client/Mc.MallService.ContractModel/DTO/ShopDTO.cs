using Mc.MallService.Code;
using Mc.MallService.ContractModel.Pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 商家信息
    /// </summary>
    [DataContract]
    public class ShopDTO
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 补充名称(门店名称)(别名)
        /// </summary>
        [DataMember(Name = "secondaryName")]
        public string SecondaryName { get; set; }

        /// <summary>
        /// 快速查询号
        /// </summary>
        [DataMember(Name = "searchNum")]
        public string SearchNum { get; set; }

        /// <summary>
        /// ShopCode(Crm)
        /// </summary>
        [DataMember(Name = "shopCode")]
        public string ShopCode { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallId { get; set; }

        /// <summary>
        /// 拼音
        /// </summary>
        [DataMember(Name = "pinYin")]
        public string PinYin { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        [DataMember(Name = "commercialTypeId")]
        public int CommercialTypeId { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>
        [DataMember(Name = "commercialTypeName")]
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 业态ID 二级
        /// </summary>
        [DataMember(Name = "subCommercialTypeId")]
        public int SubCommercialTypeId { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        [DataMember(Name = "subCommercialTypeName")]
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 商户类型：1普通,2餐饮,3影院,4KTV,5冰场
        /// </summary>
        [DataMember(Name = "shopType")]
        public ShopType ShopType { get; set; }

        /// <summary>
        /// 商户模式：实体商户|1，虚拟商户|2
        /// </summary>
        [DataMember(Name = "shopMode")]
        public ShopMode ShopMode { get; set; }

        /// <summary>
        /// 商户模式：实体商户|1，虚拟商户|2
        /// </summary>
        [DataMember(Name = "shopLeaseType")]
        public ShopLeaseType ShopLeaseType { get; set; }

        /// <summary>
        /// 所在城市
        /// </summary>
        [DataMember(Name = "city")]
        public string City { get; set; }

        /// <summary>
        /// Logo
        /// </summary>
        [DataMember(Name = "logo")]
        public string Logo { get; set; }

        /// <summary>
        /// 商户、品牌宣传图片(头图)
        /// </summary>
        [DataMember(Name = "Photo")]
        public string photo { get; set; }

        /// <summary>
        /// 商家电话列表
        /// </summary>
        [DataMember(Name = "TelphoneList")]

        public List<TelPhone> telphoneList { get; set; }
        /// <summary>
        /// 电话
        /// </summary>
        [DataMember(Name = "phone")]
        public string Phone { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        [DataMember(Name = "desc")]
        public string Desc { get; set; }

        /// <summary>
        /// 人均
        /// </summary>
        [DataMember(Name = "perCost")]
        public double PerCost { get; set; }

        /// <summary>
        /// 营业状态：营业中|1，停止营业|2，装修中|3,即将开业|4
        /// </summary>
        [DataMember(Name = "opStatus")]
        public int OpStatus { get; set; }

        /// <summary>
        /// 营业时间
        /// </summary>
        [DataMember(Name = "businessHours")]

        public string BusinessHours { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        [DataMember(Name = "blockId")]
        public long BlockId { get; set; }

        /// <summary>
        /// 街区名称
        /// </summary>
        [DataMember(Name = "blockName")]
        public string BlockName { get; set; }

        /// <summary>
        /// 楼层ID
        /// </summary>
        [DataMember(Name = "floorId")]
        public long FloorId { get; set; }

        /// <summary>
        /// 楼层名称
        /// </summary>
        [DataMember(Name = "floorName")]
        public string FloorName { get; set; }

        /// <summary>
        /// 商铺和楼层多对多关系列表
        /// </summary>
        [DataMember(Name = "shopFloorList")]
        public List<ShopFloor> ShopFloorList { get; set; }

        /// <summary>
        /// 排序字段、权重
        /// </summary>
        [DataMember(Name = "rank")]
        public int Rank { get; set; }

        /// <summary>
        /// 点赞总数
        /// </summary>
        [DataMember(Name = "praiseSum")]

        public int PraiseSum { get; set; }

        /// <summary>
        /// 点赞总数
        /// </summary>
        [DataMember(Name = "commentCount")]

        public int CommentCount { get; set; }

        /// <summary>
        /// 是否有优惠
        /// </summary>
        [DataMember(Name = "hasPromotion")]
        public bool? HasPromotion { get; set; }

        /// <summary>
        /// 是否有活动
        /// </summary>
        [DataMember(Name = "hasActivity")]
        public bool? HasActivity { get; set; }

        /// <summary>
        /// 是否有团购
        /// </summary>
        [DataMember(Name = "hasGroupon")]
        public bool? HasGroupon { get; set; }

        /// <summary>
        /// 优惠名称
        /// </summary>
        [DataMember(Name = "promotionName")]
        public string PromotionName { get; set; }

        /// <summary>
        /// 角标
        /// </summary>
        [DataMember(Name = "corner")]
        public string Corner { get; set; }

        /// <summary>
        /// 角标底色
        /// </summary>
        [DataMember(Name = "conerColor")]
        public string ConerColor { get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        [DataMember(Name = "tagList")]
        public List<string> TagList { get; set; }

        /// <summary>
        /// 室内定位坐标（主入口）
        /// </summary>
        [DataMember(Name = "innerLocation")]
        public InnerLoc InnerLocation { get; set; }

        /// <summary>
        /// 商户位置
        /// </summary>
        [DataMember(Name = "innerLocation")]
        public Loc Location { get; set; }


        /// <summary>
        /// 业态颜色值
        /// </summary>
        [DataMember(Name = "categoryColor")]
        public string CategoryColor { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        [DataMember(Name = "doorNo")]
        public string DoorNo { get; set; }

        /// <summary>
        /// 营业面积
        /// </summary>
        [DataMember(Name = "area")]
        public string Area { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [DataMember(Name = "address")]
        public string Address { get; set; }

        /// <summary>
        /// 卡优惠结束时间
        /// </summary>
        [DataMember(Name = "promotionEndTime")]
        public DateTime? PromotionEndTime { get; set; }

        /// <summary>
        /// 卡优惠内容
        /// </summary>
        [DataMember(Name = "promotionInfo")]
        public string PromotionInfo { get; set; }

        /// <summary>
        /// 删除|-1,冻结|0,正常|1
        /// </summary>
        [DataMember(Name = "status")]
        public Status Status { get; set; }

        /// <summary>
        /// 是否下架
        /// </summary>
        [DataMember(Name = "shelfOff")]
        public bool ShelfOff { get; set; }

        /// <summary>
        /// 是否有点菜
        /// </summary>
        [DataMember(Name = "hasOrderDishes")]
        public bool HasOrderDishes { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        [DataMember(Name = "refId")]
        public string RefID { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [DataMember(Name = "updateTime")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 是否积分商户
        /// </summary>
        [DataMember(Name = "isBonusShop")]
        public bool IsBonusShop { get; set; }

        /// <summary>
        /// 主数据系统商家id
        /// </summary>
        [DataMember(Name = "mainId")]
        public string MainId { get; set; }

    }
}
