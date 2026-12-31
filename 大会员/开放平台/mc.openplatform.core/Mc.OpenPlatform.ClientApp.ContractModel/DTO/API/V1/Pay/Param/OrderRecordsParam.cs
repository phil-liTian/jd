using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2017/11/9 15:56:03
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Param
{
    public class OrderRecordsParam
    {
       
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderID { get; set; }
        /// <summary>
        /// 订单生成起始时间
        /// </summary>
        public DateTime? SearchStartTime { get; set; }
        /// <summary>
        /// 订单生成结束时间
        /// </summary>
        public DateTime? SearchEndTime { get; set; }
        /// <summary>
        /// 支付起始时间
        /// </summary>
        public DateTime? PayStartTime { get; set; }
        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime ? PayEndTime { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayMethod { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string DevShopID { get; set; }
        /// <summary>
        /// 交易类型1.银行卡 2.现金 3.扫码支付（收款码）4.扫码支付（扫一扫）
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 终端号（POS机号）
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public int Status { get; set; }
       
        /// <summary>
        /// 最小ID
        /// </summary>
        public string MinID { get; set; }
        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

    }
}
