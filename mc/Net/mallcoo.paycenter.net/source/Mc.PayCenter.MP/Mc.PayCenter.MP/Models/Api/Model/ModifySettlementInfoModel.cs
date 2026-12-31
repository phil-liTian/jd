using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{


    public class ModifySettlementInfoResponse : ResponseModel<ModifySettlementInfoModel>
    {

    }
    public class ModifySettlementInfoModel
    {
        /// <summary>
        /// 审核详情
        /// </summary>
        public string AuditDetai { get; set; }

        /// <summary>
        /// 是否申请成功
        /// </summary>
        public bool IsApplySuccess { get; set; }
    }
}