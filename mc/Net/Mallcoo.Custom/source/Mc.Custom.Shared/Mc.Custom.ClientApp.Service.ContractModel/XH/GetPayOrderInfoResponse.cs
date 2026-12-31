using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XH
{
    public class GetPayOrderInfoResponse : ResponseModel<PayOrderInfoModel>
    {

    }

    public class GetPayOrderInfoModelResponse
    {
        public int bizCode { get; set; }
        public string msg { get; set; }
        public PayOrderInfoModel data { get; set; }
    }

    public class PayOrderCardConsumeResponse
    {
        public int bizCode { get; set; }
        public string msg { get; set; }
        public bool? data { get; set; }
    }


    public class PayOrderInfoModel
    {

        //
        // 摘要:
        //     支付单ID
        public string PayOrderId { get; set; }

        //
        // 摘要:
        //     订单号
        public string OrderNo { get; set; }

        //
        // 摘要:
        //     金额
        public decimal Amount { get; set; }

        //
        // 摘要:
        //     支付状态
        public int State { get; set; }

        //
        // 摘要:
        //     订单类型
        public string OrderType { get; set; }

        //
        // 摘要:
        //     订单标题
        public string OrderTitle { get; set; }

        //
        // 摘要:
        //     第三方支付单号
        public string TransactionId { get; set; }

        //
        // 摘要:
        //     支付渠道
        public string PayChannel { get; set; }


        //
        // 摘要:
        //     过期时间秒数
        public int ExpireSeconds { get; set; }

        //
        // 摘要:
        //     支付时间
        public DateTime PaymentTime { get; set; }

        //
        // 摘要:
        //     支付成功后跳转的页面
        public string ReturnUrl { get; set; }

        //
        // 摘要:
        //     订单所属用户ID
        public long UserId { get; set; }

        //
        // 摘要:
        //     系统时间
        public DateTime ServiceTime { get; set; }

        //
        // 摘要:
        //     过期时间
        public DateTime ExpireTime { get; set; }

        //
        // 摘要:
        //     卡信息列表
        public List<CardExtInfoModel> CardExtInfo { get; set; }

        //
        // 摘要:
        //     总金额
        public string TotalAmount { get; set; }

    }
}
