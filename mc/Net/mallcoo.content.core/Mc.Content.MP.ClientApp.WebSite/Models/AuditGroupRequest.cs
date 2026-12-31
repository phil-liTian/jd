namespace Mc.Content.MP.ClientApp.WebSite.Models
{
    /// <summary>
    /// 审核分组查询
    /// </summary>
    public class AuditGroupRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        public string KeyWords { get; set; } = "";
        /// <summary>
        /// js方法
        /// </summary>
        public string JsFunc { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    public class SalesAuditGroupEditRequest
    {
        /// <summary>
        /// 组别ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 组别名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 商户列表
        /// </summary>
        public List<long> ShopIdList { get; set; }
        /// <summary>
        /// 审核人员
        /// </summary>
        public List<long> CmsUserIdList { get; set; }
    }

    public class SalesAuditGroupDelRequest
    {
        /// <summary>
        /// 组别ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

}
