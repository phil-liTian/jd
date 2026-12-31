using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel.Shop
{
    /// <summary>
    /// 商户进件信息管理入参
    /// </summary>
    public class ShopQualifyRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }
        
        /// <summary>
        /// 企业信息
        /// </summary>
        public CompanyInfoModel CompanyInfomation { get; set; }

        /// <summary>
        /// 提现银行信息
        /// </summary>
        public ShopBankInfoModel BankInformation { get; set; }

        #region 操作信息

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }

        #endregion
    }

    #region 企业信息
    /// <summary>
    /// 企业信息
    /// </summary>
    public class CompanyInfoModel
    {
        /// <summary>
        /// 主体类型
        /// </summary>
        public int OrganizationType { get; set; }

        #region 营业执照登记信息

        /// <summary>
        /// 证件注册号business_license_number
        /// </summary>
        public string BusinessLicenseNumber { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 经营者/法定代表人姓名
        /// </summary>
        public string LegalPerson { get; set; }
        /// <summary>
        /// 注册地址
        /// </summary>
        public string CompanyAddress { get; set; }
        /// <summary>
        /// 营业期限类型
        /// </summary>
        public int BusinessTimeType { get; set; }
        /// <summary>
        /// 证件期有效开始时间
        /// </summary>
        public DateTime BusinessBeginTime { get; set; }

        /// <summary>
        /// 证件期有效结束时间
        /// </summary>
        public DateTime BusinessEndTime { get; set; }
        /// <summary>
        /// 证件扫描件【微信MediaID】
        /// </summary>
        public string BusinessLicenseCopy { get; set; }

        /// <summary>
        /// 营业执照登记图片【本地地址】
        /// </summary>
        public string BusinessLicensePicture { get; set; }

        #endregion

        #region  组织机构代码证信息
        /// <summary>
        /// 组织机构代码
        /// </summary>
        public string OrganizatioNumber { get; set; }
        /// <summary>
        /// 组织机构代码有效期限类型
        /// </summary>
        public int OrganizationTimeType { get; set; }
        /// <summary>
        /// 组织机构代码有效开始时间
        /// </summary>
        public DateTime OrganizationBeginTime { get; set; }
        /// <summary>
        /// 组织机构代码有效结束时间
        /// </summary>
        public DateTime OrganizationEndTime { get; set; }
        /// <summary>
        /// 组织机构代码证照片[微信MediaID]
        /// </summary>
        public string OrganizationCopy { get; set; }
        /// <summary>
        /// 组织机构代码证照片地址【本地地址】
        /// </summary>
        public string OrganizationPicture { get; set; }

        #endregion

        #region 经营者/法人信息

        /// <summary>
        /// 经营者/法人证件类型
        /// </summary>
        public int IDDocType { get; set; }
        /// <summary>
        /// 身份证姓名
        /// </summary>
        public string IDCardName { get; set; }
        /// <summary>
        /// 身份证号码
        /// </summary>
        public string IDCardNumber { get; set; }
        /// <summary>
        /// 身份证有效期限类型
        /// </summary>
        public int IDCardTimeType { get; set; }
        /// <summary>
        /// 身份证有效开始时间
        /// </summary>
        public DateTime IDCardBeginTime { get; set; }
        /// <summary>
        /// 身份证有效结束时间
        /// </summary>
        public DateTime IDCardEndTime { get; set; }
        /// <summary>
        /// 身份证人像面照片
        /// </summary>
        public string IDCardCopy { get; set; }
        /// <summary>
        /// 身份证人像面照片地址
        /// </summary>
        public string IDCardPicture { get; set; }
        /// <summary>
        /// 身份证国徽面照片
        /// </summary>
        public string IDCardNational { get; set; }
        /// <summary>
        /// 身份证人像面照片地址
        /// </summary>
        public string IDCardNationalPicture { get; set; }

        #region 经营者/法人证件类型 非身份证时
        /// <summary>
        /// 证件姓名
        /// </summary>
        public string IDDocName { get; set; }
        /// <summary>
        /// 证件号码	
        /// </summary>
        public string IDDocNumber { get; set; }
        /// <summary>
        /// 证件结束日期类型
        /// </summary>
        public int DocPeriodType { get; set; }
        /// <summary>
        /// 证件结束日期		
        /// </summary>
        public DateTime DocPeriodEnd { get; set; }
        /// <summary>
        /// 证件照片		
        /// </summary>
        public string IDDocCopy { get; set; }
        /// <summary>
        /// 证件照片本地地址		
        /// </summary>
        public string IDDocCopyPicture { get; set; }

        #endregion

        #endregion
    }
    #endregion

    #region 银行信息
    /// <summary>
    /// 提现银行信息
    /// </summary>
    public class ShopBankInfoModel
    {
        /// <summary>
        /// 账户类型	 
        /// </summary>
        public int BankAccountType { get; set; }
        /// <summary>
        /// 开户银行		 
        /// </summary>
        public int AccountBank { get; set; }
        /// <summary>
        /// 开户名称		 
        /// </summary>
        public string AccountName { get; set; }
        /// <summary>
        /// 开户银行省市编码【开户地址】		 
        /// </summary>
        public string BankAddressCode { get; set; }
        /// <summary>
        /// 开户银行联行号【银行账号】
        /// </summary>
        public string BankBranchId { get; set; }

        #region 如果账户类型选择了其他银行 则展示如下信息
        /// <summary>
        /// 开户银行全称 （含支行)	bank_name	 
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 开户银行类型(非17家直连银行)
        /// </summary>
        public int BankInfoType { get; set; }
        /// <summary>
        /// 银行帐号	account_number	 
        /// </summary>
        public string AccountNumber { get; set; }
        #endregion
    }
    #endregion
}
