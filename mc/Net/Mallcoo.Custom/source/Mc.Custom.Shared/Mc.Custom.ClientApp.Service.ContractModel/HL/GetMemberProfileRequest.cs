using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{

    #region 恒隆会员信息Request
    public class GetMemberProfileRequest : BusinessSourceModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string CheckMemberKey { get; set; }

        /// <summary>
        /// 用户 Openid
        /// </summary>
        public string OpenID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{CheckMemberKey}";
        }
    }

    /// <summary>
    /// 个人中心
    /// </summary>
    public class GetMemberProfileResponse : ResponseModel<GetMemberProfileModel>
    {

    }
    /// <summary>
    /// 个人中心
    /// </summary>
    public class GetMemberProfileModel
    {
        public Memberprofile MemberProfile { get; set; }//会员信息
        public List<MemberCardLevelModel> MemberCardList { get; set; }
        public int MemberType { get; set; }//会员类型
        public int ReturnCode { get; set; }//返回代码
        public string ReturnMessage { get; set; }//返回信息
        public string ReturnTime { get; set; }//返回时间
        public MallcooMallCardInfo mallcard { get; set; }
    }
    /// <summary>
    /// Mallcoo 会员开卡信息
    /// </summary>
    public class MallcooMallCardInfo
    {
        //
        // 摘要:
        //     主键
        public long ID { get; set; }

        //
        // 摘要:
        //     异步卡开失败状态码(7:超时，1成功，其他是失败)
        public int SyncState { get; set; }

        //
        // 摘要:
        //     异步卡开失败状态码(7:超时，1成功，其他是失败)
        public int SyncErrCode { get; set; }

        //
        // 摘要:
        //     异步开卡提示
        public string SyncMsg { get; set; }

    }

    public class Memberprofile
    {
        public string FirstName { get; set; }//中文名字 Mallcoo调用时不返回此字段
        public string FullName { get; set; }//中文姓名
        //public object FirstNameEN { get; set; }//英文名字 Mallcoo调用时不返回此字段。
        //public string FullNameEN { get; set; }//英文姓名 Mallcoo调用时不返回此字段。查询结果为潜客时不返回。
        public string BirthYear { get; set; }//生日年 格式：yyyy。Mallcoo调用时不返回此字段。查询结果为潜客时不返回。
        public string BirthMonth { get; set; }//生日月 格式：MM，值的范围01-12。Mallcoo调用时不返回此字段。查询结果为潜客时不返回。
        public string BirthDay { get; set; }//生日日格式：dd，值的范围01-31。Mallcoo调用时不返回此字段。查询结果为潜客时不返回。
        //public string Email { get; set; }//电子邮箱
        public string CountryCode { get; set; }//国家编号
        public string ProvinceId { get; set; }//省市直辖市编号
        public string CityId { get; set; }//城市编号
        public object DetailedAddress { get; set; }//详细地址
        //public object PostalCode { get; set; }//邮政编码
        public string LastConsume { get; set; }//最近一次消费日期
        public string TierName { get; set; }//会员等级名称
        public string TierCode { get; set; }//会员等级编码
        public int MallId { get; set; }//商场编号
        public string DigitalCardNumber { get; set; }//会员卡号 会员数字卡片的卡号。查询结果为潜客时不返回。
        public string MemberCode { get; set; }//会员编号 CRM系统中会员的唯一标识。如果是潜客，则返回潜客的主键（Guid类型），后期潜客有编码时，替换为编码。
        public object LastName { get; set; }//中文姓名
        //public object LastNameEN { get; set; }//英文姓氏
        public int Gender { get; set; }//性别 查询结果为潜客时不返回
        //public int Salutation { get; set; }//称呼 查询结果为潜客时不返回。
        //public int MainContactLanguage { get; set; }//首选通信语言
        public int AccountStatus { get; set; }//账号状态
        public int AvailablePoints { get; set; }//可用积分

        public decimal UpgradeValue { get; set; }//升级差额

        public int UpgradePoint { get; set; }//升级所需积分

        public decimal KeepTierValue { get; set; }//保级差额

        public decimal CurrentTierConsume { get; set; } //升级累计消费
        public string ValidityPeriod { get; set; }//当前等级有效期
        //public string EnrollmentDate { get; set; }//入会日期
        //public bool AllowContact { get; set; }
        public string PhoneCountryCode { get; set; }//国家电话代码
        public string MobileNumber { get; set; }//手机号码

        //public bool AllowMallPromotion { get; set; }//同意接收商场推广信息
        //public bool AllowPartnerPromotion { get; set; }//同意接收合作伙伴的推广信息
        public int PreMemberStatus { get; set; }//准会员审批状态 	PreMemberStatus
        public string CSName { get; set; } //客服姓名    string
        public string CSTelNo { get; set; }//客服电话 string

        public string NextTierCode { get; set; }//下一等级编码
        public string NextTierName { get; set; }//下一等级名称

        public bool IsComplete { get; set; } //资料是否完善

    }

    //
    public class MemberCardLevelModel
    {
        //
        // 摘要:
        //     会员卡等级 [0~10 数字越大等级越高]
        public int CardLevel { get; set; }
        //
        // 摘要:
        //     第三方卡关联代码
        public string Code { get; set; }
        //
        // 摘要:
        //     主键
        public long ID { get; set; }

        public string Photo { get; set; }
        //
        // 摘要:
        //     会员卡名称
        public string Title { get; set; }
    }


    #endregion

    #region 恒隆2.26.注册准会员
    /// <summary>
    /// 恒隆2.26.注册准会员
    /// </summary>
    public class RegisterPreMemberRequest : BusinessSourceModel, ISearchKey
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 语言代码
        /// </summary>
        public int LangId { get; set; } = 2052;//
        /// <summary>
        /// 国家电话代码
        /// </summary>
        public int PhoneCountryCode { get; set; } = 86;//
        /// <summary>
        /// 手机号码
        /// </summary>
        public string MobileNumber { get; set; }//
        /// <summary>
        /// 电子邮箱
        /// </summary>
        public string Email { get; set; }//
        /// <summary>
        /// 姓
        /// </summary>
        public string FirstName { get; set; }
        /// <summary>
        /// 名
        /// </summary>
        public string LastName { get; set; }
        /// <summary>
        /// 证件类型
        /// 100000000	中国大陆居民身份证
        /// 100000001	港澳通行证
        /// 100000002	护照
        /// 100000003	香港居民身份证
        /// 100000004	军官证
        /// 100000005	其他    
        /// </summary>
        public int CertificateType { get; set; }//
        /// <summary>
        /// 证件号码
        /// </summary>
        public string CertificateCode { get { if (CertificateType == 0) { return null; }return certificatecode; } set { certificatecode = value; } }//
        private string certificatecode;
        /// <summary>
        /// 性别
        /// </summary>
        public int Gender { get; set; }
        /// <summary>
        /// 生日
        /// </summary>
        public string BirthDate { get; set; }
        /// <summary>
        /// 同意接收商场推广信息
        /// </summary>
        public bool AllowMallPromotion { get; set; }
        /// <summary>
        /// 同意接收合作伙伴的推广信息
        /// </summary>
        public bool AllowPartnerPromotion { get; set; }
        /// <summary>
        /// 常住地国家
        /// </summary>
        public string Country { get; set; }
        /// <summary>
        /// 常住地省份 Province
        /// </summary>
        public string Province { get; set; }
        /// <summary>
        /// 常住地城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string Districts { get; set; }
        /// <summary>
        /// 是否走标准开卡流程
        /// </summary>
        public bool OpenCard { get; set; }

        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }


        /// <summary>
        /// 数据来源
        /// </summary>
        public int DataSource { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{MobileNumber}";
        }

    }

    /// <summary>
    /// 注册准会员
    /// </summary>
    public class RegisterPreMemberResponse : ResponseModel<RegisterPreMemberModel>
    {

    }

    public class RegisterPreMemberModel
    {
        public int ReturnCode { get; set; }
        public string ReturnMessage { get; set; }
        public string ReturnTime { get; set; }
        public int ExistMember { get; set; }
        public string MemberCode { get; set; }
    }

    #endregion

    #region 恒隆 发送短信验证码

    /// <summary>
    /// 恒隆 发送短信验证码
    /// </summary>
    public class SendMobileMessageRequest : RequestModel
    {
        public string AppId { get; set; }
        public string LangId { get; set; }
        public long MallId { get; set; }
        public string PhoneCountryCode { get; set; } = "86";
        public string MobileNumber { get; set; }
        public string MessageText { get; set; }
    }

    /// <summary>
    /// 发送短信验证码
    /// </summary>
    public class SendMobileMessageResponse : ResponseModel<SendMobileMessageModel>
    {

    }

    public class SendMobileMessageModel
    {
        public int ReturnCode { get; set; }
        public string ReturnMessage { get; set; }
        public string ReturnTime { get; set; }
    }

    #endregion

    #region 恒隆2.28.自助创建交易记录

    public class SelfCreateTransactionRequest : RequestModel, ISearchKey
    {
        public long mid { get; set; }
        public long UID { get; set; }

        //100000000	上海恒隆广场
        //100000001	上海港汇恒隆广场
        //100000002	沈阳市府恒隆广场
        //100000003	沈阳皇城恒隆广场
        //100000004	无锡恒隆广场
        //100000005	济南恒隆广场
        //100000006	天津恒隆广场
        //100000007	大连恒隆广场
        public int MallId { get; set; }//商场编号
        public string LangId { get; set; } = "2052";//语言代码
        public string PhoneCountryCode { get; set; } = "86";//国家电话代码
        public string MobileNumber { get; set; }//手机号码
        public string TransactionDate { get; set; }//消费日期
        public float TransactionAmount { get; set; }//消费金额
        public string TenantCode { get; set; }//商户编号
        public string ReceiptNo { get; set; }//小票编号
        public string InvoiceNo { get; set; }//发票编号
        public int TransactionUsage { get; set; } = 100000001;//交易用途

        public string GetSearchKey()
        {
            return $"mid:{mid},mobile:{MobileNumber}";
        }
    }


    public class QRSelfCreateTransactionRequest : RequestModel, ISearchKey
    {
        public long mid { get; set; }
        public long UID { get; set; }
        public string MallId { get; set; }//商场编号
        //public string LangId { get; set; } = "2052";//语言代码
        //public string PhoneCountryCode { get; set; } = "86";//国家电话代码
        public string MobileNumber { get; set; }//手机号码
        public string QRCodeContent { get; set; }//
        public int TransactionUsage { get; set; } = 100000001;//交易用途

        public string GetSearchKey()
        {
            return $"mid:{mid},mobile:{MobileNumber}";
        }
    }

    public class SelfCreateTransactionResponse : ResponseModel<SelfCreateTransactionModel>
    {

    }

    public class SelfCreateTransactionModel
    {
        public int ReturnCode { get; set; }
        public string ReturnMessage { get; set; }
        public string ReturnTime { get; set; }
        public string TransactionCode { get; set; }

    }

    #endregion


    #region 恒隆 2.29.上传交易图片
    public class UploadTransactionImageRequest : RequestModel,ISearchKey
    {
        public long mid { get; set; }

        public string MallId { get; set; }//商场编号
        public string LangId { get; set; } = "2052";//语言代码
        public string TenantCode { get; set; }//商户编号
        public string ReceiptNo { get; set; }//小票编号
        public string InvoiceNo { get; set; }//发票编号
        public string TransactionCode { get; set; }//交易记录编号
        public Imagefile[] ImageFile { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{mid}";
        }

    }

    public class Imagefile
    {
        public string ImageName { get; set; }
        public string ImageData { get; set; }
        public string ImageUrl { get; set; }
    }

    public class UploadTransactionImageResponse : ResponseModel<UploadTransactionImageModel>
    {

    }

    public class UploadTransactionImageModel
    {
        public int ReturnCode { get; set; }
        public string ReturnMessage { get; set; }
        public string ReturnTime { get; set; }
        public Uploadedimagefile[] UploadedImageFile { get; set; }
    }
    public class Uploadedimagefile
    {
        public string ImageId { get; set; }
    }

    #endregion


    #region 恒隆2.31 查询商户
    public class GetTenantsRequest : RequestModel,ISearchKey
    {
        public long mid { get; set; }

        public string MallId { get; set; }//商场编号
        public string LangId { get; set; } = "2052";//语言代码
        public OrderField OrderField { get; set; }//":"TenantName",
        public string OrderType { get; set; } = "ASC";
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 50;

        public string GetSearchKey()
        {
            return $"mid:{mid}";
        }

    }
    public class OrderField
    {
        public string TenantCode { get; set; }//商户编号
        public string TenantName { get; set; }//商户名称
    }

    public class GetTenantsResponse : ResponseModel<GetTenantsModel>
    {

    }

    public class GetTenantsModel
    {
        public int RecordCount { get; set; }
        public Tenantlist[] TenantList { get; set; }
        public int ReturnCode { get; set; }
        public string ReturnMessage { get; set; }
        public string ReturnTime { get; set; }
    }

    public class Tenantlist
    {
        public string TenantCode { get; set; }
        public string TenantName { get; set; }
        //public string Floor { get; set; }
        //public string RoomNumber { get; set; }
        public bool SmartPosTenant { get; set; }
        public bool MallcooTenant { get; set; }

    }

    #endregion

    #region 恒隆 查询 国家代码

    public class GetCountryCodeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// //商场编号
        /// </summary>
        public string MallID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }

    }

    public class GetCountryCodeResponse : ResponseModel<List<GetCountryCodeModel>>
    {

    }

    public class GetCountryCodeModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 国家名称
        /// </summary>
        public string Name { get; set; }

        ///// <summary>
        ///// 国家名称 繁体
        ///// </summary>
        //public string FName { get; set; }

        ///// <summary>
        ///// 国家名称 英文
        ///// </summary>
        //public string EName { get; set; }

        /// <summary>
        /// 电话代码
        /// </summary>
        public string PhoneCode { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    public class GetLongPictureRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }//商场编号
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }

    }

    public class GetLongPictureResponse : ResponseModel<List<LongPictureModel>>
    {

    }

    public class LongPictureModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户logo
        /// </summary>
        public string ShopLogo { get; set; }

        /// <summary>
        /// 商户楼层铺位号
        /// </summary>
        public string ShopDoorNo { get; set; }

        /// <summary>
        /// 展示标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 外部链接
        /// </summary>
        public string OuterLinkUrl { get; set; }

        /// <summary>
        /// 展示时间
        /// </summary>
        public DateTime? ShowTimeStart { get; set; }

        /// <summary>
        /// 展示时间
        /// </summary>
        public DateTime? ShowTimeEnd { get; set; }

        /// <summary>
        /// 展示图片
        /// </summary>
        public string Photo { get; set; }

    }

    #endregion

    #region 武汉恒隆拉新活动 返回值

    public class GetQROpenCardActivityRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// //商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 二维码数据
        /// </summary>
        public string QRData { get; set; }

        /// <summary>
        /// 二维码类型 1:单码模式，0:一人一码
        /// </summary>
        public int Type { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},qr:{QRData}";
        }

    }

    public class GetQROpenCardActivityResponse : ResponseModel<QROpenCardActivityModel>
    {

    }

    public class QROpenCardActivityModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActivityName { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 活动背景logo
        /// </summary>
        public string BGImage { get; set; }

        /// <summary>
        /// 展示标题
        /// </summary>
        public string Title { get; set; }


    }

    #endregion


    #region 恒隆 自定义配置
    public class CommonConfigResponseData
    {
        public string TicketPictureCert { get; set; }
        public List<CommonConfigMall> HengLongGroup { get; set; }
        public List<CommonConfigTier> TierList { get; set; }
    }

    public class CommonConfigMall
    {
        public int MallID { get; set; }
        public string MallName { get; set; }
        public int MallCode { get; set; }
    }

    public class CommonConfigTier
    {
        public string TierCode { get; set; }
        public string TierName { get; set; }
    }
    #endregion

}