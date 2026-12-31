using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircleApply
{
    /// <summary>
    /// 商圈收付通进件参数
    /// </summary>
    public class CircleApplyMentsRequest
    {
        /// <summary>
        /// 主体类型
        /// </summary>
        [HttpParam("organization_type")]
        public string organization_type { get; set; }
        /// <summary>
        /// 营业执照/登记证书信息
        /// </summary>
        [HttpParam("business_license_info")]
        public CricleBusinessLicenseInfo business_license_info { get; set; }

        /// <summary>
        /// 组织机构代码证信息
        /// </summary>
        [HttpParam("organization_cert_info")]
        public CricleOrganizationCertInfo organization_cert_info { get; set; }

        /// <summary>
        /// 经营者/法人证件类型
        /// </summary>
        [HttpParam("id_doc_type")]
        public string id_doc_type { get; set; }

        /// <summary>
        /// 经营者/法人身份证信息
        /// </summary>
        [HttpParam("id_card_info")]
        public CricleIdCardInfo id_card_info { get; set; }

        /// <summary>
        /// 经营者/法人其他类型证件信息 
        /// </summary>
        [HttpParam("id_doc_info")]
        public CricleIDDocInfo id_doc_info { get; set; }
        /// <summary>
        /// 是否填写结算账户信息 
        /// </summary>
        [HttpParam("need_account_info")]
        public bool need_account_info { get; set; }

        /// <summary>
        /// 结算账户信息
        /// </summary>
        [HttpParam("account_info")]
        public CricleAccountInfo account_info { get; set; }

        /// <summary>
        /// 超级管理员信息
        /// </summary>
        [HttpParam("contact_info")]
        public CricleContactInfo contact_info { get; set; }
        /// <summary>
        /// 店铺信息
        /// </summary>
        [HttpParam("sales_scene_info")]
        public CricleSalesSceneInfo sales_scene_info { get; set; }

        /// <summary>
        /// 商户简称 
        /// </summary>
        [HttpParam("merchant_shortname")]
        public string merchant_shortname { get; set; }
        /// <summary>
        /// 业务申请编号	 
        /// </summary>
        [HttpParam("out_request_no")]
        public string out_request_no { get; set; }
        /// <summary>
        /// 特殊资质	 
        /// </summary>
        [HttpParam("qualifications")]
        public string qualifications { get; set; }
        /// <summary>
        /// 补充材料	 
        /// </summary>
        [HttpParam("business_addition_pics")]
        public string business_addition_pics { get; set; }
        /// <summary>
        /// 补充说明	 
        /// </summary>
        [HttpParam("business_addition_desc")]
        public string business_addition_desc { get; set; }

        /// <summary>
        /// 加载参数
        /// </summary>
        /// <param name="applyMentInfo"></param>
        /// <param name="account"></param>
        public CircleApplyMentsRequest(ShopWxApplyMentsInfo applyMentInfo, WxBusinessApplyAccount account)
        {
            out_request_no = "Circle_MallcooApply_" + applyMentInfo.AccountId + "_" + applyMentInfo.ID;
            //营业执照登记信息
            business_license_info = new CricleBusinessLicenseInfo
            {
                business_license_copy = applyMentInfo.BusinessLicenseCopy,
                business_license_number = applyMentInfo.BusinessLicenseNumber,
                merchant_name = applyMentInfo.MerchantName,
                legal_person = applyMentInfo.LegalPerson
            };

            #region 主体类型相关
            //组织机构证件信息
            if (applyMentInfo.OrganizationType != Enum.OrganizationType.SmallBusiness && business_license_info.business_license_number.Length != 18)
            {
                organization_cert_info = new CricleOrganizationCertInfo
                {
                    organization_copy = applyMentInfo.OrganizationCopy,
                    organization_number = applyMentInfo.OrganizatioNumber,
                };
                if (applyMentInfo.OrganizationTimeType == Enum.ValidTimeType.FixedTime)
                {
                    organization_cert_info.organization_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"" + applyMentInfo.BusinessEndTime.ToString("yyyy-MM-dd") + "\"]";
                }
                else
                {
                    organization_cert_info.organization_time = "[\"长期\"]";
                }
            }
            if (applyMentInfo.OrganizationType == Enum.OrganizationType.Enterprise)
            {
                organization_type = "2";
            }
            else if (applyMentInfo.OrganizationType == Enum.OrganizationType.IndividualBusiness)
            {
                organization_type = "4";
            }
            else if (applyMentInfo.OrganizationType == Enum.OrganizationType.GovernmentOrg)
            {
                organization_type = "3";
                business_license_info.company_address = applyMentInfo.CompanyAddress;
                if (applyMentInfo.BusinessTimeType == Enum.ValidTimeType.FixedTime)
                {
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"" + applyMentInfo.BusinessEndTime.ToString("yyyy-MM-dd") + "\"]";
                }
                else
                {
                    business_license_info.business_time = "[\"长期\"]";
                }

            }
            else if (applyMentInfo.OrganizationType == Enum.OrganizationType.OtherOrg)
            {
                organization_type = "1708";
                business_license_info.company_address = applyMentInfo.CompanyAddress;
                if (applyMentInfo.BusinessTimeType == Enum.ValidTimeType.FixedTime)
                {
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"" + applyMentInfo.BusinessEndTime.ToString("yyyy-MM-dd") + "\"]";
                }
                else
                {
                    business_license_info.business_time = "[\"长期\"]";
                }
            }

            else
            {
                organization_type = "2401";
                business_license_info = new CricleBusinessLicenseInfo();
                organization_cert_info = new CricleOrganizationCertInfo();
            }

            #endregion


            if (applyMentInfo.IDDocType == IdentificationType.None || applyMentInfo.IDDocType == IdentificationType.MainlandIDcard)
            {
                id_doc_type = "IDENTIFICATION_TYPE_MAINLAND_IDCARD";
                id_card_info = new CricleIdCardInfo
                {
                    id_card_name =
                    WxRsaEncryptUtil.RSAEncrypt(applyMentInfo.IDCardName, account.PlatformCert),
                    id_card_national = applyMentInfo.IDCardNational,
                    id_card_number =
                    WxRsaEncryptUtil.RSAEncrypt(applyMentInfo.IDCardNumber, account.PlatformCert),
                    id_card_copy = applyMentInfo.IDCardCopy,
                };
                //身份证结束日期，经测试需传入起始时间和结束时间，没有长期选项
                if (applyMentInfo.IDCardTimeType == Enum.ValidTimeType.FixedTime)
                {
                    id_card_info.id_card_valid_time = "[\"" + applyMentInfo.IDCardBeginTime.ToString("yyyy-MM-dd") + "\",\"" + applyMentInfo.IDCardEndTime.ToString("yyyy-MM-dd") + "\"]";
                }
                else
                {
                    id_card_info.id_card_valid_time = "长期";
                }
            }
            else
            {
                id_doc_info = new CricleIDDocInfo
                {
                    id_doc_copy = applyMentInfo.IDDocCopy,
                    id_doc_name = WxRsaEncryptUtil.RSAEncrypt(applyMentInfo.IDDocName, account.PlatformCert),
                    id_doc_number = WxRsaEncryptUtil.RSAEncrypt(applyMentInfo.IDDocNumber, account.PlatformCert),
                    doc_period_end = applyMentInfo.DocPeriodType == Enum.ValidTimeType.FixedTime ? applyMentInfo.DocPeriodEnd.ToString("yyyy-MM-dd") : "长期"
                };
                //证件类型
                if (applyMentInfo.IDDocType == IdentificationType.OverseaPassport)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_OVERSEA_PASSPORT";

                }
                else if (applyMentInfo.IDDocType == IdentificationType.Macao)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_MACAO";
                }

                else if (applyMentInfo.IDDocType == IdentificationType.HongKong)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_HONGKONG";
                }

                else if (applyMentInfo.IDDocType == IdentificationType.TaiWan)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_TAIWAN";
                }
            }
            need_account_info = true;
            //结算信息
            account_info = new CricleAccountInfo
            {
                account_bank = applyMentInfo.AccountBank.Description(),
                bank_address_code = applyMentInfo.BankAddressCode,
                account_name =
                WxRsaEncryptUtil.RSAEncrypt(applyMentInfo.AccountName, account.PlatformCert),
                account_number =
                 WxRsaEncryptUtil.RSAEncrypt(applyMentInfo.AccountNumber, account.PlatformCert),
            };
            if (applyMentInfo.BankAccountType == BankAccountType.PrivateAccount)
            {
                account_info.bank_account_type = "75";
            }
            else
            {
                account_info.bank_account_type = "74";
            }

            if (applyMentInfo.AccountBank == BankType.OtherBank)
            {
                if (applyMentInfo.BankInfoType == BankInfoType.BankBranchId)
                {
                    account_info.bank_branch_id = applyMentInfo.BankBranchId;
                }
                else
                {
                    account_info.bank_name = applyMentInfo.BankName;
                }
            }

            //超级管理员信息
            contact_info = new CricleContactInfo
            {
                contact_type = applyMentInfo.ContactType == ContactType.LegalPerson ? "65" : "66"
            };
            contact_info.contact_name = WxRsaEncryptUtil.RSAEncrypt(applyMentInfo.ContactName, account.PlatformCert);
            contact_info.contact_id_card_number = WxRsaEncryptUtil.RSAEncrypt(applyMentInfo.ContactIdCardNumber, account.PlatformCert);
            contact_info.mobile_phone = WxRsaEncryptUtil.RSAEncrypt(applyMentInfo.MobilePhone, account.PlatformCert);

            contact_info.contact_email =
                WxRsaEncryptUtil.RSAEncrypt(applyMentInfo.ContactEmail, account.PlatformCert);
            //店铺信息
            sales_scene_info = new CricleSalesSceneInfo
            {
                store_name = applyMentInfo.StoreName,
                store_url = applyMentInfo.StoreUrl
            };
            merchant_shortname = applyMentInfo.ShopShortName;
            //补充材料
            if (applyMentInfo.BusinessAdditionPics != null && applyMentInfo.BusinessAdditionPics.Count > 0)
            {
                int picsLength = applyMentInfo.BusinessAdditionPics.Count;

                business_addition_pics = "[\"";

                for (int i = 0; i < picsLength; i++)
                {
                    if (i == picsLength - 1)
                    {
                        business_addition_pics += applyMentInfo.BusinessAdditionPics[i].PictureMediaId + "\"]";
                    }
                    else
                    {
                        business_addition_pics += applyMentInfo.BusinessAdditionPics[i].PictureMediaId + "\",\"";
                    }
                }
            }
            //补充说明
            business_addition_desc = applyMentInfo.BusinessAdditionDesc;
            //特殊资质
            if (applyMentInfo.Qualifications != null && applyMentInfo.Qualifications.Count > 0)
            {
                int qualityLength = applyMentInfo.Qualifications.Count;

                qualifications = "[\"";

                for (int i = 0; i < qualityLength; i++)
                {
                    if (i == qualityLength - 1)
                    {
                        qualifications += applyMentInfo.Qualifications[i].PictureMediaId + "\"]";
                    }
                    else
                    {
                        qualifications += applyMentInfo.Qualifications[i].PictureMediaId + "\",\"";
                    }
                }
            }
        }
    }


    /// <summary>
    /// 营业执照登记信息
    /// </summary>
    public class CricleBusinessLicenseInfo
    {
        /// <summary>
        /// 证件扫描件
        /// </summary>
        [HttpParam("business_license_copy")]
        public string business_license_copy { get; set; }
        /// <summary>
        /// 证件注册号business_license_number
        /// </summary>
        [HttpParam("business_license_number")]
        public string business_license_number { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        [HttpParam("merchant_name")]
        public string merchant_name { get; set; }
        /// <summary>
        /// 经营者/法定代表人姓名
        /// </summary>
        [HttpParam("legal_person")]
        public string legal_person { get; set; }
        /// <summary>
        /// 注册地址
        /// </summary>
        [HttpParam("company_address")]
        public string company_address { get; set; }
        /// <summary>
        /// 营业期限
        /// </summary>
        [HttpParam("business_time")]
        public string business_time { get; set; }
    }
    /// <summary>
    /// 组织机构代码证信息
    /// </summary>
    public class CricleOrganizationCertInfo
    {
        /// <summary>
        /// 组织机构代码证照片
        /// </summary>
        [HttpParam("organization_copy")]
        public string organization_copy { get; set; }
        /// <summary>
        /// 组织机构代码
        /// </summary>
        [HttpParam("organization_number")]
        public string organization_number { get; set; }
        /// <summary>
        /// 组织机构代码有效期限
        /// </summary>
        [HttpParam("organization_time")]
        public string organization_time { get; set; }
    }
    /// <summary>
    /// 经营者/法人身份证信息
    /// </summary>
    public class CricleIdCardInfo
    {
        /// <summary>
        /// 身份证人像面照片
        /// </summary>
        [HttpParam("id_card_copy")]
        public string id_card_copy { get; set; }
        /// <summary>
        /// 身份证国徽面照片
        /// </summary>
        [HttpParam("id_card_national")]
        public string id_card_national { get; set; }
        /// <summary>
        /// 身份证姓名
        /// </summary>
        [HttpParam("id_card_name")]
        public string id_card_name { get; set; }
        /// <summary>
        /// 身份证号码
        /// </summary>
        [HttpParam("id_card_number")]
        public string id_card_number { get; set; }
        /// <summary>
        /// 身份证有效期限
        /// </summary>
        [HttpParam("id_card_valid_time")]
        public string id_card_valid_time { get; set; }
    }
    /// <summary>
    /// 经营者/法人其他类型证件信息
    /// </summary>
    public class CricleIDDocInfo
    {
        /// <summary>
        /// 证件姓名
        /// </summary>
        [HttpParam("id_doc_name")]
        public string id_doc_name { get; set; }
        /// <summary>
        /// 证件号码	
        /// </summary>
        [HttpParam("id_doc_number")]
        public string id_doc_number { get; set; }
        /// <summary>
        /// 证件照片		
        /// </summary>
        [HttpParam("id_doc_copy")]
        public string id_doc_copy { get; set; }
        /// <summary>
        /// 证件结束日期		
        /// </summary>
        [HttpParam("doc_period_end")]
        public string doc_period_end { get; set; }

    }
    /// <summary>
    /// 结算账户信息
    /// </summary>
    public class CricleAccountInfo
    {
        /// <summary>
        /// 账户类型	 
        /// </summary>
        [HttpParam("bank_account_type")]
        public string bank_account_type { get; set; }
        /// <summary>
        /// 开户银行		 
        /// </summary>
        [HttpParam("account_bank")]
        public string account_bank { get; set; }
        /// <summary>
        /// 开户名称		 
        /// </summary>
        [HttpParam("account_name")]
        public string account_name { get; set; }
        /// <summary>
        /// 开户银行省市编码		 
        /// </summary>
        [HttpParam("bank_address_code")]
        public string bank_address_code { get; set; }
        /// <summary>
        /// 开户银行联行号		 
        /// </summary>
        [HttpParam("bank_branch_id")]
        public string bank_branch_id { get; set; }
        /// <summary>
        /// 开户银行全称 （含支行)	bank_name	 
        /// </summary>
        [HttpParam("bank_name")]
        public string bank_name { get; set; }
        /// <summary>
        /// 银行帐号	account_number	 
        /// </summary>
        [HttpParam("account_number")]
        public string account_number { get; set; }

    }
    /// <summary>
    /// 超级管理员信息
    /// </summary>
    public class CricleContactInfo
    {
        /// <summary>
        /// 超级管理员类型	 
        /// </summary>
        [HttpParam("contact_type")]
        public string contact_type { get; set; }
        /// <summary>
        /// 超级管理员姓名		 
        /// </summary>
        [HttpParam("contact_name")]
        public string contact_name { get; set; }
        /// <summary>
        /// 超级管理员身份证件号码		 
        /// </summary>
        [HttpParam("contact_id_card_number")]
        public string contact_id_card_number { get; set; }
        /// <summary>
        /// 超级管理员手机	 
        /// </summary>
        [HttpParam("mobile_phone")]
        public string mobile_phone { get; set; }
        /// <summary>
        /// 超级管理员邮箱		 
        /// </summary>
        [HttpParam("contact_email")]
        public string contact_email { get; set; }
    }

    /// <summary>
    /// 店铺信息
    /// </summary>
    public class CricleSalesSceneInfo
    {
        /// <summary>
        /// 店铺名称	 
        /// </summary>
        [HttpParam("store_name")]
        public string store_name { get; set; }
        /// <summary>
        /// 店铺链接		 
        /// </summary>
        [HttpParam("store_url")]
        public string store_url { get; set; }
        /// <summary>
        /// 店铺二维码		 
        /// </summary>
        [HttpParam("store_qr_code")]
        public string store_qr_code { get; set; }
    }
}


