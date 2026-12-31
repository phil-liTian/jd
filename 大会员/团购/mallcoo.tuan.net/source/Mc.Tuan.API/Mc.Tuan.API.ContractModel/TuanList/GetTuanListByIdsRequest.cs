using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanList
{
    public class GetTuanListByIdsRequest
    {
        /// <summary>
        /// 需要查询的TuanID集合【必填】
        /// </summary>
        public List<long> TuanIDList { get; set; }


        /// <summary>
        /// 对展示进行过滤
        /// </summary>
        public bool? ShowLimit { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status? Status { get; set; }
        /// <summary>
        /// 上下架状态
        /// </summary>
        public ShelfStatusType? ShelfStatusType { get; set; }
        /// <summary>
        /// 是否不展示
        /// </summary>
        public bool? IsNotShow { get; set; }
    }
}
