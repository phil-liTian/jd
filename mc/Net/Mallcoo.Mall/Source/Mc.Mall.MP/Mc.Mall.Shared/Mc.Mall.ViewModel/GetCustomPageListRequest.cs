using Mc.Mall.Enum.PageBuild;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ViewModel
{
    /// <summary>
    /// 获取列表入参
    /// </summary>
    public class GetCustomPageListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 查询类型【4、自定义；5、电商首页；6、付费会员；】
        /// </summary>
        public PageType PageType { get; set; } =  PageType.Custom;

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据多少
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    public class GetCustomPageResponse
    {
        /// <summary>
        /// 总数
        /// </summary>
        public long TotalCount { get; set; } = 0;
        /// <summary>
        /// 数据
        /// </summary>
        public List<GetCustomPageItem> Items { get; set; }
    }
    /// <summary>
    /// 获取列表返回
    /// </summary>
    public class GetCustomPageItem
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 自定义ID
        /// </summary>
        public long DraftPgaeID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// 最后操作人
        /// </summary>
        public string OperateName { get; set; }
        /// <summary>
        /// 最后操作时间
        /// </summary>
        public string OperateTime { get; set; }

    }
}
