using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.FundOversea
{

    /// <summary>
    /// 获取临时出境单返回参数
    /// </summary>
    public class GetTempFundOverseaResponse
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long MchId { get; set; }
        /// <summary>
        /// 商户名
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 申请出境合计金额
        /// </summary>
        public long TotalAmount { get; set; }
        /// <summary>
        /// 总数量
        /// </summary>
        public int TotalCount { get; set; }

        ///经营主体名称		 
        /// </summary>
        public string BusinessName { get; set; }

        /// 收款人识别号		 
        /// </summary>
        public string PayeeId { get; set; }

        /// <summary>
        /// 境外收款币种，2：美元（USD）3：港币（HKD），4：欧元（EUR），5:英镑（GBP）6:加元（CAD）,7:澳元（AUD）,8:新加坡元（SGD）,9:日元（JPY）
        /// </summary>
        public CurrencyType ForeignCurrencyType { get; set; }
        /// <summary>
        /// 境外收款币种
        /// </summary>
        public string ForeignCurrency { get; set; }
        /// <summary>
        ///说明
        /// </summary>
        public List<string> Remarks { get; set; }
    }
}
