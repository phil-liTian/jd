using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model
{
    /// <summary>
    /// 分页查询返回
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BasePageModel<T>
    {
        /// <summary>
        /// 总记录条数
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 分页最后一条记录ID
        /// </summary>
        public long PageID { get; set; }
        /// <summary>
        /// 返回数据列表
        /// </summary>
        public T DataList { get; set; }
    }
}
