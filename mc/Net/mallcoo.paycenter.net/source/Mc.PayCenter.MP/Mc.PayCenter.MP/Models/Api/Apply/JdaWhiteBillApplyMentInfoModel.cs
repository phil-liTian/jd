using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 京东聚合支付进件信息返回实体
    /// </summary>
    public class JdaWhiteBillApplyMentInfoModel
    {

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 进件渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 账户Id
        /// </summary>
        public long AccountId { get; set; }
        /// <summary>
        /// 申请状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }

        /// <summary>
        /// 商户进件状态
        /// </summary>
        public MerchantState MerchantStatus { get; set; }
        


        #region 商户信息

        /// <summary>
        /// 商户全称
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// 商户简称 
        /// </summary>
        public string ShortName { get; set; }

        /// <summary>
        /// 商户所属行业
        /// </summary>
        public string Industry { get; set; }

        /// <summary>
        /// 商户所属省市 
        /// </summary>
        public string Province { get; set; }
        /// <summary>
        /// 商户所属省市编码
        /// </summary>
        public string ProvinceCode { get; set; }

        /// <summary>
        /// 商户所属城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 商户所属城市编码
        /// </summary>
        public string CityCode { get; set; }

        /// <summary>
        /// 商户所属地区 
        /// </summary>
        public string District { get; set; }
        /// <summary>
        /// 商户所属地区编码
        /// </summary>
        public string DistrictCode { get; set; }

        /// <summary>
        /// 商户联系电话
        /// </summary>
        public string LinkPhone { get; set; }

        /// <summary>
        /// 商户联系人
        /// </summary>
        public string LinkMan { get; set; }

        /// <summary>
        /// 联系人手机号（商户联系人电话）
        /// </summary>
        public string ContactPhoneNum { get; set; }
        /// <summary>
        /// 联系人证件编号(商户联系人身份证号)
        /// </summary>
        public string LinkManId { get; set; }
        /// <summary>
        /// 经营范围
        /// </summary>
        public string BusinessScope { get; set; }

        #endregion

        #region 店铺信息

        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 店铺地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 店铺一级行业
        /// </summary>
        public string OneIndustry { get; set; }
        /// <summary>
        /// 店铺一级行业编码
        /// </summary>
        public string OneIndustryNum { get; set; }
        /// <summary>
        /// 店铺二级行业
        /// </summary>
        public string TwoIndustry { get; set; }
        /// <summary>
        /// 店铺二级行业编码
        /// </summary>
        public string TwoIndustryNum { get; set; }
        /// <summary>
        /// 店铺联系人手机号
        /// </summary>
        public string MobilePhone { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public string MapLng { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public string MapLat { get; set; }

        /// <summary>
        /// 店铺定位
        /// </summary>
        public string MapAddress { get; set; }
        /// <summary>
        /// 经营类型
        /// </summary>
        public JdAMicroBizType MicroBizType { get; set; }

        #endregion

        #region 结算信息

        /// <summary>
        /// 账户类型
        /// </summary>
        public JdAAccountType AccountType { get; set; }

        /// <summary>
        /// 对私账户归属
        /// </summary>
        public ApplyPrivateType PrivateType { get; set; }

        /// <summary>
        /// 银行名称（开户银行）
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 银行名称（开户银行）编码
        /// </summary>
        public string BankCode { get; set; }
        /// <summary>
        /// 银行支行名称(开会银行全称)
        /// </summary>
        public string BankBranchName { get; set; }

        /// <summary>
        /// 银行账户名称(开户名称)
        /// </summary>
        public string BankAccountName { get; set; }

        /// <summary>
        /// 商户所属省份
        /// </summary>
        public string SettlerProvince { get; set; }
        /// <summary>
        ///结算 商户所属省份编码
        /// </summary>
        public string SettlerProvinceCode { get; set; }
        /// <summary>
        /// 商户所属城市
        /// </summary>
        public string SettlerCity { get; set; }
        /// <summary>
        /// 结算商户所属城市编码
        /// </summary>
        public string SettlerCityCode { get; set; }
        /// <summary>
        /// 结算商户所属地区 
        /// </summary>
        public string SettlerDistrict { get; set; }
        /// <summary>
        /// 结算商户所属地区编码
        /// </summary>
        public string SettlerDistrictCode { get; set; }

        /// <summary>
        /// 银行账户卡号
        /// </summary>
        public string BankAccountNum { get; set; }

        /// <summary>
        /// 银行预留手机号
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 结算人身份证号
        /// </summary>
        public string SettlerCertCode { get; set; }
        /// <summary>
        /// 结算人身份证时间类型
        /// </summary>
        public ValidTimeType SettlerCertTimeType { get; set; }

        /// <summary>
        /// 结算人身份证开始时间
        /// </summary>
        public string SettlerCertStartDate { get; set; }
        /// <summary>
        /// 结算人身份证结束时间
        /// </summary>
        public string SettlerCertEndDate { get; set; }
        #endregion

        #region 企业信息

        /// <summary>
        /// 商户类型 
        /// </summary>
        public JdACustomerType CustomerType { get; set; }

        /// <summary>
        /// 营业执照证件注册号
        /// </summary>
        public string BusinessLicenseNumber { get; set; }
        /// <summary>
        /// 营业执照商户名称
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 经营者/法定代表人姓名
        /// </summary>
        public string LegalPerson { get; set; }
        /// <summary>
        /// 营业执照注册地址
        /// </summary>
        public string PostalAddress { get; set; }
        /// <summary>
        /// 营业期限类型
        /// </summary>
        public ValidTimeType BusinessTimeType { get; set; }

        /// <summary>
        /// 组织机构代码有效开始时间
        /// </summary>
        public string BusinessBeginTime { get; set; }

        /// <summary>
        /// 组织机构代码有效结束时间
        /// </summary>
        public string BusinessEndTime { get; set; }


        #endregion

        #region 经营者/法人证件
        /// <summary>
        /// 证件类型
        /// </summary>
        public JdACertificateType CertificateType { get; set; }

        /// <summary>
        /// 证件编号 
        /// </summary>
        public string CertificateCode { get; set; }
        /// <summary>
        /// 证件姓名
        /// </summary>
        public string CertificateName { get; set; }
        /// <summary>
        /// 法人证件有效期限类型
        /// </summary>
        public ValidTimeType IDCardTimeType { get; set; }

        /// <summary>
        /// 法人证件开始日期
        /// </summary>
        public string CertificateStartDate { get; set; }

        /// <summary>
        /// 法人证件结束日期
        /// </summary>
        public string CertificateEndDate { get; set; }
        #endregion

        #region 组织机构代码证信息
        /// <summary>
        /// 组织结构代码
        /// </summary>
        public string OrganizationCode { get; set; }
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


        #region 特殊证件信息

        /// <summary>
        /// 银行账户证件类型
        /// </summary>
        public BankAccountCertType BankAccountCertType { get; set; }
        /// <summary>
        /// 基本存款账户编号
        /// </summary>
        public string BasicDepositAccountNum { get; set; }
        /// <summary>
        /// 开户许可证
        /// </summary>
        public string AccountOpenLicense { get; set; }

        /// <summary>
        /// 特殊证书类型
        /// </summary>
        public JdASpecialCertType CertType { get; set; }
        /// <summary>
        /// 证书编号
        /// </summary>
        public string CertNum { get; set; }

        #endregion

        /// <summary>
        /// 附件列表	
        /// </summary>
        public List<AttachInfoDetail> AttachInfoList { get; set; }

        /// <summary>
        /// 补充说明	 
        /// </summary>
        public string BusinessAdditionDesc { get; set; }
        /// <summary>
        /// 特殊资质	 
        /// </summary>
        public List<JdaMultiplePictureInfo> Qualifications { get; set; }
        /// <summary>
        /// 补充材料	 
        /// </summary>
        public List<JdaMultiplePictureInfo> BusinessAdditionPics { get; set; }

        /// <summary>
        /// 原因说明
        /// </summary>
        public string ResonDesc { get; set; }
        /// <summary>
        /// 审核详情
        /// </summary>
        public List<ApplyMentOrderAuditDetail> AuditDetail { get; set; }

        /// <summary>
        /// 增开渠道
        /// </summary>
        public List<ApplyChannelType> AddtionalApplyChannels { get; set; }

        /// <summary>
        /// 已进件渠道
        /// </summary>
        public List<ApplyChannelType> ApplyChannelList { get; set; }
        #region 验证状态

        /// <summary>
        /// 白条验证状态
        /// </summary>
        public JdAVerifyState WhiteBillVerifyState { get; set; }

        /// <summary>
        /// 合利宝码付验证状态
        /// </summary>
        public JdAVerifyState HeLiQrVerifyState { get; set; }
        /// <summary>
        /// 合利宝Pos验证状态
        /// </summary>
        public JdAVerifyState HeLiPosVerifyState { get; set; }

        #endregion

        /// <summary>
        /// 进件类型
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
        /// <summary>
        ///商户进件类型
        /// </summary>
        public ShopApplyType ApplyType { get; set; }
        /// <summary>
        /// 关联商户Id
        /// </summary>
        public long RelateMchId { get; set; }
        /// <summary>
        /// 是否允许关联商户
        /// </summary>
        public bool IsAllowRelate { get; set; }


    }


    /// <summary>
    /// 多图片信息
    /// </summary>
    public class AttachInfoDetail
    {
        /// <summary>
        /// 图片地址
        /// </summary>
        public string PictureUrl { get; set; }

        /// <summary>
        /// 图片MediaId
        /// </summary>
        public JdAAttachType Type { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 类型名称
        /// </summary>
        public string Name { get; set; }
    }
}