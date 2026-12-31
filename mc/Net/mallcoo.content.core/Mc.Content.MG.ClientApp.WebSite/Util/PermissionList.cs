namespace Mc.Content.MG.ClientApp.WebSite.Util
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        /// <summary>
        /// 猫管家入口
        /// </summary>


        MGSalesDataMain,


         /// <summary>
         /// 销售数据审核
         /// </summary>
        SalesDataApprove,
        /// <summary>
        /// 月销售数据列表
        /// </summary>
        SalesDataMonthlyList,
        /// <summary>
        /// 日销售数据列表
        /// </summary>
        SalesDataDailyList,
        /// <summary>
        /// 销售数据列表
        /// </summary>
        SalesDataList,
        /// <summary>
        /// 日销售数据编辑
        /// </summary>
        SalesDataDailyEdit,
        /// <summary>
        /// 销售数据删除
        /// </summary>
        SalesDataDel,

        SalesTest,

        #region 客户经理

        /// <summary>
        /// 客户经理首页
        /// </summary>
        CMManagerIndex,

        /// <summary>
        /// 新增服务记录
        /// </summary>
        AddCMService,

        /// <summary>
        /// 服务记录列表
        /// </summary>
        CMServiceList,

        /// <summary>
        /// 编辑服务记录
        /// </summary>
        EditCMService,

        /// <summary>
        /// 服务记录详情
        /// </summary>
        CMServiceDetial,

        /// <summary>
        /// 添加服务事项
        /// </summary>
        AddServiceItem,

        /// <summary>
        /// 编辑服务事项
        /// </summary>
        EditServiceItem,

        /// <summary>
        /// 客户列表
        /// </summary>
        CMCustomerList,

        /// <summary>
        /// 客户详情
        /// </summary>
        CMCustomerDetial,

        /// <summary>
        /// 留言列表
        /// </summary>
        CMMessageList,



        #endregion


    }
}