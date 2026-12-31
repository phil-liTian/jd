using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 江苏银行请求基数
    /// </summary>
    public class JsbPayRequestBase
    {
        /// <summary>
        /// 报文发送日期--YYYYMMDD
        /// </summary>
        [HttpParam("createDate")]
        [JsonProperty("createDate")]
        public string CreateDate { get; set; }
        /// <summary>
        /// 报文发送时间，HHMMSS
        /// </summary>
        [HttpParam("createTime")]
        [JsonProperty("createTime")]
        public string CreateTime { get; set; }

        /// <summary>
        /// 发送方业务日期   YYYYMMDD
        /// </summary>
        [HttpParam("bizDate")]
        [JsonProperty("bizDate")]
        public string bizDate { get; set; }
        /// <summary>
        /// 报文标志号
        /// </summary>
        [HttpParam("msgID")]
        [JsonProperty("msgID")]
        public string msgID { get; set; }

        /// <summary>
        /// 服务代码  空即可
        /// </summary>
        [HttpParam("svrCode")]
        [JsonProperty("svrCode")]
        public string svrCode { get; set; }
        /// <summary>
        /// 合作商ID
        /// </summary>
        [HttpParam("partnerId")]
        [JsonProperty("partnerId")]
        public string partnerId { get; set; }

        /// <summary>
        /// 发起渠道
        /// </summary>
        [HttpParam("channelNo")]
        [JsonProperty("channelNo")]
        public string channelNo { get; set; }

        /// <summary>
        /// 公私钥对编号
        /// </summary>
        [HttpParam("publicKeyCode")]
        [JsonProperty("publicKeyCode")]
        public string publicKeyCode { get; set; }
        /// <summary>
        /// 预留字段1
        /// </summary>
        [HttpParam("field1")]
        [JsonProperty("field1")]
        public string field1 { get; set; }

        /// <summary>
        /// 预留字段2
        /// </summary>
        [HttpParam("field2")]
        [JsonProperty("field2")]
        public string field2 { get; set; }
        /// <summary>
        /// 预留字段3
        /// </summary>
        [HttpParam("field3")]
        [JsonProperty("field3")]
        public string field3 { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        [HttpParam("version")]
        [JsonProperty("version")]
        public string version { get; set; }


        /// <summary>
        /// 字符集
        /// </summary>
        [HttpParam("charset")]
        [JsonProperty("charset")]
        public string charset { get; set; }
        /// <summary>
        /// 签名串
        /// </summary>
        [HttpParam("sign",false)]
        [JsonProperty("sign")]
        public string sign { get; set; }

        /// <summary>
        /// 签名类型   目前只支持RSA
        /// </summary>
        [HttpParam("signType", false)]
        [JsonProperty("signType")]
        public string signType { get; set; }

        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="account"></param>
        public JsbPayRequestBase(JsbPayAccount account)
        {
            CreateDate = DateTime.Now.ToString("yyyyMMdd");
            CreateTime = DateTime.Now.ToString("HHmmss");
            bizDate= DateTime.Now.ToString("yyyyMMdd");
            msgID= Guid.NewGuid().ToString("n");
            svrCode = "";
            partnerId = account.MerUuId;
            channelNo = "m";
            publicKeyCode = "00";
            version = "v1.0.0";
            charset = "UTF-8";
            signType = "RSA";
            field1 = "";
            field2 = "";
            field3 = "";
        }
    }
}
