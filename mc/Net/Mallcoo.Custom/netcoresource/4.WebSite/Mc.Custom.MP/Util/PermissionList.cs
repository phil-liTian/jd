namespace Mc.Custom.MP.WebSite.Util
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        /// <summary>
        /// 物品租借猫管家页面
        /// </summary>
        Lease,
        #region 物品租借
        /// <summary>
        /// 物品租借全局配置
        /// </summary>
        LeaseConfigEdit,
        /// <summary>
        /// 租借物品 列表
        /// </summary>
        LeaseItemList,
        /// <summary>
        /// 租借物品 编辑
        /// </summary>
        LeaseItemEdit,
        /// <summary>
        /// 租借物品 删除
        /// </summary>
        //LeaseItemDelete,
        /// <summary>
        /// 租借订单 列表
        /// </summary>
        LeaseOrderList,
        /// <summary>
        /// 租借订单 操作
        /// </summary>
        LeaseOrderEdit,
        /// <summary>
        /// 租借 猫管家接口
        /// </summary>
        LeaseOrderOA,
        #endregion
    }
}