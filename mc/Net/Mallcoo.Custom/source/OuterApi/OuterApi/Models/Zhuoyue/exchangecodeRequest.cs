using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.Zhuoyue
{
    public class exchangecodeRequest<T> : RequestModel
    {
        public string appid { get; set; }
        public string method { get; set; }
        public string biz_content { get; set; }
        public string version { get; set; }
        public long timestamp { get; set; }
        public string sign_type { get; set; }
        public string sign { get; set; }
        public T content
        {
            get
            {
                return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(biz_content);
            }
        }
    }
    public class exchangeModel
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