using Mc.PayCenter.Entity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 完成报单申请请求体
    /// </summary>
    public class JdACompleteApplyMentData
    {
        /// <summary>
        /// 商户编号
        /// </summary>
        [JsonProperty("customerNum")]
        public string CustomerNum { get; set; }
        /// <summary>
        /// 营业执照编号
        /// </summary>
        [JsonProperty("licenseId")]
        public string LicenseId { get; set; }
        /// <summary>
        /// 营业执照起始日期
        /// </summary>
        [JsonProperty("licenseStartTime")]
        public string licenseStartTime { get; set; }
        /// <summary>
        /// 营业执照结束日期
        /// </summary>
        [JsonProperty("licenseEndTime")]
        public string LicenseEndTime { get; set; }

        /// <summary>
        /// 入网回调通知
        /// </summary>
        [JsonProperty("callbackUrl")]
        public string CallbackUrl { get; set; }

        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="info"></param>
        public JdACompleteApplyMentData(JdaShopApplyMentsInfo info)
        {
            CustomerNum = info.CustomerNum;
            LicenseId = info.BusinessLicenseNumber;
            licenseStartTime = info.BusinessBeginTime == DateTime.MinValue ? "" : info.BusinessBeginTime.ToString("yyyy-MM-dd");
            LicenseEndTime = info.BusinessEndTime == DateTime.MinValue ? "" : info.BusinessEndTime.ToString("yyyy-MM-dd");
        }
    }
}
