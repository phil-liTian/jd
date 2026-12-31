using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Model
{
    /// <summary>
    /// 消费记录
    /// </summary>
    public class ConsumeRecordResponseModel
    {
        /// <summary>
        /// 消费记录集合
        /// </summary>
        public List<ConsumeRecordModel> ConsumeRecordList { get; set; }

        /// <summary>
        /// 总数
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 分页ID
        /// </summary>
        public long PagingID { get; set; }

    }
}
