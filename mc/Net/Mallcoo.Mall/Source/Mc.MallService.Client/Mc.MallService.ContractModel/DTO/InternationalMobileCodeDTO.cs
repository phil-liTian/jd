using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 国际手机号信息
    /// </summary>
    [DataContract]
    public class InternationalMobileCodeDTO
    {
        /// <summary>
        /// 记录唯一ID
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }

        /// <summary>
        /// 名称(国家或地区)
        /// </summary>
        [DataMember(Name = "name")]
        public string Name { get; set; }

        /// <summary>
        /// 英文名称
        /// </summary>
        [DataMember(Name = "enName")]
        public string ENName { get; set; }

        /// <summary>
        /// 称缩写(国际域名缩写)
        /// </summary>
        [DataMember(Name = "abbreviationName")]
        public string AbbreviationName { get; set; }

        /// <summary>
        ///电话代码
        /// </summary>
        [DataMember(Name = "code")]
        public string Code { get; set; }

        /// <summary>
        /// 时差
        /// </summary>
        [DataMember(Name = "timeDifference")]
        public string TimeDifference { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [DataMember(Name = "order")]
        public string Order { get; set; }
    }
}
