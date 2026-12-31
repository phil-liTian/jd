using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{
    public class GetGoodsLimitActivityListRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 营销活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 是否分页
        /// </summary>
        public bool paging { get; set; }

        /// <summary>
        /// pageIndex
        /// </summary>
        public int? pageIndex { get; set; }
        /// <summary>
        /// pageSize
        /// </summary>
        public int? pageSize { get; set; }


        /// <summary>
        /// 构造参数
        /// </summary>
        public GetGoodsLimitActivityListRequest()
        {
            pageIndex = 1;
            pageSize = 10;
            paging = true;//默认分页
        }
    }
}
