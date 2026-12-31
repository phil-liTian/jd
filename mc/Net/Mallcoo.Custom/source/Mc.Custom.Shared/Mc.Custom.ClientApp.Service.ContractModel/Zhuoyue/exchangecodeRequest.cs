using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Zhuoyue
{
    public class exchangecodeRequest: BaseRequest
    {
        /// <summary>
        /// 兑换码库 id
        /// </summary>
        public string VoucherID { get; set; }
        /// <summary>
        /// 兑换码
        /// </summary>
        public string VoucherCode { get; set; }
        /// <summary>
        /// 设备 ID
        /// </summary>
        public string TID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string ReceiptNo { get; set; }
        /// <summary>
        /// 出货状态 0=等待出货 1=出货成功 -1=出货失败 2=等待取货 3=无库存 等待取货
        /// </summary>
        public int ShipmentsStatus { get; set; }
    }
}
