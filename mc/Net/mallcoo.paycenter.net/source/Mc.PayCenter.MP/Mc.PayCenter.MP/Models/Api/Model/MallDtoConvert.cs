using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    public static class MallDtoConvert
    {
        /// <summary>
        /// 电商收付通进件信息转换
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static MallShopApplyMnetInfoModel ConvertDto(this ShopApplyMentsInfo model)
        {
            if (model == null)
                return null;
            MallShopApplyMnetInfoModel dto = new MallShopApplyMnetInfoModel
            {
               MallId=model.MallId,

                ShopShortName=model.ShopShortName,
                ShopId=model.ShopId,
                AccountId = model.AccountId,
                
                OrganizationType = model.OrganizationType,
                //店铺信息
                StoreName = model.StoreName,
                StoreUrl = model.StoreUrl,

                IdHolderType = model.IdHolderType,
                BusinessCertType = model.BusinessCertType,

                //营业执照登记信息
                OrgCertType =model.OrgCertType,
                BusinessLicenseCopy = model.BusinessLicenseCopy,
                BusinessLicensePicture = model.BusinessLicensePicture,
                BusinessLicenseNumber = model.BusinessLicenseNumber,
                MerchantName = model.MerchantName,
                LegalPerson = model.LegalPerson,
                CompanyAddress = model.CompanyAddress,
                BusinessTimeType = model.BusinessTimeType,
                BusinessBeginTime = model.BusinessBeginTime== DateTime.MinValue ? "" : model.BusinessBeginTime.ToString("yyyy-MM-dd"),
                BusinessEndTime = model.BusinessEndTime == DateTime.MinValue ? "" : model.BusinessEndTime.ToString("yyyy-MM-dd"),
                //组织机构代码证信息
                OrganizationCopy = model.OrganizationCopy,
                OrganizationPicture = model.OrganizationPicture,
                OrganizatioNumber = model.OrganizatioNumber,
                OrganizationTimeType = model.OrganizationTimeType,
                OrganizationBeginTime = model.OrganizationBeginTime == DateTime.MinValue ? "" : model.OrganizationBeginTime.ToString("yyyy-MM-dd"),
                OrganizationEndTime = model.OrganizationEndTime == DateTime.MinValue ? "" : model.OrganizationEndTime.ToString("yyyy-MM-dd"),
                //经营者/法人身份证信息
                IDDocType = model.IDDocType,
                IDCardCopy = model.IDCardCopy,
                IDCardPicture = model.IDCardPicture,
                IDCardNational = model.IDCardNational,
                IDCardNationalPicture = model.IDCardNationalPicture,
                IDCardName = model.IDCardName,
                IDCardNumber = model.IDCardNumber,
                IDCardTimeType = model.IDCardTimeType,
                IDCardBeginTime = model.IDCardBeginTime == DateTime.MinValue ? "" : model.IDCardBeginTime.ToString("yyyy-MM-dd"),
                IDCardEndTime = model.IDCardEndTime == DateTime.MinValue ? "" : model.IDCardEndTime.ToString("yyyy-MM-dd"),
                IdCardAddress = model.IdCardAddress,


                //经营者/法人其他类型证件信息
                IDDocName = model.IDDocName,
                IDDocNumber = model.IDDocNumber,
                IDDocCopy = model.IDDocCopy,
                IDDocCopyPicture = model.IDDocCopyPicture,
                DocPeriodEnd = model.DocPeriodEnd == DateTime.MinValue ? "" : model.DocPeriodEnd.ToString("yyyy-MM-dd"),
                DocPeriodType = model.DocPeriodType,

                DocPeriodBegin = model.DocPeriodBegin == DateTime.MinValue ? "" : model.DocPeriodBegin.ToString("yyyy-MM-dd"),
                IDDocCopyBackPicture = model.IDDocCopyBackPicture,
                IDDocCopyBack = model.IDDocCopyBack,
                IdDocAddress = model.IdDocAddress,


                //结算信息
                BankAccountType = model.BankAccountType,
                AccountBank = model.AccountBank,
                AccountName = model.AccountName,
                BankAddressCode = model.BankAddressCode,
                BankBranchId = model.BankBranchId,
                BankName = model.BankName,
                BankInfoType = model.BankInfoType,
                AccountNumber = model.AccountNumber,

                //超级管理员
                ContactType = model.ContactType,
                ContactName = model.ContactName,
                ContactIdCardNumber = model.ContactIdCardNumber,
                MobilePhone = model.MobilePhone,
                ContactEmail = model.ContactEmail,
                ContactIdTimeType=model.ContactIdTimeType,
                ContactAuthLetterPicture=model.ContactAuthLetterPicture,
                ContactAuthLetter=model.ContactAuthLetter,
                ContactIdDocPeriodEnd=model.ContactIdDocPeriodEnd == DateTime.MinValue ? "" : model.ContactIdDocPeriodEnd.ToString("yyyy-MM-dd"),
                ContactIdDocPeriodBegin= model.ContactIdDocPeriodBegin == DateTime.MinValue ? "" : model.ContactIdDocPeriodBegin.ToString("yyyy-MM-dd"),

                ContactIdDocCopyBackPicture = model.ContactIdDocCopyBackPicture,
                ContactIdDocCopyBack = model.ContactIdDocCopyBack,

                ContactIdDocCopyPicture = model.ContactIdDocCopyPicture,
                ContactIdDocCopy = model.ContactIdDocCopy,
                ContactIdDocType = model.ContactIdDocType,
                //补充材料
                BusinessAdditionDesc = model.BusinessAdditionDesc,
                Qualifications = model.Qualifications,
                BusinessAdditionPics = model.BusinessAdditionPics,
               

            };
            return dto;
        }

        /// <summary>
        /// 京东聚合支付进件信息转换
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static JdaWhiteBillApplyMentInfoModel ConvertDto(this JdaShopApplyMentsInfo model)
        {
            if (model == null)
                return null;
            JdaWhiteBillApplyMentInfoModel dto = new JdaWhiteBillApplyMentInfoModel
            {
                MallId = model.MallId,
                RelateMchId=model.RelateMchId,
                ApplyType=model.ApplyType== Enum.ShopApplyType.Relate? Enum.ShopApplyType.Relate: Enum.ShopApplyType.Add,


                ShopId = model.ShopId,
                AccountId = model.AccountId,

                //商户信息
                FullName = model.FullName,
                //经营范围
                BusinessScope = model.BusinessScope,
                ShortName = model.ShortName,
                Industry = model.Industry,
                Province = model.Province,
                ProvinceCode = model.ProvinceCode ?? "",
                CityCode = model.CityCode ?? "",
                City = model.City,
                DistrictCode = model.DistrictCode ?? "",
                District = model.District,
                LinkPhone = model.LinkPhone,
                LinkMan = model.LinkMan,
                //联系人
                ContactPhoneNum = model.ContactPhoneNum,
                LinkManId = model.LinkManId,

                //店铺信息

                ShopName = model.ShopName,
                Address = model.Address,
                OneIndustry = model.OneIndustry,
                OneIndustryNum = model.OneIndustryNum ?? "",
                TwoIndustry = model.TwoIndustry,
                TwoIndustryNum = model.TwoIndustryNum ?? "",

                MobilePhone = model.MobilePhone,
                MapLng = model.MapLng,
                MapLat = model.MapLat,
                MapAddress = model.MapAddress,
                MicroBizType = model.MicroBizType,

                //企业信息
                CustomerType = model.CustomerType,
                BusinessLicenseNumber = model.BusinessLicenseNumber,
                MerchantName = model.MerchantName,
                LegalPerson = model.LegalPerson,
                PostalAddress = model.PostalAddress,
                BusinessTimeType = model.BusinessTimeType,
                BusinessBeginTime = model.BusinessBeginTime == DateTime.MinValue ? "" : model.BusinessBeginTime.ToString("yyyy-MM-dd"),
                BusinessEndTime = model.BusinessEndTime == DateTime.MinValue ? "" : model.BusinessEndTime.ToString("yyyy-MM-dd"),
                //组织机构代码证信息
                OrganizationCode = model.OrganizationCode,
                OrganizationTimeType = model.OrganizationTimeType,
                OrganizationBeginTime = model.OrganizationBeginTime == DateTime.MinValue ? "" : model.OrganizationBeginTime.ToString("yyyy-MM-dd"),
                OrganizationEndTime = model.OrganizationEndTime == DateTime.MinValue ? "" : model.OrganizationEndTime.ToString("yyyy-MM-dd"),
                //经营者/法人身份证信息
                CertificateType = model.CertificateType,
                CertificateCode = model.CertificateCode,
                CertificateName = model.CertificateName,
                IDCardTimeType = model.IDCardTimeType,
                CertificateStartDate = model.CertificateStartDate == DateTime.MinValue ? "" : model.CertificateStartDate.ToString("yyyy-MM-dd"),
                CertificateEndDate = model.CertificateEndDate == DateTime.MinValue ? "" : model.CertificateEndDate.ToString("yyyy-MM-dd"),

                //基本银行账户信息以及开户许可证
                BankAccountCertType = model.BankAccountCertType,
                BasicDepositAccountNum = model.BasicDepositAccountNum,
                AccountOpenLicense = model.AccountOpenLicense,

                //特殊证件信息
                CertType = model.CertType,
                CertNum = model.CertNum,

                //结算信息
                AccountType = model.AccountType,
                PrivateType = model.PrivateType,
                BankName = model.BankName,
                BankCode = model.BankCode ?? "",
                BankBranchName = model.BankBranchName,
                BankAccountName = model.BankAccountName,
                SettlerProvince = model.SettlerProvince,
                SettlerProvinceCode = model.SettlerProvinceCode ?? "",
                SettlerCityCode = model.SettlerCityCode ?? "",
                SettlerCity = model.SettlerCity,
                SettlerDistrictCode = model.SettlerDistrictCode ?? "",
                SettlerDistrict = model.SettlerDistrict,
                BankAccountNum = model.BankAccountNum,
                Phone = model.Phone,
                SettlerCertCode = model.SettlerCertCode,
                SettlerCertTimeType = model.SettlerCertTimeType,
                SettlerCertStartDate = model.SettlerCertStartDate == DateTime.MinValue ? "" : model.SettlerCertStartDate.ToString("yyyy-MM-dd"),
                SettlerCertEndDate = model.SettlerCertEndDate == DateTime.MinValue ? "" : model.SettlerCertEndDate.ToString("yyyy-MM-dd"),


                BusinessAdditionDesc = model.BusinessAdditionDesc,
                BusinessAdditionPics = model.BusinessAdditionPics,
                Qualifications = model.Qualifications,
                AddtionalApplyChannels = model.ApplyChannelList != null && model.ApplyChannelList.Count > 0 ? model.ApplyChannelList : new List<Enum.ApplyChannelType>(),
                ApplyChannelList=model.ApplyChannelList
            };
            return dto;
        }



        /// <summary>
        /// 京东聚合支付进件信息转换
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static JdaWhiteBillApplyMentInfoModel RelateConvertDto(this JdaShopApplyMentsInfo model)
        {
            if (model == null)
                return null;
            JdaWhiteBillApplyMentInfoModel dto = new JdaWhiteBillApplyMentInfoModel
            {
                //商户信息
                FullName = model.FullName,
                //经营范围
                BusinessScope = model.BusinessScope,
                ShortName = model.ShortName,
                Industry = model.Industry,
                Province = model.Province,
                ProvinceCode = model.ProvinceCode ?? "",
                CityCode = model.CityCode ?? "",
                City = model.City,
                DistrictCode = model.DistrictCode ?? "",
                District = model.District,
                LinkPhone = model.LinkPhone,
                LinkMan = model.LinkMan,
                //联系人
                ContactPhoneNum = model.ContactPhoneNum,
                LinkManId = model.LinkManId,

                //企业信息
                CustomerType = model.CustomerType,
                BusinessLicenseNumber = model.BusinessLicenseNumber,
                MerchantName = model.MerchantName,
                LegalPerson = model.LegalPerson,
                PostalAddress = model.PostalAddress,
                BusinessTimeType = model.BusinessTimeType,
                BusinessBeginTime = model.BusinessBeginTime == DateTime.MinValue ? "" : model.BusinessBeginTime.ToString("yyyy-MM-dd"),
                BusinessEndTime = model.BusinessEndTime == DateTime.MinValue ? "" : model.BusinessEndTime.ToString("yyyy-MM-dd"),
                //组织机构代码证信息
                OrganizationCode = model.OrganizationCode,
                OrganizationTimeType = model.OrganizationTimeType,
                OrganizationBeginTime = model.OrganizationBeginTime == DateTime.MinValue ? "" : model.OrganizationBeginTime.ToString("yyyy-MM-dd"),
                OrganizationEndTime = model.OrganizationEndTime == DateTime.MinValue ? "" : model.OrganizationEndTime.ToString("yyyy-MM-dd"),
                //经营者/法人身份证信息
                CertificateType = model.CertificateType,
                CertificateCode = model.CertificateCode,
                CertificateName = model.CertificateName,
                IDCardTimeType = model.IDCardTimeType,
                CertificateStartDate = model.CertificateStartDate == DateTime.MinValue ? "" : model.CertificateStartDate.ToString("yyyy-MM-dd"),
                CertificateEndDate = model.CertificateEndDate == DateTime.MinValue ? "" : model.CertificateEndDate.ToString("yyyy-MM-dd"),

                //基本银行账户信息以及开户许可证
                BankAccountCertType = model.BankAccountCertType,
                BasicDepositAccountNum = model.BasicDepositAccountNum,
                AccountOpenLicense = model.AccountOpenLicense,

                //特殊证件信息
                CertType = model.CertType,
                CertNum = model.CertNum,

                //结算信息
                AccountType = model.AccountType,
                PrivateType = model.PrivateType,
                BankName = model.BankName,
                BankCode = model.BankCode ?? "",
                BankBranchName = model.BankBranchName,
                BankAccountName = model.BankAccountName,
                SettlerProvince = model.SettlerProvince,
                SettlerProvinceCode = model.SettlerProvinceCode ?? "",
                SettlerCityCode = model.SettlerCityCode ?? "",
                SettlerCity = model.SettlerCity,
                SettlerDistrictCode = model.SettlerDistrictCode ?? "",
                SettlerDistrict = model.SettlerDistrict,
                BankAccountNum = model.BankAccountNum,
                Phone = model.Phone,
                SettlerCertCode = model.SettlerCertCode,
                SettlerCertTimeType = model.SettlerCertTimeType,
                SettlerCertStartDate = model.SettlerCertStartDate == DateTime.MinValue ? "" : model.SettlerCertStartDate.ToString("yyyy-MM-dd"),
                SettlerCertEndDate = model.SettlerCertEndDate == DateTime.MinValue ? "" : model.SettlerCertEndDate.ToString("yyyy-MM-dd"),


                BusinessAdditionDesc = model.BusinessAdditionDesc,
                BusinessAdditionPics = model.BusinessAdditionPics,
                Qualifications = model.Qualifications,
                AddtionalApplyChannels = model.ApplyChannelList != null && model.ApplyChannelList.Count > 0 ? model.ApplyChannelList : new List<Enum.ApplyChannelType>(),
                ApplyChannelList = model.ApplyChannelList
            };
            return dto;
        }
    }
}