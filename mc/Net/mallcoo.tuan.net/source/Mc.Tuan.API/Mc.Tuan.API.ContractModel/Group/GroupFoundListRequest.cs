using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Group
{

    public class GroupFoundListRequest : RequestModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 团购编号
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 查询的拼单数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 构造参数
        /// </summary>
        public GroupFoundListRequest()
        {
            Count = 10;
        }
    }
}
