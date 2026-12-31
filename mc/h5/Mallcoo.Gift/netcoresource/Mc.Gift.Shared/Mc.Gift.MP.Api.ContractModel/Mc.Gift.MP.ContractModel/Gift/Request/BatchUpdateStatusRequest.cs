using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public  class BatchUpdateStatusRequest : BaseMallIDRequest
    {
        /// <summary>
        ///礼品
        /// </summary>
        public List<BatchUpdateStatusGiftInfo> Gifts { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public GiftStatus? Status { get; set; }
    }

    public class BatchUpdateStatusGiftInfo
    {
        public long ID { get; set; }

        public string Name { get; set; }
    }
}
