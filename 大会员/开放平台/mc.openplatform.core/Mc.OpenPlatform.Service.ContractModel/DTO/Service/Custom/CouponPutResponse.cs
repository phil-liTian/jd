using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.Custom
{
    public class CouponPutResponse
    {
        public List<PutInEntity> PutInEntites;
    }

    public class PutInEntity {
        /// <summary>
        /// 开放平台新增券投放信息ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutInID { get; set; }

        /// <summary>
        /// 1新增投放券 2删除投放券
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 操作数量
        /// </summary>
        public int OperationCount { get; set; }
    }
}
