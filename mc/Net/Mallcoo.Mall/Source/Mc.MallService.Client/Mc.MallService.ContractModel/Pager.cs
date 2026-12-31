using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel
{
    /// <summary>
    /// 分页结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [DataContract]
    public class Pager<T>
    {
        /// <summary>
        /// 页索引
        /// </summary>
        [DataMember(Name = "pageIndex")]
        public long PageIndex { get; set; }
        /// <summary>
        /// 页大小
        /// </summary>
        [DataMember(Name = "pageSize")]
        public long PageSize { get; set; }
        /// <summary>
        /// 数据总行数
        /// </summary>
        [DataMember(Name = "totalCount")]
        public long TotalCount { get; set; }
        /// <summary>
        /// 数据结果
        /// </summary>
        [DataMember(Name = "data")]
        public List<T> Data { get; set; }
    }
}
