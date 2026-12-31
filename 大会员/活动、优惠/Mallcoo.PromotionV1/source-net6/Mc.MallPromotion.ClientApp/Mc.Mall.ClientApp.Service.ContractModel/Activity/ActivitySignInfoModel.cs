using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{

    #region 报名入参

    /// <summary>
    /// 获取报名填写信息入参
    /// </summary>
    public class ActivitySignInfoRequest : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }
    }

    public class SessionKeyExistsRequest : RequestModel
    {
        /// <summary>
        /// 场次Key
        /// </summary>
        public string SessionKey { get; set; }
    }

    /// <summary>
    /// 活动报名入参
    /// </summary>
    public class ActivitySignRequest : RequestModel
    {
        /// <summary>
        ///所在商城ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///活动ID【必填】
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        ///活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 场次ID【多场次时必填】 兼容之前的数据暂时不动
        /// </summary>
        public string SessionID { get; set; }
        /// <summary>
        /// 选择报名的会员卡级ID-默认0
        /// </summary>
        public long MemberLevelCardTypeID { get; set; }

        /// <summary>
        /// 选择的场次信息集合
        /// </summary>
        public string ChoiseSessionList { get; set; }

        /// <summary>
        /// 选择的场次信息集合
        /// </summary>
        //public List<ActivitySessionV2Model> SessionList { get; set; }

        /// <summary>
        ///报名人手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime PromotionStartTime { get; set; }

        /// <summary>
        ///报名会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡 卡等级
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 报名信息
        /// </summary>
        public string SignUpInfo { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        public PromotionPayType PayType { get; set; }

        #region 不需要传入
        /// <summary>
        /// 支付完成跳转地址
        /// </summary>
        public string CompletePay_Url { get; set; }

        /// <summary>
        /// 支付地址
        /// </summary>
        public string Pay_Url { get; set; }

        /// <summary>
        /// 支付超时时间（单位：分钟）
        /// </summary>
        public int Pay_ExpireMintues { get; set; }
        /// <summary>
        /// 是否授权[默认未授权]
        /// </summary>
        public bool IsEmpower { get; set; } = true;
        #endregion
        /// <summary>
        /// 授权ApplyID
        /// </summary>
        public string AuthApplyID { get; set; }
        #region 实名认证
        /// <summary>
        /// 真实姓名填写值
        /// </summary>
        public string RealNameList { get; set; }
        #endregion

        #region 优惠核心
        /* /// <summary>
         /// 订单记录字段
         /// </summary>
         public string OrderRecord { get; set; }
         /// <summary>
         /// 使用RightID
         /// </summary>
         public string OrderRecordRightID { get; set; }*/
        /// <summary>
        /// 优惠金额 核销必传
        /// </summary>
        //public double Amount { get; set; }
        /// <summary>
        /// 多优惠--优惠核心
        /// </summary>
        public List<OrderRightModel> RightsList { get; set; }

        #endregion

        /// <summary>
        /// 参数【商户激励】
        /// </summary>
        public string TaskID { get; set; }
        /// <summary>
        /// 分享人ID
        /// </summary>
        public long ShareUserID { get; set; } = 0;

        /// <summary>
        /// 输入的验证码
        /// </summary>
        public string InputCode { get; set; }
        /// <summary>
        /// 验证码图片GUID
        /// </summary>
        public string ImageKeyword { get; set; }

        #region 滑块验证码
        /// <summary>
        /// 滑块验证token（客户端sdk获取）
        /// </summary>
        public string SlideVerifyToken { get; set; }
        /// <summary>
        /// 滑块会话ID（GetSlideSessionId返回）
        /// </summary>
        public string SlideSessionId { get; set; }
        /// <summary>
        /// 滑块应用ID
        /// </summary>
        public long SlideAppId { get; set; }
        /// <summary>
        /// 滑块场景ID
        /// </summary>
        public long SlideSceneId { get; set; }
        /// <summary>
        /// 客户端UserAgent
        /// </summary>
        public string SlideUserAgent { get; set; }
        /// <summary>
        /// 客户端类型
        /// </summary>
        public string SlideClientType { get; set; }
        #endregion

    }

    public class OrderRightModel
    {
        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 优惠项编号 非必填 该规则下具体优惠项唯一id，核销时使用
        /// </summary>
        public string RightsID { get; set; }

        /// <summary>
        /// 优惠项名称 必填 优惠项名称如（300积分抵扣xx元）；  缴费、快照页、详情页 优惠名称（如：商场补贴）；
        /// </summary>
        public string RightsName { get; set; }

        /// <summary>
        /// 优惠类型 必填 金额、时长
        /// 0=金额，1=时长
        /// </summary>
        public int RightsType { get; set; }

        /// <summary>
        /// 优惠时长 必填 金额时长至少二选一 金额单位分
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 优惠金额 必填 金额时长至少二选一 时长单位分钟
        /// </summary>
        public int Minutes { get; set; }

        public OrderRightModel()
        {
            RightsID = "";
            RightsName = "";
            RightsType = 0;
            Amount = 0;
            Minutes = 0;
        }
    }

    /// <summary>
    /// 报名时选择的场次信息
    /// </summary>
    public class ActivitySessionV2Model
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 场次次数
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 是否多场次周期
        /// </summary>
        public bool IsCycleSession { get; set; } = false;
    }

    /// <summary>
    /// 活动报名统计Model
    /// </summary>
    public class ActivityStaticModel
    {
        /// <summary>
        /// 统计ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 增加数量
        /// </summary>
        public int Count { get; set; }
    }
         

    /// <summary>
    /// 支付结果入参
    /// </summary>
    public class ActivityPayResultRequest : RequestModel
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 是否查询详细数据
        /// </summary>
        public int IsSearchDetail { get; set; } = 0;
    }
    #endregion

    #region 返回对象

    #region 返回需要填写的报名信息

    /// <summary>
    /// 报名需要填写数据
    /// </summary>
    public class ActivitySignInfoResponse : ResponseModel<ActivityRefunSignInfo> { }

    public class ActivityRefunSignInfo
    {
        /// <summary>
        /// 支付类型
        /// </summary>
        public PromotionPayType PromotionPayType { get; set; }

        /// <summary>
        /// 是否多场次
        /// </summary>
        public bool IsMultiSession { get; set; }

        /// <summary>
        /// 场次类型
        /// </summary>
        public PromotionSessionType SessionType { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 报名需要填写数据集合
        /// </summary>
        public List<ActivitySignInfoModel> SignInfoList { get; set; }
    }

    /// <summary>
    /// 报名需要填写数据
    /// </summary>
    public class ActivitySignInfoModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 默认选项值
        /// </summary>
        public List<OptionsRelationsCModel> OptionsRelationsCModel { get; set; }

        /// <summary>
        /// 字段类型
        /// </summary>
        public Enum.PromotionSignFieldType PromotionSignFieldType { get; set; }

        /// <summary>
        /// 中文说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 输入类型
        /// Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
        /// Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
        /// Number数字类型|9
        /// </summary>
        public Mc.Mall.Enum.MallCardFieldsType Type { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 占位提示
        /// </summary>
        public string PlaceHolder { get; set; }

        /// <summary>
        /// 字段最小长度，默认为0的时候不做判断
        /// </summary>
        public int MinLength { get; set; }

        /// <summary>
        /// 字段最大长度，默认为0的时候不做判断
        /// </summary>
        public int MaxLength { get; set; }

        /// <summary>
        /// 是否必选字段
        /// </summary>
        public bool IsMust { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 是否单选
        /// </summary>
        public bool IsSingleSelected { get; set; }

        /// <summary>
        /// 关联BasicData->ID
        /// </summary>
        public long RefID { get; set; }
    }


    #endregion
    
    #region 报名返回结果
    /// <summary>
    /// 报名返回
    /// </summary>
    public class ActivitySubmitSignInfoResponse : ResponseModel<ActivitySubmitSignInfoModel> { }

    /// <summary>
    /// 报名结果返回
    /// </summary>
    public class ActivitySubmitSignInfoModel
    {
        /// <summary>
        /// 报名结果
        /// </summary>
        public bool SignResult { get; set; }

        /// <summary>
        /// 是否需要审核
        /// </summary>
        public bool IsNeedAudit { get; set; }

        /// <summary>
        /// 是否需要积分
        /// </summary>
        public bool IsNeedDeduBonus { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }             

        /// <summary>
        /// 订单号
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 是否需要支付
        /// </summary>
        public bool IsNeedFee { get; set; }
        
        /// <summary>
        /// 支付地址
        /// </summary>
        public string PayUrl { get; set; }

        /// <summary>
        /// 订单ID集合
        /// </summary>
        public List<long> OrderIDList { get; set; }

        /// <summary>
        /// 场次ID集合
        /// </summary>
        public List<long> SessionIDList { get; set; }
        /// <summary>
        /// 是否需要支付金额，金额支付时有效【订单为需要金额支付但是优惠玩之后无须支付时返回false】
        /// </summary>
        public bool IsNeedPayAmount { get; set; } = true;
    }

    #endregion

    public class ActivityPayResultModelResponse: ResponseModel<ActivityPayResultModel> { }

    public class ActivityPayResultModel
    {
        /// <summary>
        /// 支付状态(1:支付成功；2:待支付；3:支付超时)
        /// </summary>
        public int PayState { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 支付地址
        /// </summary>
        public string PayUrl { get; set; }
        /// <summary>
        /// 报名的场次ID集合
        /// </summary>
        public string SignSessionID { get; set; }
    }

    #endregion


    #region 活动详细

    #region 活动详细入参
    /// <summary>
    /// 活动详细入参
    /// </summary>
    public class ActivityInfoRequest : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 使用版本【0、20220216优化前；1、禅道需求7765；】
        /// </summary>
        public int Version { get; set; } = 0;
        /// <summary>
        /// 是否查询主单信息
        /// </summary>
        public bool IsSearchParentOrder { get; set; } = false;
    }
    #endregion

    #region 活动报名返回实体

    public class ActivityInfoResponse:ResponseModel<ActivityInfoModel> { }

    /// <summary>
    /// 活动报名返回实体
    /// </summary>
    public class ActivityInfoModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public string OrderTypeName { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 场次名称
        /// </summary>
        public string SessionName { get; set; }


        /// <summary>
        /// 报名状态(1:报名成功[已报名]；2:报名失败[已取消]；3:待审核；4:报名审核驳回[新增];5:退款审核中[新增];6:退款审核驳回;)
        /// </summary>
        public int SignStatus { get; set; }
        
        /// <summary>
        /// 订单状态（1、待审核；2、待支付；3、已支付；4、已退款(金额支付)；5、退还失败；
        /// 6、订单关闭；7、已退还(积分支付);8、退还中；9、已退还(支持退款已退回),10、退款驳回(已支付),11、退款审核中）
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 未支付手动取消
        /// </summary>
        public bool IsNotPayToCancel { get; set; }

        /// <summary>
        /// 券是否已经使用
        /// </summary>
        public bool IsUseCoupon { get; set; }

        /// <summary>
        /// 券是否已过期
        /// </summary>
        public bool IsExpire { get; set; }

        /// <summary>
        /// 二维码
        /// </summary>
        public string CodeUrl { get; set; }
        
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 报名时间
        /// </summary>
        public DateTime SignDateTime { get; set; }

        /// <summary>
        /// 活动日期
        /// </summary>
        public DateTime ActivityDate { get; set; }
        
        /// <summary>
        /// 场次开始时间
        /// </summary>
        public DateTime SessionStartTime { get; set; }

        /// <summary>
        /// 场次结束时间
        /// </summary>
        public DateTime SessionEndTime { get; set; }

        /// <summary>
        /// 入场开始时间
        /// </summary>
        public DateTime ConsumeStartTime { get; set; }

        /// <summary>
        /// 入场结束时间
        /// </summary>
        public DateTime ConsumeEndTime { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单时间
        /// </summary>
        public DateTime OrderDateTime { get; set; }

        /// <summary>
        /// 订单过期时间
        /// </summary>
        public DateTime OrderExpireTime { get; set; }

        /// <summary>
        /// 服务器当前时间
        /// </summary>
        public DateTime CurrentTime { get; set; }

        /// <summary>
        /// 支付积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 实际支付金额
        /// </summary>
        public decimal ActualPayAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal BenefitAmout { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        public PromotionPayType PayType { get; set; }

        /// <summary> 
        /// 积分状态
        /// </summary>
        public PromotionBonusStatus BonusStatus { get; set; }

        /// <summary>
        /// 支付状态
        /// </summary>
        public PromotionPayState PayStatus { get; set; }

        /// <summary>
        /// 支付地址
        /// </summary>
        public string PayUrl { get; set; }
        /// <summary>
        /// 场次类型
        /// </summary>
        public PromotionSessionType SessionType { get; set; }

        /// <summary>
        /// 是否可以取消订单
        /// </summary>
        public bool IsCanCancelOrder { get; set; }

        #region V3
        /// <summary>
        /// 选择的场次信息集合
        /// </summary>
        public List<SessionComfirm> SessionComfirmList { get; set; }

        /// <summary>
        /// 报名的总场次
        /// </summary>
        public int ChoiseSessionCount { get; set; }
        #endregion

        /// <summary>
        /// 是否显示支持退款按钮
        /// </summary>
        public bool IsShowRefundBtn { get; set; }
        
        /// <summary>
        /// 退款驳回理由
        /// </summary>
        public string RefundReason { get; set; }
        /// <summary>
        /// 是否显示友情提示
        /// </summary>
        public bool IsShowRefundTips { get; set; } = false;

        /// <summary>
        /// 活动开始前多少小时
        /// </summary>
        public int CountDownHour { get; set; } = 0;

        /// <summary>
        /// 退款申请时间【支持退款】
        /// </summary>
        public string RefundApplyTime { get; set; }

        /// <summary>
        /// 退款完成时间【支持退款】
        /// </summary>
        public string RefundComplateTime { get; set; }
        /// <summary>
        /// 合单单号
        /// </summary>
        public string ParentOrder { get; set; }
        /// <summary>
        /// 子订单数量
        /// </summary>
        public int ItemOrderCount { get; set; }
        /// <summary>
        /// 审核驳回描述
        /// </summary>
        public string AuditRefundRemark { get; set; }

        /// <summary>
        /// 是否隐藏免费报名提示
        /// </summary>
        public bool IsHideFeeTip { get; set; }
        /// <summary>
        /// 报名信息
        /// </summary>
        public List<SignItem> SignItems { get; set; }
        /// <summary>
        /// 实名信息
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 证件号
        /// </summary>
        public string IDCard { get; set; }

        public ActivityInfoModel()
        {
            SignItems = new List<SignItem>();
        }

    }

    public class SignItem
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 对应值
        /// </summary>
        public string Value { get; set; }

        public SignItem() { }

        public SignItem(string title,string value) 
        { 
            Title = title;
            Value = value;
        }
    }

    #endregion

    #endregion

    #region 报名列表

    #region 入参
    public class ActivitySignListRequest:RequestModel
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 查询条件(0:全部；1:待审核；2:报名成功；3:报名失败；4:待支付)
        /// </summary>
        public int SearchType { get; set; }

        /// <summary>
        /// 第几页【默认查询第1页】
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数据【默认每页10条记录】
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int Version { get; set; } = 0;

        public ActivitySignListRequest()
        {
            SearchType = 0;
            PageIndex = 1;
            PageSize = 10;
        }


    }
    #endregion

    #region 出参
    /// <summary>
    /// 报名记录列表
    /// </summary>
    public class ActivitySignListResponse : ResponseModel<List<ActivitySignModel>> { }

    public class ActivitySignRecoredResponse :ResponseModel<ActivitySignRecord> { }

    /// <summary>
    /// 香港置地报名记录列表入参
    /// </summary>
    public class XGZDSignListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 列表类型（1：即将开始；2：活动记录）
        /// </summary>
        public int DataType { get; set; } = 1;

        /// <summary>
        /// 查询条件（0：全部；1：待支付；2：待审核；3：报名成功；4：已取消；5：已退款）
        /// </summary>
        public int SearchType { get; set; }

        /// <summary>
        /// 排序（1：默认排序；2：活动时间升序；3：活动时间降序）
        /// </summary>
        public int OrderField { get; set; } = 1;

        /// <summary>
        /// 第几页【默认查询第1页】
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页数据【默认每页10条记录】
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    /// <summary>
    /// 香港置地报名记录列表出参
    /// </summary>
    public class XGZDSignListResponse : ResponseModel<XGZDActivitySignRecord> { }

    public class XGZDActivitySignRecord
    {
        /// <summary>
        /// 是否支持开票
        /// </summary>
        public bool IsSupportBilling { get; set; }

        /// <summary>
        /// 报名列表
        /// </summary>
        public List<XGZDActivitySignModel> SignList { get; set; }
    }

    public class XGZDActivitySignModel : ActivitySignModel
    {
        /// <summary>
        /// 场次日期（yyyyMMdd 整数）
        /// </summary>
        public int SessionDay { get; set; }

        /// <summary>
        /// 活动场次开始时间（精确到分钟；历史订单可能为空）
        /// </summary>
        public DateTime? ActivitySessionStartTime { get; set; }

        /// <summary>
        /// 香港置地列表状态（1：待支付；2：待审核；3：报名成功；4：已取消；5：已退款）
        /// </summary>
        public int RecordStatus { get; set; }
    }

    public class ActivitySignRecord
    {
        /// <summary>
        /// 是否支持开票
        /// </summary>
        public bool IsSupportBilling { get; set; }
        /// <summary>
        /// 报名列表
        /// </summary>
        public List<ActivitySignModel> SignList { get; set; }
    }

    public class ActivitySignModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? ExpireTime { get; set; }

        /// <summary>
        /// 服务器当前时间
        /// </summary>
        public DateTime CurrentTime { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }
        
        /// <summary>
        /// 付款类型
        /// </summary>
        public PromotionPayType PayType { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double PayBonus { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double PayAmount { get; set; }

        /// <summary>
        /// 报名状态(1:报名成功；2:报名失败；)
        /// </summary>
        public int SignStatus { get; set; }

        /// <summary>
        /// 订单状态（1、待支付；2、待审核[活动待审核]；3、报名成功；4、报名失败；5、订单关闭(审核不通过);6、订单关闭；
        /// 7、退款待审核;8、退款审核驳回）
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperationTime { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 退款申请时间【支持退款】
        /// </summary>
        public string RefundApplyTime { get; set; }

        /// <summary>
        /// 退款完成时间【支持退款】
        /// </summary>
        public string RefundComplateTime { get; set; }
        /// <summary>
        /// 场次是否可修改
        /// </summary>
        public bool CanChange { get; set; } = false;
        /// <summary>
        /// 已修改次数
        /// </summary>
        public int ChangeQuantity { get; set; } = 0;
        /// <summary>
        /// 实际支付金额
        /// </summary>
        public decimal ActualPayAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal BenefitAmout { get; set; }
    }

    #endregion

    #endregion

    #region extends
    public class ActivityExtendModel
    {
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 订单单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public string ActID { get; set; }
    }
    #endregion


}
