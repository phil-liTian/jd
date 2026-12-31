using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class UpdateStatusRequest : BaseIDRequest
    {
        /// <summary>
        /// 状态
        /// </summary>
        public GiftStatus? Status { get; set; }
    }
}
