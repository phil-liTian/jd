using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.WftPay.WeiXin.Request
{
    public class RequestBase:ModelBase
    {
        /// <summary>
        /// 接口类型
        /// </summary>
        [HttpParam("service")]
        public string Service { get; set; }
        /// <summary>
        /// 商户号，由平台分配
        /// </summary>
        [HttpParam("mch_id")]
        public string MchId { get; set; }

        public RequestBase(WftWxAccount account,string service)
        {
            MchId = account.MchId;
            Service = service;
            PayKey = account.PayKey;
        }
    }
}
