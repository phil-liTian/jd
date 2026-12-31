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
    public class CCBMinQueryRequest : ICCBWxMinRequestData
    {
        /// <summary>
        /// 商户代码
        /// </summary>
        [HttpParam("MERCHANTID")]
        [JsonProperty("MERCHANTID")]
        public string MERCHANTID { get; set; }
        /// <summary>
        /// 分行代码
        /// </summary>
        [HttpParam("BRANCHID")]
        [JsonProperty("BRANCHID")]
        public string BRANCHID { get; set; }
        /// <summary>
        /// 商户柜台代码
        /// </summary>
        [HttpParam("POSID")]
        [JsonProperty("POSID")]
        public string POSID { get; set; }

        /// <summary>
        /// 订单号，最长 30 位
        /// </summary>
        [HttpParam("ORDERID")]
        [JsonProperty("ORDERID")]
        public string ORDERID { get; set; }

        /// <summary>
        /// 定单日期,查询定单的日期，格式为 YYYYMMDD
        /// </summary>
        [HttpParam("ORDERDATE")]
        [JsonProperty("ORDERDATE")]
        public string ORDERDATE { get; set; }
        /// <summary>
        /// 定单开始时间
        /// </summary>
        [HttpParam("BEGORDERTIME")]
        [JsonProperty("BEGORDERTIME")]
        public string BEGORDERTIME { get; set; }
        /// <summary>
        /// 定单截止时间 
        /// </summary>
        [HttpParam("ENDORDERTIME")]
        [JsonProperty("ENDORDERTIME")]
        public string ENDORDERTIME { get; set; }
        /// <summary>
        /// 付款金额
        /// </summary>
        [HttpParam("PAYMENT")]
        [JsonProperty("PAYMENT")]
        public decimal PAYMENT { get; set; }
        /// <summary>
        /// 查询密码 
        /// </summary>
        [HttpParam("QUPWD")]
        [JsonProperty("QUPWD")]
        public string QUPWD { get; set; }
        /// <summary>
        /// 流水类型 
        /// </summary>
        [HttpParam("TYPE")]
        [JsonProperty("TYPE")]
        public string TYPE { get; set; }
        /// <summary>
        /// 交易码 
        /// </summary>
        [HttpParam("TXCODE")]
        [JsonProperty("TXCODE")]
        public string TXCODE { get; set; }
        /// <summary>
        /// 流水状态 
        /// </summary>
        [HttpParam("KIND")]
        [JsonProperty("KIND")]
        public string KIND { get; set; }
        /// <summary>
        /// 交易状态 
        /// </summary>
        [HttpParam("STATUS")]
        [JsonProperty("STATUS")]
        public string STATUS { get; set; }
        /// <summary>
        /// 查询方式 
        /// </summary>
        [HttpParam("SEL_TYPE")]
        [JsonProperty("SEL_TYPE")]
        public string SEL_TYPE { get; set; }
        /// <summary>
        ///页码 
        /// </summary>
        [HttpParam("PAGE")]
        [JsonProperty("PAGE")]
        public string PAGE { get; set; }
        /// <summary>
        ///操作员
        /// </summary>
        [HttpParam("OPERATOR")]
        [JsonProperty("OPERATOR")]
        public string OPERATOR { get; set; }

        /// <summary>
        /// 预留字段 
        /// </summary>
        [HttpParam("CHANNEL")]
        [JsonProperty("CHANNEL")]
        public string CHANNEL { get; set; }
        /// <summary>
        /// 校验信息 
        /// </summary>
        [HttpParam("MAC")]
        [JsonProperty("MAC")]
        public string MAC { get; set; }



        public void AssembleData<TOrder>(CCBWxPayAccount account, TOrder _order)
        {
            var now = System.DateTime.Now;
            PaymentOrder order = _order as PaymentOrder;
            MERCHANTID = account.MerChantId;
            BRANCHID = account.BankChId;
            POSID = account.PosID;
            ORDERID = order.Id;
            QUPWD = account.QUPwd;
            TYPE = "0";
            TXCODE = "410408";
            KIND = "0";
            STATUS = "1";
            SEL_TYPE = "3";
            PAGE = "1";
            OPERATOR = account.UserId;
            ORDERDATE = "";
            BEGORDERTIME = "";
            ENDORDERTIME = "";
        }
    }
}
