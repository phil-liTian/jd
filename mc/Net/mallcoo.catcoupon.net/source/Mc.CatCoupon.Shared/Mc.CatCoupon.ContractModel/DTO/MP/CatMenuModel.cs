using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.ContractModel.DTO.MP
{
    /// <summary>
    /// 猫管菜单
    /// </summary>
    public class CatMenuModel
    { 
        public long ID { get; set; }

        /// <summary>
        /// 菜单显示名称
        /// </summary>
        public string MenuShowName { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        public string IconSrc { get; set; }

        /// <summary>
        /// Url
        /// </summary>
        public string MenuUrl { get; set; }

        /// <summary>
        /// 权限站点
        /// </summary>
        public string PermissionSite { get; set; }

        /// <summary>
        /// 权限名称
        /// </summary>
        public string PermissionName { get; set; }

        /// <summary>
        /// 服务市场Id
        /// </summary>
        public string ServiceMarketId { get; set; }

        /// <summary>
        /// 菜单分组Id
        /// </summary>
        public long MenuGroupId { get; set; }

        public int MenuType { get; set; }

        public string MenuTypeName { get; set; }

        public int CmsUserType { get; set; }

        public string CmsUserTypeName { get; set; }

        public int SystemType { get; set; }

        public string SystemTypeName { get; set; }

        public string LastUpdator { get; set; }

        public string GroupName { get; set; }

        public string Desc { get; set; }

        public string MenuChannel { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public int Weight { get; set; }

        public bool IsH5Channel { get; set; }

        public bool IsMiniAppChannel { get; set; }

        /// <summary>
        /// 销控系统产品编号
        /// </summary>
        public string PmsProductId { get; set; }

        /// <summary>
        /// 小程序参数
        /// </summary>
        public MiniParamsModel MiniParams { get; set; }

    }


    /// <summary>
    /// 小程序参数实体
    /// </summary>
    public class MiniParamsModel
    {
        /// <summary>
        /// 小程序appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 小程序跳转Path
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 扩展字段
        /// </summary>
        public string ExtraData { get; set; }
    }

}
