using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Base
{
    public class BasePageRequest : BaseMallIDRequest
    {
        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 每页记录数
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 组合排序
        /// </summary>
        public List<Sort> Sorts { get; set; }

        #region 排序字段
        /// <summary>
        /// 排序字段
        /// </summary>
        public string SortBy { get; set; }
        /// <summary>
        /// 排序方式
        /// </summary>
        public string SortDirection { get; set; }
        #endregion
    }

    public class Sort
    {
        /// <summary>
        /// 字段
        /// </summary>
        public string Field { get; set; } = "";
        /// <summary>
        /// 类型
        /// 1:升序
        /// 2.降序
        /// </summary>
        public int Type { get; set; }
    }
}
