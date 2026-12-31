using Mc.CatCoupon.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 菜单列表
    /// </summary>
    public class MenuListModel
    {
        /// <summary>
        /// 菜单列表
        /// </summary>
        public List<MenuModel> MenuList { get; set; }

        /// <summary>
        /// 菜单组列表
        /// </summary>
        public List<MenuGroupModel> MenuGroupList { get; set; }
    }
    
    /// <summary>
    /// 菜单列表返回值
    /// </summary>
    public class MenuModel
    {
       
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 菜单显示名称
        /// </summary>
        public string MenuShowName { get; set; }

        /// <summary>
        /// 菜单跳转地址
        /// </summary>
        public string MenuUrl { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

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
        /// 用户身份类型
        /// </summary>
        public CmsUserType CmsUserType { get; set; }

        /// <summary>
        /// 系统类型
        /// </summary>
        public SystemType SystemType { get; set; }

        /// <summary>
        ///  菜单分组ID
        /// </summary>
        public long MenuGroupId { get; set; }

        /// <summary>
        /// 菜单权重
        /// </summary>
        public int Weight { get; set; }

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



    /// <summary>
    /// 菜单分组
    /// </summary>
    public class MenuGroupModel
    {
        /// <summary>
        /// 菜单分支ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 分组名称
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 分组权重
        /// </summary>
        public int Weight { get; set; }
    }
}
