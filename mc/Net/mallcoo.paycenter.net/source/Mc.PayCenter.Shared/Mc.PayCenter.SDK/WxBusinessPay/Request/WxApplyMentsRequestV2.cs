using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessPay.Request
{
    /// <summary>
    /// 微信进件请求参数V2版本
    /// </summary>
    public class WxApplyMentsRequestV2
    {

        /// <summary>
        /// 主体类型
        /// </summary>
        [HttpParam("organization_type")]
        public string organization_type { get; set; }
        /// <summary>
        /// 是否金融机构
        /// </summary>
        [HttpParam("finance_institution")]
        public bool finance_institution { get; set; }

        /// <summary>
        /// 营业执照/登记证书信息
        /// </summary>
        [HttpParam("business_license_info")]
        public BusinessLicenseInfoV2 business_license_info { get; set; }

        ///// <summary>
        ///// 组织机构代码证信息
        ///// </summary>
        //[HttpParam("organization_cert_info")]
        //public OrganizationCertInfo organization_cert_info { get; set; }

        /// <summary>
        /// 金融机构许可证信息
        /// </summary>
        [HttpParam("finance_institution_info")]
        public FinanceInstitutionInfoV2 finance_institution_info { get; set; }



        /// <summary>
        /// 证件持有人类型  1.主体类型为政府机关/事业单位时选传：
        /// </summary>
        [HttpParam("id_holder_type")]
        public string id_holder_type { get; set; }

        /// <summary>
        /// 经营者/法人证件类型
        /// </summary>
        [HttpParam("id_doc_type")]
        public string id_doc_type { get; set; }

        /// <summary>
        /// 法定代表人说明函
        /// </summary>
        [HttpParam("authorize_letter_copy")]
        public string authorize_letter_copy { get; set; }

        /// <summary>
        /// 经营者/法人身份证信息
        /// </summary>
        [HttpParam("id_card_info")]
        public IdCardInfoV2 id_card_info { get; set; }

        /// <summary>
        /// 经营者/法人其他类型证件信息 
        /// </summary>
        [HttpParam("id_doc_info")]
        public IDDocInfoV2 id_doc_info { get; set; }

        /// <summary>
        /// 经营者/法人是否为受益人 
        /// </summary>
        [HttpParam("owner")]
        public bool owner { get; set; }
        /// <summary>
        /// 最终受益人信息列表
        /// </summary>
        [HttpParam("ubo_info_list")]
        public List<UboInfoV2> ubo_info_list { get; set; }

        /// <summary>
        /// 结算账户信息
        /// </summary>
        [HttpParam("account_info")]
        public AccountInfoV2 account_info { get; set; }

        /// <summary>
        /// 超级管理员信息
        /// </summary>
        [HttpParam("contact_info")]
        public ContactInfoV2 contact_info { get; set; }
        /// <summary>
        /// 店铺信息
        /// </summary>
        [HttpParam("sales_scene_info")]
        public SalesSceneInfoV2 sales_scene_info { get; set; }

        /// <summary>
        /// 结算规则
        /// </summary>
        [HttpParam("settlement_info")]
        public SettlementInfoV2 settlement_info { get; set; }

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


        public WxApplyMentsRequestV2(ShopApplyMentsInfo applyMentInfo, PlatformAccount account)
        {
            out_request_no = "APPLYMENT_" + applyMentInfo.AccountId + "_" + applyMentInfo.ID;


            string payPubliceKey = "";
            if (account.IsUsePayPub && !string.IsNullOrEmpty(account.PlatformPayPublicKey))
            {
                payPubliceKey=account.PlatformPayPublicKey;
            }
            //营业执照登记信息
            business_license_info = new BusinessLicenseInfoV2
            {
                business_license_copy = applyMentInfo.BusinessLicenseCopy,
                business_license_number = applyMentInfo.BusinessLicenseNumber,
                merchant_name = applyMentInfo.MerchantName,
                legal_person = applyMentInfo.LegalPerson
            };


            ubo_info_list = new List<UboInfoV2>();


            #region 主体类型相关

            if (applyMentInfo.OrganizationType == Enum.OrganizationType.Enterprise)
            {
                organization_type = "2";
                //默认经营者/法人为受益人
                owner = true;
                business_license_info.company_address = applyMentInfo.CompanyAddress;
                if (applyMentInfo.BusinessTimeType == Enum.ValidTimeType.FixedTime)
                {
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"" + applyMentInfo.BusinessEndTime.ToString("yyyy-MM-dd") + "\"]";
                }
                else
                {
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"长期\"]";
                }
            }
            else if (applyMentInfo.OrganizationType == Enum.OrganizationType.IndividualBusiness)
            {
                organization_type = "4";
                business_license_info.company_address = applyMentInfo.CompanyAddress;
                if (applyMentInfo.BusinessTimeType == Enum.ValidTimeType.FixedTime)
                {
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"" + applyMentInfo.BusinessEndTime.ToString("yyyy-MM-dd") + "\"]";
                }
                else
                {
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"长期\"]";
                }
            }
            //个人买家
            else if (applyMentInfo.OrganizationType == Enum.OrganizationType.PersonalSeller)
            {
                organization_type = "2500";
            }
            //事业单位
            else if (applyMentInfo.OrganizationType == Enum.OrganizationType.Institutions)
            {
                organization_type = "3";
                business_license_info.company_address = applyMentInfo.CompanyAddress;
                business_license_info.cert_type = "CERTIFICATE_TYPE_2388";

                if (applyMentInfo.BusinessTimeType == Enum.ValidTimeType.FixedTime)
                {
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"" + applyMentInfo.BusinessEndTime.ToString("yyyy-MM-dd") + "\"]";
                }
                else
                {
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"长期\"]";
                }
            }
            else if (applyMentInfo.OrganizationType == Enum.OrganizationType.GovernmentOrg)
            {
                organization_type = "2502";
                business_license_info.company_address = applyMentInfo.CompanyAddress;
                if (applyMentInfo.BusinessTimeType == Enum.ValidTimeType.FixedTime)
                {
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"" + applyMentInfo.BusinessEndTime.ToString("yyyy-MM-dd") + "\"]";
                }
                else
                {
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"长期\"]";
                }

                business_license_info.cert_type = "CERTIFICATE_TYPE_2389";
            }
            //社会组织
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
                    business_license_info.business_time = "[\"" + applyMentInfo.BusinessBeginTime.ToString("yyyy-MM-dd") + "\",\"长期\"]";
                }

                business_license_info.cert_type = applyMentInfo.BusinessCertType.ToString();
            }

            else
            {
                organization_type = "2401";
                business_license_info = new BusinessLicenseInfoV2();
            }

            #endregion


            ////经办人
            //if (applyMentInfo.IdHolderType == ContactType.Head)
            //{
            //    id_holder_type = "SUPER";
            //}
            //else
            //{

            //}


            //默认不传
            //id_holder_type = "LEGAL";

            //当证件持有人类型为经营者/法人且证件类型为“身份证”时填写。
            if (applyMentInfo.IDDocType == IdentificationType.None || applyMentInfo.IDDocType == IdentificationType.MainlandIDcard)
            {

                id_doc_type = "IDENTIFICATION_TYPE_MAINLAND_IDCARD";
                id_card_info = new IdCardInfoV2
                {
                    id_card_name =
                    !string.IsNullOrEmpty(applyMentInfo.IDCardName) ?
                    WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.IDCardName, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "",
                    id_card_national = applyMentInfo.IDCardNational,
                    id_card_number =
                    !string.IsNullOrEmpty(applyMentInfo.IDCardNumber) ?
                    WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.IDCardNumber, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "",
                    id_card_copy = applyMentInfo.IDCardCopy,
                };

                id_card_info.id_card_valid_time_begin = applyMentInfo.IDCardBeginTime.ToString("yyyy-MM-dd");
                //身份证结束日期，经测试需传入起始时间和结束时间，没有长期选项
                if (applyMentInfo.IDCardTimeType == Enum.ValidTimeType.FixedTime)
                {
                    id_card_info.id_card_valid_time = applyMentInfo.IDCardEndTime.ToString("yyyy-MM-dd");
                }
                else
                {
                    id_card_info.id_card_valid_time = "长期";

                }
                //身份证居住地址,1、主体类型为企业时，需要填写
                if (applyMentInfo.OrganizationType == OrganizationType.Enterprise)
                {
                    id_card_info.id_card_address =
                        !string.IsNullOrEmpty(applyMentInfo.IdCardAddress) ?
                          WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.IdCardAddress, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "";

                    ////最终受益人
                    //var uboInfo = new UboInfoV2()
                    //{
                    //    ubo_id_doc_type = "IDENTIFICATION_TYPE_MAINLAND_IDCARD",
                    //    ubo_id_doc_name = id_card_info.id_card_name,
                    //    ubo_id_doc_copy = id_card_info.id_card_copy,
                    //    ubo_id_doc_number = id_card_info.id_card_number,
                    //    ubo_id_doc_copy_back = id_card_info.id_card_national,
                    //    ubo_id_doc_address = id_card_info.id_card_address,
                    //    ubo_id_doc_period_begin = id_card_info.id_card_valid_time_begin,
                    //    ubo_id_doc_period_end = id_card_info.id_card_valid_time,
                    //};
                    //ubo_info_list.Add(uboInfo);
                }
            }
            else
            {
                id_doc_info = new IDDocInfoV2
                {
                    id_doc_copy = applyMentInfo.IDDocCopy,
                    id_doc_name =
                    !string.IsNullOrEmpty(applyMentInfo.IDDocName) ?
                    WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.IDDocName, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "",
                    id_doc_number =
                    !string.IsNullOrEmpty(applyMentInfo.IDDocNumber) ?
                    WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.IDDocNumber, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "",
                };

                id_doc_info.doc_period_begin = applyMentInfo.DocPeriodBegin.ToString("yyyy-MM-dd");
                //身份证结束日期，经测试需传入起始时间和结束时间，没有长期选项
                if (applyMentInfo.DocPeriodType == Enum.ValidTimeType.FixedTime)
                {
                    id_doc_info.doc_period_end = applyMentInfo.DocPeriodEnd.ToString("yyyy-MM-dd");
                }
                else
                {
                    id_doc_info.doc_period_end = "长期";
                }

                //证件类型
                if (applyMentInfo.IDDocType == IdentificationType.OverseaPassport)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_OVERSEA_PASSPORT";
                }
                else if (applyMentInfo.IDDocType == IdentificationType.Macao)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_MACAO";
                    id_doc_info.id_doc_copy_back = applyMentInfo.IDDocCopyBack;
                }

                else if (applyMentInfo.IDDocType == IdentificationType.HongKong)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_HONGKONG";
                    id_doc_info.id_doc_copy_back = applyMentInfo.IDDocCopyBack;
                }

                else if (applyMentInfo.IDDocType == IdentificationType.TaiWan)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_TAIWAN";
                    id_doc_info.id_doc_copy_back = applyMentInfo.IDDocCopyBack;
                }
                else if (applyMentInfo.IDDocType == IdentificationType.TaiWanResident)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_TAIWAN_RESIDENT";
                    id_doc_info.id_doc_copy_back = applyMentInfo.IDDocCopyBack;
                }
                else if (applyMentInfo.IDDocType == IdentificationType.HongKongMacaoResident)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_HONGKONG_MACAO_RESIDENT";
                    id_doc_info.id_doc_copy_back = applyMentInfo.IDDocCopyBack;
                }
                else if (applyMentInfo.IDDocType == IdentificationType.ForeignResident)
                {
                    id_doc_type = "IDENTIFICATION_TYPE_FOREIGN_RESIDENT";
                    id_doc_info.id_doc_copy_back = applyMentInfo.IDDocCopyBack;
                }


                //身份证居住地址,1、主体类型为企业时，需要填写
                if (applyMentInfo.OrganizationType == OrganizationType.Enterprise)
                {
                    id_doc_info.id_doc_address =
                        !string.IsNullOrEmpty(applyMentInfo.IdDocAddress) ?
                          WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.IdDocAddress, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "";
                    ////最终受益人
                    //var uboInfo = new UboInfoV2()
                    //{
                    //    ubo_id_doc_type = id_doc_type,
                    //    ubo_id_doc_name = id_doc_info.id_doc_name,
                    //    ubo_id_doc_copy = id_doc_info.id_doc_copy,
                    //    ubo_id_doc_number = id_doc_info.id_doc_number,
                    //    ubo_id_doc_copy_back = id_doc_info.id_doc_copy_back,
                    //    ubo_id_doc_address = id_doc_info.id_doc_address,
                    //    ubo_id_doc_period_begin = id_doc_info.doc_period_begin,
                    //    ubo_id_doc_period_end = id_doc_info.doc_period_end,
                    //};
                    //ubo_info_list.Add(uboInfo);
                }
            }



            //是否金融机构
            finance_institution = false;



            //结算信息
            account_info = new AccountInfoV2
            {
                account_bank = applyMentInfo.AccountBank.Description(),
                bank_address_code = applyMentInfo.BankAddressCode,
                account_name =
                !string.IsNullOrEmpty(applyMentInfo.AccountName) ?
                WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.AccountName, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "",
                account_number =
                !string.IsNullOrEmpty(applyMentInfo.AccountNumber) ?
                 WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.AccountNumber, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "",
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
            contact_info = new ContactInfoV2
            {
                contact_type = applyMentInfo.ContactType == ContactType.LegalPerson ? "65" : "66",
                contact_name =
                !string.IsNullOrEmpty(applyMentInfo.ContactName) ?
                WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.ContactName, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "",
                contact_id_card_number =
                !string.IsNullOrEmpty(applyMentInfo.ContactIdCardNumber) ?
                WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.ContactIdCardNumber, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "",
                mobile_phone =
                !string.IsNullOrEmpty(applyMentInfo.MobilePhone) ?
                WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.MobilePhone, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : "",
                contact_email =
                !string.IsNullOrEmpty(applyMentInfo.ContactEmail) ?
                WxRsaEncryptUtil.RSAEncryptByType(applyMentInfo.ContactEmail, account.PayPlatformCertificate, payPubliceKey, account.IsUsePayPub) : ""

            };

            //管理员类型为“经办人
            if (applyMentInfo.ContactType == ContactType.Head)
            {
                contact_info.contact_id_doc_type = GetIdTyepString(applyMentInfo.ContactIdDocType);
                contact_info.contact_id_doc_copy = applyMentInfo.ContactIdDocCopy;

                //非护照需要上传反面照片
                if (applyMentInfo.ContactIdDocType != IdentificationType.OverseaPassport)
                {
                    contact_info.contact_id_doc_copy_back = applyMentInfo.ContactIdDocCopyBack;
                }

                //长期有效
                contact_info.contact_id_doc_period_begin = applyMentInfo.ContactIdDocPeriodBegin.ToString("yyyy-MM-dd");
                if (applyMentInfo.ContactIdTimeType == ValidTimeType.FixedTime)
                {
                    contact_info.contact_id_doc_period_end = applyMentInfo.ContactIdDocPeriodEnd.ToString("yyyy-MM-dd");
                }
                else
                {
                    contact_info.contact_id_doc_period_end = "长期";
                }
                contact_info.business_authorization_letter = applyMentInfo.ContactAuthLetter;
            }



            //店铺信息
            sales_scene_info = new SalesSceneInfoV2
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



        private string GetIdTyepString(IdentificationType type)
        {

            string id_doc_type = "";

            switch (type)
            {

                case IdentificationType.OverseaPassport:
                    id_doc_type = "IDENTIFICATION_TYPE_OVERSEA_PASSPORT";
                    break;
                case IdentificationType.Macao:
                    id_doc_type = "IDENTIFICATION_TYPE_MACAO";
                    break;
                case IdentificationType.HongKong:
                    id_doc_type = "IDENTIFICATION_TYPE_HONGKONG";
                    break;
                case IdentificationType.TaiWan:
                    id_doc_type = "IDENTIFICATION_TYPE_TAIWAN";
                    break;
                case IdentificationType.TaiWanResident:
                    id_doc_type = "IDENTIFICATION_TYPE_TAIWAN_RESIDENT";
                    break;
                case IdentificationType.HongKongMacaoResident:
                    id_doc_type = "IDENTIFICATION_TYPE_HONGKONG_MACAO_RESIDENT";
                    break;
                case IdentificationType.ForeignResident:
                    id_doc_type = "IDENTIFICATION_TYPE_FOREIGN_RESIDENT";
                    break;
                case IdentificationType.MainlandIDcard:
                    id_doc_type = "IDENTIFICATION_TYPE_MAINLAND_IDCARD";
                    break;
                default:
                    id_doc_type = "IDENTIFICATION_TYPE_MAINLAND_IDCARD";
                    break;
            }
            return id_doc_type;
        }


    }


    /// <summary>
    /// 营业执照登记信息
    /// </summary>
    public class BusinessLicenseInfoV2
    {
        /// <summary>
        /// 证书类型
        /// </summary>
        [HttpParam("cert_type")]
        public string cert_type { get; set; }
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
    /// 经营者/法人身份证信息
    /// </summary>
    public class FinanceInstitutionInfoV2
    {
        /// <summary>
        /// 金融机构类型
        /// </summary>
        [HttpParam("finance_type")]
        public string finance_type { get; set; }
        /// <summary>
        /// 金融机构许可证图片
        /// </summary>
        [HttpParam("finance_license_pics")]
        public string finance_license_pics { get; set; }

    }




    /// <summary>
    /// 经营者/法人其他类型证件信息
    /// </summary>
    public class IDDocInfoV2
    {
        /// <summary>
        /// 证件照片		
        /// </summary>
        [HttpParam("id_doc_copy")]
        public string id_doc_copy { get; set; }

        /// <summary>
        /// 证件反面照片		
        /// </summary>
        [HttpParam("id_doc_copy_back")]
        public string id_doc_copy_back { get; set; }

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
        /// 证件居住地址	
        /// </summary>
        [HttpParam("id_doc_address")]
        public string id_doc_address { get; set; }

        /// <summary>
        /// 证件有效期开始时间		
        /// </summary>
        [HttpParam("doc_period_begin")]
        public string doc_period_begin { get; set; }

        /// <summary>
        /// 证件有效期结束时间		
        /// </summary>
        [HttpParam("doc_period_end")]
        public string doc_period_end { get; set; }

    }


    /// <summary>
    /// 经营者/法人身份证信息
    /// </summary>
    public class IdCardInfoV2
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
        /// 身份证居住地址
        /// </summary>
        [HttpParam("id_card_address")]
        public string id_card_address { get; set; }

        /// <summary>
        /// 身份证开始时间
        /// </summary>
        [HttpParam("id_card_valid_time_begin")]
        public string id_card_valid_time_begin { get; set; }

        /// <summary>
        /// 身份证结束时间
        /// </summary>
        [HttpParam("id_card_valid_time")]
        public string id_card_valid_time { get; set; }
    }



    /// <summary>
    /// 最终受益人信息
    /// </summary>
    public class UboInfoV2
    {
        /// <summary>
        /// 证件类型	 
        /// </summary>
        [HttpParam("ubo_id_doc_type")]
        public string ubo_id_doc_type { get; set; }
        /// <summary>
        /// 证件正面照片		 
        /// </summary>
        [HttpParam("ubo_id_doc_copy")]
        public string ubo_id_doc_copy { get; set; }

        /// <summary>
        /// 证件反面照片		 
        /// </summary>
        [HttpParam("ubo_id_doc_copy_back")]
        public string ubo_id_doc_copy_back { get; set; }

        /// <summary>
        /// 证件姓名		 
        /// </summary>
        [HttpParam("ubo_id_doc_name")]
        public string ubo_id_doc_name { get; set; }
        /// <summary>
        /// 证件号码		 
        /// </summary>
        [HttpParam("ubo_id_doc_number")]
        public string ubo_id_doc_number { get; set; }
        /// <summary>
        /// 证件居住地址	 
        /// </summary>
        [HttpParam("ubo_id_doc_address")]
        public string ubo_id_doc_address { get; set; }
        /// <summary>
        /// 证件有效期开始时间		 
        /// </summary>
        [HttpParam("ubo_id_doc_period_begin")]
        public string ubo_id_doc_period_begin { get; set; }

        /// <summary>
        /// 证件有效期结束时间		 
        /// </summary>
        [HttpParam("ubo_id_doc_period_end")]
        public string ubo_id_doc_period_end { get; set; }



    }


    /// <summary>
    /// 结算账户信息
    /// </summary>
    public class AccountInfoV2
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

        /// <summary>
        /// 银行账户证明材料
        /// </summary>
        [HttpParam("account_number")]
        public AccountCertInfoV2 account_cert_info { get; set; }



    }


    /// <summary>
    /// 银行账户证明材料
    /// </summary>
    public class AccountCertInfoV2
    {
        /// <summary>
        /// 结算证明函	 
        /// </summary>
        [HttpParam("settlement_cert_pic")]
        public string settlement_cert_pic { get; set; }
        /// <summary>
        /// 关系证明函		 
        /// </summary>
        [HttpParam("relation_cert_pic")]
        public string relation_cert_pic { get; set; }
        /// <summary>
        /// 其他补充证明		 
        /// </summary>
        [HttpParam("other_cert_pics")]
        public List<string> other_cert_pics { get; set; }

    }


    /// <summary>
    /// 超级管理员信息
    /// </summary>
    public class ContactInfoV2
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
        /// 超级管理员证件类型		 
        /// </summary>
        [HttpParam("contact_id_doc_type")]
        public string contact_id_doc_type { get; set; }
        /// <summary>
        /// 超级管理员身份证件号码		 
        /// </summary>
        [HttpParam("contact_id_card_number")]
        public string contact_id_card_number { get; set; }

        /// <summary>
        /// 超级管理员证件正面照片		 
        /// </summary>
        [HttpParam("contact_id_doc_copy")]
        public string contact_id_doc_copy { get; set; }

        /// <summary>
        /// 超级管理员证件有效期结束时间		 
        /// </summary>
        [HttpParam("contact_id_doc_copy_back")]
        public string contact_id_doc_copy_back { get; set; }
        /// <summary>
        /// 超级管理员证件有效期结束时间		 
        /// </summary>
        [HttpParam("contact_id_doc_period_begin")]
        public string contact_id_doc_period_begin { get; set; }

        /// <summary>
        /// 超级管理员证件有效期结束时间		 
        /// </summary>
        [HttpParam("contact_id_doc_period_end")]
        public string contact_id_doc_period_end { get; set; }

        /// <summary>
        /// 业务办理授权函		 
        /// </summary>
        [HttpParam("business_authorization_letter")]
        public string business_authorization_letter { get; set; }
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
    public class SalesSceneInfoV2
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

        /// <summary>
        /// 小程序AppID		 
        /// </summary>
        [HttpParam("mini_program_sub_appid")]
        public string mini_program_sub_appid { get; set; }
    }

    /// <summary>
    /// 结算规则
    /// </summary>
    public class SettlementInfoV2
    {
        /// <summary>
        /// 结算规则ID,未传入，将默认选择0.6%费率对应的结算规则id；
        /// </summary>
        [HttpParam("settlement_id")]
        public string settlement_id { get; set; }
        /// <summary>
        /// 所属行业
        /// </summary>
        [HttpParam("qualification_type")]
        public string qualification_type { get; set; }

    }

}
