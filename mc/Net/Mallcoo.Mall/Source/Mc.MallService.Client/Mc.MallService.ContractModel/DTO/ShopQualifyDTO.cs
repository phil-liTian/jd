using Mc.MallService.ContractModel.Pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 商家资质信息
    /// </summary>
    [DataContract]
    public class ShopQualifyDTO
    {
        /// <summary>
        /// 主体类型
        /// </summary>
        [DataMember(Name = "organizationType")]
        public int OrganizationType { get; set; }

        #region 营业执照登记信息

        /// <summary>
        /// 证件注册号
        /// </summary>
        [DataMember(Name = "businessLicenseNumber")]
        public string BusinessLicenseNumber { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        [DataMember(Name = "merchantName")]
        public string MerchantName { get; set; }
        /// <summary>
        /// 经营者/法定代表人姓名
        /// </summary>
        [DataMember(Name = "legalPerson")]
        public string LegalPerson { get; set; }
        /// <summary>
        /// 注册地址
        /// </summary>
        [DataMember(Name = "companyAddress")]
        public string CompanyAddress { get; set; }
        /// <summary>
        /// 营业期限类型
        /// </summary>
        [DataMember(Name = "businessTimeType")]
        public int BusinessTimeType { get; set; }
        /// <summary>
        /// 证件期有效开始时间
        /// </summary>
        [DataMember(Name = "businessBeginTime")]
        public DateTime BusinessBeginTime { get; set; }

        /// <summary>
        /// 证件期有效结束时间
        /// </summary>
        [DataMember(Name = "businessEndTime")]
        public DateTime BusinessEndTime { get; set; }
        /// <summary>
        /// 证件扫描件【微信MediaID】
        /// </summary>
        [DataMember(Name = "businessLicenseCopy")]
        public string BusinessLicenseCopy { get; set; }

        /// <summary>
        /// 营业执照登记图片【本地地址】
        /// </summary>
        [DataMember(Name = "businessLicensePicture")]
        public string BusinessLicensePicture { get; set; }

        #endregion

        #region  组织机构代码证信息
        /// <summary>
        /// 组织机构代码
        /// </summary>
        [DataMember(Name = "organizatioNumber")]
        public string OrganizatioNumber { get; set; }
        /// <summary>
        /// 组织机构代码有效期限类型
        /// </summary>
        [DataMember(Name = "organizationTimeType")]
        public int OrganizationTimeType { get; set; }
        /// <summary>
        /// 组织机构代码有效开始时间
        /// </summary>
        [DataMember(Name = "organizationBeginTime")]
        public DateTime OrganizationBeginTime { get; set; }
        /// <summary>
        /// 组织机构代码有效结束时间
        /// </summary>
        [DataMember(Name = "organizationEndTime")]
        public DateTime OrganizationEndTime { get; set; }
        /// <summary>
        /// 组织机构代码证照片[微信MediaID]
        /// </summary>
        [DataMember(Name = "organizationCopy")]
        public string OrganizationCopy { get; set; }
        /// <summary>
        /// 组织机构代码证照片地址【本地地址】
        /// </summary>
        [DataMember(Name = "organizationPicture")]
        public string OrganizationPicture { get; set; }

        #endregion

        #region 经营者/法人信息

        /// <summary>
        /// 经营者/法人证件类型
        /// </summary>
        [DataMember(Name = "idDocType")]
        public int IDDocType { get; set; }
        /// <summary>
        /// 身份证姓名
        /// </summary>
        [DataMember(Name = "idCardName")]
        public string IDCardName { get; set; }
        /// <summary>
        /// 身份证号码
        /// </summary>
        [DataMember(Name = "idCardNumber")]
        public string IDCardNumber { get; set; }
        /// <summary>
        /// 身份证有效期限类型
        /// </summary>
        [DataMember(Name = "idCardTimeType")]
        public int IDCardTimeType { get; set; }
        /// <summary>
        /// 身份证有效开始时间
        /// </summary>
        [DataMember(Name = "idCardBeginTime")]
        public DateTime IDCardBeginTime { get; set; }
        /// <summary>
        /// 身份证有效结束时间
        /// </summary>
        [DataMember(Name = "idCardEndTime")]
        public DateTime IDCardEndTime { get; set; }
        /// <summary>
        /// 身份证人像面照片
        /// </summary>
        [DataMember(Name = "idCardCopy")]
        public string IDCardCopy { get; set; }
        /// <summary>
        /// 身份证人像面照片地址
        /// </summary>
        [DataMember(Name = "idCardPicture")]
        public string IDCardPicture { get; set; }
        /// <summary>
        /// 身份证国徽面照片
        /// </summary>
        [DataMember(Name = "idCardNational")]
        public string IDCardNational { get; set; }
        /// <summary>
        /// 身份证人像面照片地址
        /// </summary>
        [DataMember(Name = "idCardNationalPicture")]
        public string IDCardNationalPicture { get; set; }

        #region 经营者/法人证件类型 非身份证时
        /// <summary>
        /// 证件姓名
        /// </summary>
        [DataMember(Name = "idDocName")]
        public string IDDocName { get; set; }
        /// <summary>
        /// 证件号码	
        /// </summary>
        [DataMember(Name = "idDocNumber")]
        public string IDDocNumber { get; set; }
        /// <summary>
        /// 证件结束日期类型
        /// </summary>
        [DataMember(Name = "docPeriodType")]
        public int DocPeriodType { get; set; }
        /// <summary>
        /// 证件结束日期		
        /// </summary>
        [DataMember(Name = "docPeriodEnd")]
        public DateTime DocPeriodEnd { get; set; }
        /// <summary>
        /// 证件照片		
        /// </summary>
        [DataMember(Name = "idDocCopy")]
        public string IDDocCopy { get; set; }
        /// <summary>
        /// 证件照片本地地址		
        /// </summary>
        [DataMember(Name = "idDocCopyPicture")]
        public string IDDocCopyPicture { get; set; }

        #endregion

        #endregion
    }
}
