using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.CatCoupon.Entity
{
    [BsonIgnoreExtraElements]
    public class CatMenu : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 菜单显示名称
        /// </summary>
        public string MenuShowName { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// Url
        /// </summary>
        public string MenuUrl { get; set; }

        /// <summary>
        /// 权限站点
        /// </summary>
        public string PermissionSite  { get; set; }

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

        //public MenuType MenuType { get; set; }

        public CmsUserType CmsUserType { get; set; }

        public SystemType SystemType { get; set; }

        public MenuType MenuType { get; set; }

        public string LastUpdator { get; set; }

        public int Weight { get; set; }

        public bool IsH5Channel { get; set; }

        public bool IsMiniAppChannel { get; set; }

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

        public bool IsDelete { get; set; }

        public string Desc { get; set; }

        /// <summary>
        /// 销控系统产品编号
        /// </summary>
        public string PmsProductId { get; set; }

        /// <summary>
        /// 小程序参数
        /// </summary>
        public MiniParams MiniParams { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CatMenu()
        {
            var nowTime = DateTime.Now;
            CreateTime = nowTime;
            UpdateTime = nowTime;
        }
    }

    /// <summary>
    /// 小程序参数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MiniParams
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