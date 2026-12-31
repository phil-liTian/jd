using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{


    public class MallShopApplyMnetInfoResponse : ResponseModel<MallShopApplyMnetInfoModel>
    {

    }




    public class MallShopApplyMnetInfoModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户简称 
        /// </summary>
        public string ShopShortName { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 账户Id
        /// </summary>
        public long AccountId { get; set; }

        #region 店铺信息

        /// <summary>
        /// 店铺名称	 
        /// </summary>
        public string StoreName { get; set; }
        /// <summary>
        /// 店铺链接		 
        /// </summary>
        public string StoreUrl { get; set; }
        #endregion

        /// <summary>
        /// 进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }

        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyMentChannel ApplyMentChannel { get; set; }

        #region 企业信息

        /// <summary>
        /// 主体类型
        /// </summary>
        public OrganizationType OrganizationType { get; set; }

        #endregion


        #region 营业执照登记信息

        /// <summary>
        /// 主体证件类型
        /// </summary>
        public OrganizationCertType OrgCertType { get; set; }
        /// <summary>
        /// 证件扫描件
        /// </summary>
        public string BusinessLicenseCopy { get; set; }

        /// <summary>
        /// 营业执照登记图片
        /// </summary>
        public string BusinessLicensePicture { get; set; }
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
        public ValidTimeType BusinessTimeType { get; set; }
        /// <summary>
        /// 证件期有效开始时间
        /// </summary>
        public string BusinessBeginTime { get; set; }

        /// <summary>
        /// 证件期有效结束时间
        /// </summary>
        public string BusinessEndTime { get; set; }


        #endregion


        #region  组织机构代码证信息
        /// <summary>
        /// 组织机构代码证照片
        /// </summary>
        public string OrganizationCopy { get; set; }

        /// <summary>
        /// 组织机构代码证照片地址
        /// </summary>
        public string OrganizationPicture { get; set; }
        /// <summary>
        /// 组织机构代码
        /// </summary>
        public string OrganizatioNumber { get; set; }
        /// <summary>
        /// 组织机构代码有效期限类型
        /// </summary>
        public ValidTimeType OrganizationTimeType { get; set; }
        /// <summary>
        /// 组织机构代码有效开始时间
        /// </summary>
        public string OrganizationBeginTime { get; set; }

        /// <summary>
        /// 组织机构代码有效结束时间
        /// </summary>
        public string OrganizationEndTime { get; set; }
        #endregion

        /// <summary>
        /// 经营者/法人证件类型
        /// </summary>
        public IdentificationType IDDocType { get; set; }

        #region V2新增

        /// <summary>
        /// 登记证书类型
        /// </summary>
        public BusinessCertType BusinessCertType { get; set; }

        /// <summary>
        /// 证件持有人类型  1.主体类型为政府机关/事业单位时选传：
        /// </summary>
        public ContactType IdHolderType { get; set; }

        #endregion



        #region  经营者/法人身份证信息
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
        public ValidTimeType IDCardTimeType { get; set; }
        /// <summary>
        /// 身份证有效开始时间
        /// </summary>
        public string IDCardBeginTime { get; set; }

        /// <summary>
        /// 身份证有效结束时间
        /// </summary>
        public string IDCardEndTime { get; set; }


        #region V2新增

        /// <summary>
        /// 经营者/法人身份证证件信息---身份证居住地址
        /// </summary>
        public string IdCardAddress { get; set; }

        #endregion

        #endregion

        #region   经营者/法人其他类型证件信息
        /// <summary>
        /// 证件姓名
        /// </summary>
        public string IDDocName { get; set; }
        /// <summary>
        /// 证件号码	
        /// </summary>
        public string IDDocNumber { get; set; }
        /// <summary>
        /// 证件照片		
        /// </summary>
        public string IDDocCopy { get; set; }

        /// <summary>
        /// 证件照片本地地址		
        /// </summary>
        public string IDDocCopyPicture { get; set; }
        /// <summary>
        /// 证件结束日期		
        /// </summary>
        public string DocPeriodEnd { get; set; }
        /// <summary>
        /// 证件结束日期类型
        /// </summary>
        public ValidTimeType DocPeriodType { get; set; }

        #region V2新增

        /// <summary>
        /// 经营者/法人其他类型证件信息---身份证居住地址
        /// </summary>
        public string IdDocAddress { get; set; }
        /// <summary>
        /// 经营者/法人其他类型证件信息---证件反面照片		
        /// </summary>
        public string IDDocCopyBack { get; set; }

        /// <summary>
        /// 经营者/法人其他类型证件信息---证件反面照片	本地地址
        /// </summary>
        public string IDDocCopyBackPicture { get; set; }

        /// <summary>
        /// 经营者/法人其他类型证件信息---证件有效期开始时间		
        /// </summary>
        public string DocPeriodBegin { get; set; }

        #endregion


        #endregion

        #region  结算信息
        /// <summary>
        /// 账户类型	 
        /// </summary>
        public BankAccountType BankAccountType { get; set; }
        /// <summary>
        /// 开户银行		 
        /// </summary>
        public BankType AccountBank { get; set; }
        /// <summary>
        /// 开户名称		 
        /// </summary>
        public string AccountName { get; set; }
        /// <summary>
        /// 开户银行省市编码		 
        /// </summary>
        public string BankAddressCode { get; set; }
        /// <summary>
        /// 开户银行联行号		 
        /// </summary>
        public string BankBranchId { get; set; }
        /// <summary>
        /// 开户银行全称 （含支行)	bank_name	 
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 开户银行类型(非17家直连银行)
        /// </summary>
        public BankInfoType BankInfoType { get; set; }
        /// <summary>
        /// 银行帐号	account_number	 
        /// </summary>
        public string AccountNumber { get; set; }

        #endregion

        #region  超级管理员信息
        /// <summary>
        /// 超级管理员类型	 
        /// </summary>
        public ContactType ContactType { get; set; }
        /// <summary>
        /// 超级管理员姓名		 
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 超级管理员身份证件号码		 
        /// </summary>
        public string ContactIdCardNumber { get; set; }
        /// <summary>
        /// 超级管理员手机	 
        /// </summary>
        public string MobilePhone { get; set; }
        /// <summary>
        /// 超级管理员邮箱		 
        /// </summary>
        public string ContactEmail { get; set; }



        /// <summary>
        /// 超级管理员证件类型
        /// </summary>
        public IdentificationType ContactIdDocType { get; set; }

        /// <summary>
        /// 超级管理员证件正面照片		
        /// </summary>
        public string ContactIdDocCopy { get; set; }


        /// <summary>
        /// 超级管理员证件正面照片	本地地址
        /// </summary>
        public string ContactIdDocCopyPicture { get; set; }

        /// <summary>
        /// 超级管理员证件反面照片		
        /// </summary>
        public string ContactIdDocCopyBack { get; set; }

        /// <summary>
        /// 超级管理员证件反面照片本地地址
        /// </summary>
        public string ContactIdDocCopyBackPicture { get; set; }

        /// <summary>
        /// 超级管理员证件有效期开始时间		
        /// </summary>
        public string ContactIdDocPeriodBegin { get; set; }

        /// <summary>
        /// 超级管理员证件有效期结束时间		
        /// </summary>
        public string ContactIdDocPeriodEnd { get; set; }

        /// <summary>
        /// 超级管理员业务办理授权函	
        /// </summary>
        public string ContactAuthLetter { get; set; }
        /// <summary>
        /// 身份证人像面本地照片地址
        /// </summary>
        public string ContactAuthLetterPicture { get; set; }

        /// <summary>
        /// 超级管理员证件有效期日期类型
        /// </summary>
        public ValidTimeType ContactIdTimeType { get; set; }
        #endregion

        /// <summary>
        /// 微信商户状态
        /// </summary>
        public MerchantState WxMerchantState { get; set; }
        /// <summary>
        /// 特殊资质	 
        /// </summary>
        public List<MultiplePictureInfo> Qualifications { get; set; }
        /// <summary>
        /// 补充材料	 
        /// </summary>
        public List<MultiplePictureInfo> BusinessAdditionPics { get; set; }
        /// <summary>
        /// 补充说明	 
        /// </summary>
        public string BusinessAdditionDesc { get; set; }
        /// <summary>
        /// 原因说明
        /// </summary>
        public string ResonDesc { get; set; }
        /// <summary>
        /// 审核详情
        /// </summary>
        public List<ApplyMentOrderAuditDetail> AuditDetail { get; set; }

        /// <summary>
        /// 修改结算信息状态
        /// </summary>
        public ModifySettlementStatus? SettleMentStatus { get; set; }
        /// <summary>
        /// 结算信息说明
        /// </summary>
        public string SettleMentDesc { get; set; }
        /// <summary>
        /// 进件主体信息列表
        /// </summary>
        public List<CommonDicInfo> ApplyOrgInfoList { get; set; }

    }



    /// <summary>
    /// 审核详情
    /// </summary>
    public class ApplyMentOrderAuditDetail
    {
        /// <summary>
        /// 参数名称
        /// </summary>
        public string ParamName { get; set; }

        /// <summary>
        /// 错误原因
        /// </summary>
        public string RejectReason { get; set; }
    }


    public enum ApplyMentInfoType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        [Description("基本信息")]
        Basic = 10,
        /// <summary>
        ///待账户验证ACCOUNT_NEED_VERIFY
        /// </summary>
        [Description("企业信息")]
        Company = 20,
        /// <summary>
        ///审核中AUDITING
        /// </summary>
        [Description("账户管理员信息")]
        Contact = 30,
        /// <summary>
        ///审核中AUDITING
        /// </summary>
        [Description("提现银行信息")]
        Bank = 40,
    }
}