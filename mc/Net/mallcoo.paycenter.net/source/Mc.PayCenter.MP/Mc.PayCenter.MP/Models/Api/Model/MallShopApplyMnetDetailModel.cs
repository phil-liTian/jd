using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.Api.Model
{

    public class MallShopApplyMnetDetailResponse : ResponseModel<MallShopApplyMnetDetailModel>
    {

    }

    public class MallShopApplyMnetDetailModel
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
        /// <summary>
        /// 店铺二维码		 
        /// </summary>
        public string StoreQrCode { get; set; }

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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BusinessBeginTime { get; set; }

        /// <summary>
        /// 证件期有效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BusinessEndTime { get; set; }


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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrganizationBeginTime { get; set; }

        /// <summary>
        /// 组织机构代码有效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrganizationEndTime { get; set; }
        #endregion

        /// <summary>
        /// 经营者/法人证件类型
        /// </summary>
        public IdentificationType IDDocType { get; set; }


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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime IDCardBeginTime { get; set; }

        /// <summary>
        /// 身份证有效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime IDCardEndTime { get; set; }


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
        public DateTime DocPeriodEnd { get; set; }
        /// <summary>
        /// 证件结束日期类型
        /// </summary>
        public ValidTimeType DocPeriodType { get; set; }
        #endregion


        /// <summary>
        /// 是否填写结算账户信息
        /// </summary>
        public bool NeedAccountInfo { get; set; }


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
        #endregion

        /// <summary>
        /// 业务申请编号	 
        /// </summary>
        public string OutRequestNo { get; set; }

        /// <summary>
        /// 微信商户状态
        /// </summary>
        public MerchantState WxMerchantState { get; set; }
        ///// <summary>
        ///// 特殊资质	 
        ///// </summary>
        //public List<MultiplePictureInfo> Qualifications { get; set; }
        ///// <summary>
        ///// 补充材料	 
        ///// </summary>
        //public List<MultiplePictureInfo> BusinessAdditionPics { get; set; }
        /// <summary>
        /// 补充说明	 
        /// </summary>
        public string BusinessAdditionDesc { get; set; }
    }
}