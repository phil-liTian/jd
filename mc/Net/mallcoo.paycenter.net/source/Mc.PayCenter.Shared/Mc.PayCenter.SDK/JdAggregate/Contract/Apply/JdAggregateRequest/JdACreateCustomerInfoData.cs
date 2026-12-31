using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 京东聚合支付新增商户请求体
    /// </summary>
    public class JdACreateCustomerInfoData
    {
        /// <summary>
        /// 代理商编号
        /// </summary>
        [HttpParam("agentNum")]
        [JsonProperty("agentNum")]
        public string AgentNum { get; set; }
        /// <summary>
        /// 商户全称
        /// </summary>
        [HttpParam("fullName")]
        [JsonProperty("fullName")]
        public string FullName { get; set; }
        /// <summary>
        /// 商户简称
        /// </summary>
        [HttpParam("shortName")]
        [JsonProperty("shortName")]
        public string ShortName { get; set; }
        /// <summary>
        /// 商户所属行业
        /// </summary>
        [HttpParam("industry")]
        [JsonProperty("industry")]
        public string Industry { get; set; }

        /// <summary>
        /// 商户所属省市
        /// </summary>
        [HttpParam("province")]
        [JsonProperty("province")]
        public string Province { get; set; }
        /// <summary>
        /// 商户所属城市
        /// </summary>
        [HttpParam("city")]
        [JsonProperty("city")]
        public string City { get; set; }

        /// <summary>
        /// 商户所属地区
        /// </summary>
        [HttpParam("district")]
        [JsonProperty("district")]
        public string District { get; set; }
        /// <summary>
        /// 电子邮箱
        /// </summary>
        [HttpParam("email")]
        [JsonProperty("email")]
        public string Email { get; set; }


        /// <summary>
        /// 商户联系人
        /// </summary>
        [HttpParam("linkMan")]
        [JsonProperty("linkMan")]
        public string LinkMan { get; set; }

        /// <summary>
        /// 商户联系电话
        /// </summary>
        [HttpParam("linkPhone")]
        [JsonProperty("linkPhone")]
        public string LinkPhone { get; set; }
        /// <summary>
        /// 商户类型
        /// </summary>
        [HttpParam("customerType")]
        [JsonProperty("customerType")]
        public string CustomerType { get; set; }

        /// <summary>
        /// 证件类型
        /// </summary>
        [HttpParam("certificateType")]
        [JsonProperty("certificateType")]
        public string CertificateType { get; set; }
        /// <summary>
        /// 证件编号
        /// </summary>
        [HttpParam("certificateCode")]
        [JsonProperty("certificateCode")]
        public string CertificateCode { get; set; }


        /// <summary>
        /// 证件姓名
        /// </summary>
        [HttpParam("certificateName")]
        [JsonProperty("certificateName")]
        public string CertificateName { get; set; }
        /// <summary>
        /// 组织结构代码
        /// </summary>
        [HttpParam("organizationCode")]
        [JsonProperty("organizationCode")]
        public string OrganizationCode { get; set; }

        /// <summary>
        /// 开户许可证
        /// </summary>
        [HttpParam("accountOpenLicense")]
        [JsonProperty("accountOpenLicense")]
        public string AccountOpenLicense { get; set; }
        /// <summary>
        /// 法人证件开始日期
        /// </summary>
        [HttpParam("certificateStartDate")]
        [JsonProperty("certificateStartDate")]
        public string CertificateStartDate { get; set; }

        /// <summary>
        /// 法人证件结束日期
        /// </summary>
        [HttpParam("certificateEndDate")]
        [JsonProperty("certificateEndDate")]
        public string CertificateEndDate { get; set; }
        /// <summary>
        /// 联系人手机号
        /// </summary>
        [HttpParam("contactPhoneNum")]
        [JsonProperty("contactPhoneNum")]
        public string ContactPhoneNum { get; set; }

        /// <summary>
        /// 联系人证件编号
        /// </summary>
        [HttpParam("linkManId")]
        [JsonProperty("linkManId")]
        public string LinkManId { get; set; }
        /// <summary>
        /// 营业执照注册地址
        /// </summary>
        [HttpParam("postalAddress")]
        [JsonProperty("postalAddress")]
        public string PostalAddress { get; set; }


        /// <summary>
        /// 特殊证书类型
        /// </summary>
        [HttpParam("certType")]
        [JsonProperty("certType")]
        public string CertType { get; set; }

        /// <summary>
        /// 证书编号
        /// </summary>
        [HttpParam("certNum")]
        [JsonProperty("certNum")]
        public string CertNum { get; set; }

        /// <summary>
        /// 经营范围
        /// </summary>
        [JsonProperty("businessScope")]
        public string BusinessScope { get; set; }

        /// <summary>
        /// 项目编号(白条入网必传)
        /// </summary>
        [JsonProperty("itemNo")]
        public string ItemNo { get; set; }

        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="info"></param>
        /// <param name="account"></param>
        public JdACreateCustomerInfoData(JdaShopApplyMentsInfo info, Entity.Apply.JdaApplyAccount account)
        {
            AgentNum = account.AgentNum;
            FullName = info.MerchantName;
            ShortName = info.ShortName;
            Industry = info.Industry;
            Province = info.Province;
            City = info.City;
            District = info.District;
            Email = info.Email;
            LinkMan = info.LinkMan;

            LinkPhone = info.LinkPhone;
            CustomerType = System.Enum.GetName(typeof(JdACustomerType), info.CustomerType);
            CertificateType = System.Enum.GetName(typeof(JdACertificateType), info.CertificateType);
            CertificateCode = info.CertificateCode;
            CertificateName = info.CertificateName;

            OrganizationCode = info.OrganizationCode;
            AccountOpenLicense = info.BankAccountCertType == BankAccountCertType.BasicDepositAccount?info.BasicDepositAccountNum: info.AccountOpenLicense;
            CertificateStartDate = info.CertificateStartDate == DateTime.MinValue ? "" : info.CertificateStartDate.ToString("yyyy-MM-dd");
            CertificateEndDate = info.CertificateEndDate == DateTime.MinValue ? "" : info.CertificateEndDate.ToString("yyyy-MM-dd");
            ContactPhoneNum = info.ContactPhoneNum;
            LinkManId = info.LinkManId;
            PostalAddress = info.PostalAddress;
            CertType = info.CertType!= JdASpecialCertType.None? System.Enum.GetName(typeof(JdASpecialCertType), info.CertType):"";
            CertNum = info.CertNum;
            BusinessScope = info.BusinessScope;

            ItemNo = "6001";
        }
    }
}
