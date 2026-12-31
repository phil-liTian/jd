using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 京东聚合支付进件信息表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JdaShopApplyMentsInfo : IAutoIncr<long>
    {
        /// <summary>
        ///主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 账户Id
        /// </summary>
        public long AccountId { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string CustomerNum { get; set; }

        /// <summary>
        /// 店铺编号
        /// </summary>
        public string ShopNum { get; set; }
        /// <summary>
        /// 结算商户号
        /// </summary>
        public string SettleNum { get; set; }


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
        /// 电子邮箱
        /// </summary>
        public string Email { get; set; }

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
        /// 定位地址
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
        /// 商户所属省份编码
        /// </summary>
        public string SettlerProvinceCode { get; set; }
        /// <summary>
        /// 商户所属城市
        /// </summary>
        public string SettlerCity { get; set; }
        /// <summary>
        /// 商户所属城市编码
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SettlerCertStartDate { get; set; }
        /// <summary>
        /// 结算人身份证结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SettlerCertEndDate { get; set; }
        /// <summary>
        /// 起结金额
        /// </summary>
        public string SettleAmount { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        public List<JdAPayBankInfo> PayBankList { get; set; }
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BusinessBeginTime { get; set; }

        /// <summary>
        /// 组织机构代码有效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BusinessEndTime { get; set; }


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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CertificateStartDate { get; set; }

        /// <summary>
        /// 法人证件结束日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CertificateEndDate { get; set; }
        #endregion

        #region 认证人员即超级管理员信息
        /// <summary>
        /// 联系人手机号
        /// </summary>
        public string ContactPhoneNum { get; set; }

        /// <summary>
        /// 联系人证件编号
        /// </summary>
        public string LinkManId { get; set; }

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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrganizationBeginTime { get; set; }

        /// <summary>
        /// 组织机构代码有效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrganizationEndTime { get; set; }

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
        /// 商户账号类型
        /// </summary>
        public MerchantAccountType MerchantAccountType { get; set; }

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
        /// 是否保单确认
        /// </summary>
        public bool IsConFirmed { get; set; }
        /// <summary>
        /// 确认结果
        /// </summary>
        public string ConFirmResult { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建者姓名
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建者ID
        /// </summary>
        public long CreateUserId { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdatorId { get; set; }
        /// <summary>
        /// 是否已删除
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 进件渠道
        /// </summary>
        public List<PayChannel> ApplyChannels { get; set; }
        /// <summary>
        /// 增开渠道
        /// </summary>
        public List<ApplyChannelType> ApplyChannelList { get; set; }
        /// <summary>
        ///商户进件类型
        /// </summary>
        public ShopApplyType? ApplyType { get; set; }
        /// <summary>
        /// 关联商户Id
        /// </summary>
        public long RelateMchId { get; set; }

        /// <summary>
        /// 是否已关联成功
        /// </summary>
        public bool IsRelated { get; set; }

    }

    /// <summary>
    /// 多图片信息
    /// </summary>
    public class JdaMultiplePictureInfo
    {
        /// <summary>
        /// 图片地址
        /// </summary>
        public string PictureUrl { get; set; }
        /// <summary>
        /// 附件编号
        /// </summary>
        public string AttachNum { get; set; }
        /// <summary>
        /// 附件类型
        /// </summary>
        public JdAAttachType AttachType { get; set; }
    }

    /// <summary>
    /// 支付类型
    /// </summary>
    public class JdAPayBankInfo
    {
        /// <summary>
        /// 银行编号
        /// </summary>
        public string Num { get; set; }

        /// <summary>
        /// 费率
        /// </summary>
        public string Rate { get; set; }
    }
}
