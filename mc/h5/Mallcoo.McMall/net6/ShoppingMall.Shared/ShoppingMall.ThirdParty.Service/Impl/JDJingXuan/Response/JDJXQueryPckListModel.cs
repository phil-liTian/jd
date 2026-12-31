using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response
{
    /// <summary>
    /// 权益包信息查询接口
    /// </summary>
    public class JDJXQueryPckListModel
    {
        /// <summary>
        /// 页数
        /// </summary>
        public int pageNum { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int pageSize { get; set; }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int total { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int pages { get; set; }


    }
}
