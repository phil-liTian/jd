using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{

    public class CreateMallApplyMentOrderResponse : ResponseModel<CreateMallApplyMentOrderModel>
    {

    }

    public class CreateMallApplyMentOrderModel
    {
        /// <summary>
        /// 进件单号
        /// </summary>
        public string ApplyMentOrderId { get; set; }

        /// <summary>
        /// 渠道返还订单ID
        /// </summary>
        public string ChannelOrderId { get; set; }

        /// <summary>
        /// 是否申请成功
        /// </summary>
        public bool IsApplySuccess { get; set; }
    }
}