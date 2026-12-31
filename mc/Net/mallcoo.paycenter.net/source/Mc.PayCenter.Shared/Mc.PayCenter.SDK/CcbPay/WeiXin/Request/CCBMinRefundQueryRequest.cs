using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CcbPay
{
    public class CCBMinRefundQueryRequest : ICCBWxMinRequestData
    {
        /// <summary>
        /// 请求序列码
        /// </summary>
        [JsonProperty("REQUEST_SN")]
        public string REQUEST_SN { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [JsonProperty("CUST_ID")]
        public string CUST_ID { get; set; }
        /// <summary>
        /// 操作员号
        /// </summary>
        [JsonProperty("USER_ID")]
        public string USER_ID { get; set; }
        /// <summary>
        /// 交易密码
        /// </summary>
        [JsonProperty("PASSWORD")]
        public string PASSWORD { get; set; }
        /// <summary>
        /// TX_CODE
        /// </summary>
        [JsonProperty("TX_CODE")]
        public string TX_CODE { get; set; }

        /// <summary>
        /// 语言
        /// </summary>
        [JsonProperty("LANGUAGE")]
        public string LANGUAGE { get; set; }



        /// <summary>
        /// 起始日期 
        /// </summary>
        [JsonProperty("START")]
        public string START { get; set; }
        /// <summary>
        ///开始小时 
        /// </summary>
        [JsonProperty("STARTHOUR")]
        public string STARTHOUR { get; set; }
        /// <summary>
        ///开始分钟
        /// </summary>
        [JsonProperty("STARTMIN")]
        public string STARTMIN { get; set; }


        /// <summary>
        /// 截止日期 
        /// </summary>
        [JsonProperty("END")]
        public string END { get; set; }
        /// <summary>
        ///结束小时 
        /// </summary>
        [JsonProperty("ENDHOUR")]
        public string ENDHOUR { get; set; }
        /// <summary>
        ///结束分钟
        /// </summary>
        [JsonProperty("ENDMIN")]
        public string ENDMIN { get; set; }

        /// <summary>
        /// 流水类型 ,0:未结流水,1:已结流水
        /// </summary>
        [JsonProperty("KIND")]
        public string KIND { get; set; }

        /// <summary>
        /// 订单号，最长 30 位
        /// </summary>
        [JsonProperty("ORDER")]
        public string ORDER { get; set; }

        /// <summary>
        /// 结算帐号 
        /// </summary>
        [JsonProperty("ACCOUNT")]
        public string ACCOUNT { get; set; }
        /// <summary>
        ///金额 
        /// </summary>
        [JsonProperty("MONEY")]
        public string MONEY { get; set; }
        /// <summary>
        ///排序,1:交易日期,2:订单号
        /// </summary>
        [JsonProperty("NORDERBY")]
        public string NORDERBY { get; set; }


        /// <summary>
        /// 当前页次 
        /// </summary>
        [JsonProperty("PAGE")]
        public string PAGE { get; set; }

        /// <summary>
        /// 柜台号 
        /// </summary>
        [JsonProperty("POS_CODE")]
        public string POS_CODE { get; set; }
        /// <summary>
        ///流水状态 ,0:交易失败,1:交易成功,2:待银行确认(针对未结流水查询);3:全部
        /// </summary>
        [JsonProperty("STATUS")]
        public string STATUS { get; set; }
        /// <summary>
        ///子商户号
        /// </summary>
        [JsonProperty("Mrch_No")]
        public string Mrch_No { get; set; }


        public void AssembleData<TOrder>(CCBWxPayAccount account, TOrder _order)
        {
            var now = System.DateTime.Now;
            RefundOrder order = _order as RefundOrder;
            LANGUAGE = "CN";
            TX_CODE = "5W1003";
            REQUEST_SN = order.Id.Substring(order.Id.Length - 16);
            ORDER = order.PayOrderId;
            PASSWORD = account.PayPwd;
            USER_ID = account.UserId;
            CUST_ID = account.MerChantId;
            MONEY = order.RefundAmount.ToString();
            POS_CODE = account.PosID;
            PAGE = "1";
            STATUS = "1";
            NORDERBY = "2";
            KIND = "0";
        }
    }



    /// <summary>
    /// 
    /// </summary>

    public class CCBWxMinRefundQueryInfo
    {
        /// <summary>
        /// 起始日期 
        /// </summary>
        [JsonProperty("START")]
        public string START { get; set; }
        /// <summary>
        ///开始小时 
        /// </summary>
        [JsonProperty("STARTHOUR")]
        public string STARTHOUR { get; set; }
        /// <summary>
        ///开始分钟
        /// </summary>
        [JsonProperty("STARTMIN")]
        public string STARTMIN { get; set; }


        /// <summary>
        /// 截止日期 
        /// </summary>
        [JsonProperty("END")]
        public string END { get; set; }
        /// <summary>
        ///结束小时 
        /// </summary>
        [JsonProperty("ENDHOUR")]
        public string ENDHOUR { get; set; }
        /// <summary>
        ///结束分钟
        /// </summary>
        [JsonProperty("ENDMIN")]
        public string ENDMIN { get; set; }

        /// <summary>
        /// 流水类型 
        /// </summary>
        [JsonProperty("KIND")]
        public string KIND { get; set; }

        /// <summary>
        /// 订单号，最长 30 位
        /// </summary>
        [JsonProperty("ORDER")]
        public string ORDER { get; set; }

        /// <summary>
        /// 结算帐号 
        /// </summary>
        [JsonProperty("ACCOUNT")]
        public string ACCOUNT { get; set; }
        /// <summary>
        ///金额 
        /// </summary>
        [JsonProperty("MONEY")]
        public string MONEY { get; set; }
        /// <summary>
        ///排序
        /// </summary>
        [JsonProperty("NORDERBY")]
        public string NORDERBY { get; set; }


        /// <summary>
        /// 当前页次 
        /// </summary>
        [JsonProperty("PAGE")]
        public string PAGE { get; set; }

        /// <summary>
        /// 柜台号 
        /// </summary>
        [JsonProperty("POS_CODE")]
        public string POS_CODE { get; set; }
        /// <summary>
        ///流水状态 
        /// </summary>
        [JsonProperty("STATUS")]
        public string STATUS { get; set; }
        /// <summary>
        ///子商户号
        /// </summary>
        [JsonProperty("Mrch_No")]
        public string Mrch_No { get; set; }

    }
}
