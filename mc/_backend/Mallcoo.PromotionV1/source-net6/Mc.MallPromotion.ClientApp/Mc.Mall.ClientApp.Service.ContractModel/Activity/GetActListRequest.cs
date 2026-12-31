using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 查询活动列表
    /// </summary>
    public class GetActListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }
        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 开始日期【必填】
        /// </summary>
        public DateTime? StartDate { get; set; }
        /// <summary>
        /// 结束日期【必填】
        /// </summary>
        public DateTime? EndDate { get; set; }
        /// <summary>
        /// 关键字查询
        /// </summary>
        public string KeyQuery { get; set; }
        /// <summary>
        /// 排序【1、创建时间倒序；2、创建时间正序；3、权重排序；】
        /// </summary>
        public int OrderField { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
