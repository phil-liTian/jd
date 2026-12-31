using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 基础分页返回
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BasePageModel<T> : BaseModel
    {
        /// <summary>
        /// 数据总数
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 查询结果
        /// </summary>
        public List<T> DataList { get; set; }
    }
}
