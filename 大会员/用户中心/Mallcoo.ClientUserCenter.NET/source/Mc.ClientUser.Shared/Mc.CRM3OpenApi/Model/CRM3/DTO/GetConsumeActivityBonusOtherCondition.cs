using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    public class GetConsumeActivityBonusOtherConditionRequest : BaseRequest
    {
        /// <summary>
        /// 交易金额
        /// </summary>
        public double amount { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long projectId { get; set; }
        /// <summary>
        /// 第三方商户编号
        /// </summary>
        public string shopCode { get; set; }
        /// <summary>
        ///  商户ID
        /// </summary>
        public long shopId { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime tradeTime { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
    }
    public class GetConsumeActivityBonusOtherConditionResponse
    {
        public int externalSystemType { get; set; }
        public List<string> externalTag { get; set; }
    }

}
