using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Entity.CRM
{
    /// <summary>
    /// 商户实体类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Shop : IAutoIncr<long>
    {
        /// <summary>
     ///自增主键
     /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }
        /// <summary>
        /// 子集团名称
        /// </summary>
        public string SubGroupName { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        #region 通用字段
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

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
        #endregion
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
        /// 所属品牌
        /// </summary>
        public long BrandID { get; set; }
        /// <summary>
        /// 所属品牌
        /// </summary>
        public string BrandName { get; set; }
        /// <summary>
        /// Logo
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        ///商户、品牌宣传图片(头图)
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        ///商户电话列表
        /// </summary>
        public List<TelPhone> TelphoneList { get; set; }
        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 排序字段、权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        public Shop()
        {
            ShopMode = ShopMode.RealityShop;
            ShopType = ShopType.Noraml;
        }
    }

    [BsonIgnoreExtraElements]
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
