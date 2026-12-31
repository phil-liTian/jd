using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.ContractModel
{
    public class StandardRightsModel
    {
    }
    /// <summary>
    /// 查询的结果
    /// </summary>
    public class RightsRuleModel
    {
        /// <summary>
        /// 优惠规则类型，（商场优惠：0，商户优惠：1，计费：2）
        /// </summary>
        public int RuleShowType { get; set; }

        /// <summary>
        /// 优惠规则名称 必填 优惠规则的总体名称（如停车券、积分抵扣）
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        /// 优惠规则弹窗提示 非必填 有列表弹窗时有效，展示提示语
        /// </summary>
        public string PanelTips { get; set; }

        /// <summary>
        /// 优惠规则列表提示 非必填 有列表弹窗时有效，在缴费订单列表中显示
        /// </summary>
        public string ListTips { get; set; }

        /// <summary>
        /// 优惠规则展示状态 必填 当前用户该优惠规则展示or不展示，不展示时不显示该优惠规则 ,true为展示
        /// </summary>
        public bool IsShow { get; set; }

        /// <summary>
        /// 优惠规则使用状态 必填 当前用户可用or不可用，不可用时该优惠规则不可选 true为可用
        /// </summary>
        public bool Status { get; set; }

        /// <summary>
        /// 优惠展示类型 必填 勾选、列表单选、列表多选
        /// 0=勾选，1=列表单选，2=列表多选
        /// </summary>
        public int ShowType { get; set; }

        /// <summary>
        /// 多选数量上限 非必填、列表多选时有效 最多多选的数量上限
        /// 0=为不限制
        /// </summary>
        public int SelectedMaxCount { get; set; }

        /// <summary>
        /// 优惠细项列表
        /// </summary>
        public List<RightsModel> RightsList { get; set; }

        ///// <summary>
        ///// 显示顺序 1,2,3,4...排列
        ///// </summary>
        //public int DisplayOrder { get; set; }

        /// <summary>
        /// 是否选中     ----更改为智选项，与原字段合用 edit by wulefu 2020-01-07
        /// </summary>
        [Obsolete]
        public bool Checked { get; set; }

        /// <summary>
        /// 需要多个优惠 为0不限制 （影院：场次券可能需要2张才能抵扣）
        /// </summary>
        public int NeedMany { get; set; }

        #region 优惠核心2.0增加

        /// <summary>
        /// 优惠规则类型，默认0， 0表示优惠，1表示计费，2表示资格
        /// </summary>
        public int DiscountType { get; set; }

        /// <summary>
        /// 是否高亮  计费型-使用字段
        /// </summary>
        public bool IsHighLight { get; set; }

        /// <summary>
        /// 是否使用0元限制，true=生效，false=不生效  配合ZeroType、ZeroParams使用
        /// 逻辑要点 ：
        ///1. 将所有优惠项倒序排列
        ///2. 移除超过上限的优惠项
        ///3. 筛选出所有超过实付金额的优惠项，排除最后一档，后移除这些优惠项
        /// </summary>
        public bool IsZeroLimit { get; set; }

        /// <summary>
        /// 0元限制策略
        /// </summary>
        public int ZeroType { get; set; }

        /// <summary>
        /// 0元限制传入的参数,配合ZeroType使用
        /// </summary>
        public string ZeroParams { get; set; }

        /// <summary>
        /// 是否使用智能选择 true=是，false=不是,搭配IntellegentType\IntellegentParams值
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 1=选择第一个优惠项 2=倒序单选列表优选 3=列表多选贪婪算法优选
        /// </summary>
        public int IntellegentType { get; set; }

        /// <summary>
        /// 搭配IntellegentType使用，传递相应的参数给算法
        /// </summary>
        public string IntellegentParams { get; set; }

        #endregion

        #region 资格优惠增加

        /// <summary>
        /// 可使用次数
        /// </summary>
        public long? ZgCanUseCount { get; set; }

        /// <summary>
        /// 已使用次数
        /// </summary>
        public long? ZgHasUsedCount { get; set; }

        #endregion

        /// <summary>
        /// 优惠项具体 优惠类型
        /// 车场项目使用： 填写数值，(1）积分类型；(2）券类型；(3）权益类型；(4）消费优惠类型；(5）其他
        /// </summary>
        public int DiscountDetailType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public RightsRuleModel()
        {
            IsShow = false;
            Status = true;
            ShowType = 0;
            SelectedMaxCount = 0;
            RightsList = new List<RightsModel>();
            //DisplayOrder = 11;
            //Checked = false;

            //优惠核心2.0默认选择
            DiscountType = 0;
            IsZeroLimit = false;
            ZeroType = 0;
            ZeroParams = "";
            IsIntellegent = false;
            IntellegentParams = "";
            IntellegentType = 0;
            RuleShowType = 0;
        }
    }

    /// <summary>
    /// 优惠细项
    /// </summary>
    public class RightsModel
    {
        /// <summary>
        /// 优惠规则类型，（商场优惠：0，商户优惠：1，计费：2）
        /// </summary>
        public int RuleShowType { get; set; }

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
        /// 0=金额，1=时长 (影院：2=兑换券)
        /// </summary>
        public int RightsType { get; set; }

        /// <summary>
        /// 优惠时长 必填 金额时长至少二选一 金额单位分
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 补差金额
        /// </summary>
        public int AllowanceAmount { get; set; }

        /// <summary>
        /// 优惠金额 必填 金额时长至少二选一 时长单位分钟
        /// </summary>
        public int Minutes { get; set; }

        /// <summary>
        /// 优惠门槛值
        /// </summary>
        public int? ThresholdAmount { get; set; }

        /// <summary>
        /// 选项 智选
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 优惠项具体 优惠类型
        /// 车场项目使用： 填写数值，(1）积分类型；(2）券类型；(3）权益类型；(4）消费优惠类型；(5）其他
        /// </summary>
        public int DiscountDetailType { get; set; }


        public RightsModel()
        {
            RightsID = "";
            RightsName = "";
            RightsType = 0;
            Amount = 0;
            Minutes = 0;
            IsIntellegent = false;
        }
    }

    /// <summary>
    /// 优惠限制实体
    /// </summary>
    public class DiscountLimitModel
    {
        /// <summary>
        /// 互斥组
        /// </summary>
        public List<MutexModel> MutexList { get; set; }

        /// <summary>
        /// 上限组
        /// </summary>
        public List<UpperLimitModel> UpperList { get; set; }
    }

    /// <summary>
    /// 互斥项 比如2、4、6之间互斥
    /// </summary>
    public class MutexModel
    {
        public List<string> OrderRecordList { get; set; }
    }

    /// <summary>
    /// 上限项 比如 OrderRecord2 + OrderRecord4 < 8元
    /// </summary>
    public class UpperLimitModel
    {
        public List<string> OrderRecordList { get; set; }
        public int UpperAmount { get; set; } 
    }


    public class GetStandardRightsResponse : ResponseModel<RightsRuleModel>
    {

    }

    public class DiscountRuleModel: RequestModel
    {
        //public long _MappingMid { get; set; }

        /// <summary>
        /// DiscountService 名称
        /// </summary>
        public string _ServiceName { get; set; }
    }

    public class GetStandardRightsRequest : DiscountRuleModel, ISearchKey
    {
        #region 商场信息
        public long MallID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int BusiType { get; set; }

        /// <summary>
        /// 对于ID
        /// </summary>
        public string BusiID { get; set; }

        
        #endregion


        #region 用户信息 会员信息传这么详细的原因是不用再去第三方查会员，减少查询时间

        /// <summary>
        /// 猫酷会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 会员等级-第三方编号
        /// </summary>
        public string CardCode { get; set; }

        /// <summary>
        /// 积分（当前可用的）只有积分权益使用，需要传入
        /// </summary>
        public double Bonus { get; set; }
        #endregion

        #region 车场冗余订单相关信息

        /// <summary>
        /// 总停车费
        /// </summary>
        public long OrderId { get; set; }

        public long ParkID { get; set; }

        #endregion

        /// <summary>
        /// 应付金额
        /// </summary>
        public double NeedPayAmount { get; set; }
        /// <summary>
        /// 停车时长 只有积分权益使用，需要传入
        /// 定制也使用
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 优惠名称
        /// </summary>
        public string DiscountName { get; set; }

        /// <summary>
        /// 优惠项具体 优惠类型
        /// 车场项目使用： 填写数值，(1）积分类型；(2）券类型；(3）权益类型；(4）消费优惠类型；(5）其他
        /// </summary>
        public int DiscountDetailType { get; set; }

        /// <summary>
        /// 扩展字段 {"PlateNo":"","FeeId":""}
        /// </summary>
        public string ExtendFields { get; set; }

        #region 影院相关
        public long ShopID { get; set; }
        public int BuyCount { get; set; }
        #endregion

        /// <summary>
        /// 车场是否无感
        /// </summary>
        public bool isNoSec { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}_{UID}";
        }
    }

    public class DeductStandardRightsRequest : DiscountRuleModel, ISearchKey
    {
        #region 基本信息
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public string BusiID { get; set; }

        /// <summary>
        /// 业务相关ID
        /// </summary>
        public string BusinessID { get; set; }

        /// <summary>
        /// 业务核销扩展字段
        /// </summary>
        public string ExtendFields { get; set; }

        #endregion

        #region 用户信息 会员信息传这么详细的原因是不用再去第三方查会员，减少查询时间

        /// <summary>
        /// 猫酷会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 会员等级 - 第三方代码
        /// </summary>
        public string CardCode { get; set; }
        #endregion



        #region 订单相关信息,兼容车场冗余字段

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 订单id
        /// </summary>
        public long OrderId { get; set; }


        #endregion

        ///// <summary>
        ///// 停车券码集合 核销券，需要传入
        ///// </summary>
        //public List<string> ParkCouponCodeList { get; set; }

        ///// <summary>
        ///// 积分  核销积分，需要传入
        ///// </summary>
        //public double Bonus { get; set; }

        /// <summary>
        /// 优惠配置名称
        /// </summary>
        public string DiscountName { get; set; }
        
        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 优惠名称 核销必传
        /// </summary>
        public string RightsName { get; set; }

        /// <summary>
        /// 优惠ID 核销必传
        /// </summary>
        public string RightID { get; set; }

        /// <summary>
        /// 优惠金额 核销必传
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 优惠分钟 核销必传
        /// </summary>
        public int Minutes { get; set; }

        /// <summary>
        /// 补差金额
        /// </summary>
        public int AllowanceAmount { get; set; }

        /// <summary>
        /// 是否无感
        /// </summary>
        public bool isNoSec { get; set; }

        /// <summary>
        /// 优惠规则类型，（商场优惠：0，商户优惠：1，计费：2）
        /// </summary>
        public int RuleShowType { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}_{UID}";
        }
    }


    public class DeductStandardRightsResponse : ResponseModel<DeductRightsModel>
    {

    }

    public class DeductRightsModel
    {
        /// <summary>
        /// 抵扣字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 核销结果
        /// </summary>
        public bool IsSuc { get; set; }

        /// <summary>
        /// 核销信息，比如出错信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 核销编号 非必填 规则提供核销编号，用以回滚
        /// </summary>
        public string RightsID { get; set; }

        /// <summary>
        /// 核销名称
        /// </summary>
        public string RightsName { get; set; }

        /// <summary>
        /// 扩展字段
        /// </summary>
        public string ExtendFields { get; set; }

        /// <summary>
        /// 核销结果(状态码,比IsSuc有效) 0:失败 1:成功 2:超时
        /// </summary>
        public int DeductStates { get; set; }

        public DeductRightsModel()
        {
            IsSuc = false;
            DeductStates = 0;
        }
    }

    public class RollbackStandardRightsRequest : DiscountRuleModel, ISearchKey
    {
        #region 基本信息
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 二级ID
        /// </summary>
        public string BusiID { get; set; }
        /// <summary>
        /// 业务订单ID
        /// </summary>
        public string BusinessID { get; set; }
      
        #endregion


        
        #region 用户信息 会员信息传这么详细的原因是不用再去第三方查会员，减少查询时间

        /// <summary>
        /// 猫酷会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员等级 - 第三方卡代码
        /// </summary>
        public string CardCode { get; set; }
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string CardTitle { get; set; }
        #endregion

        #region 车场冗余订单相关信息
        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 总停车费 核销时取订单信息
        /// </summary>
        public long OrderId { get; set; }


        #endregion

        ///// <summary>
        ///// 停车券码集合 回滚券，需要传入
        ///// </summary>
        //public List<string> ParkCouponCodeList { get; set; }
        ///// <summary>
        ///// 积分  回滚积分，需要传入
        ///// </summary>
        //public double Bonus { get; set; }

        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 核销ID
        /// </summary>
        public string RightsID { get; set; }

        /// <summary>
        /// 核销状态（0:失败 1:成功 2:超时）
        /// </summary>
        public int DeductStates { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}_{UID}";
        }
    }


    public class RollbackStandardRightsResponse : ResponseModel<RollbackRightsModel>
    {

    }

    public class RollbackRightsModel
    {
        /// <summary>
        /// 回滚结果
        /// </summary>
        public bool IsSuc { get; set; }

        /// <summary>
        /// 回滚信息，比如出错信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 优惠字段
        /// </summary>
        public string RightsID { get; set; }

        /// <summary>
        /// 回滚编号
        /// </summary>
        public string OrderRecord { get; set; }

        public RollbackRightsModel()
        {
            IsSuc = false;
        }
    }


    public class GetParkFeeDiscountListResponse: ResponseModel<List<RightsRuleModel>>
    {

    }

    public class GetParkFeeDiscountInitResponse : ResponseModel<GetParkFeeDiscountInitModel>
    {

    }

    /// <summary>
    /// 获取优惠前的初始化工作,主要是用户信息，会员信息，车费信息
    /// </summary>
    public class GetParkFeeDiscountInitModel
    {
        #region 用户信息
        public long UID { get; set; }
        #endregion
        #region 会员信息
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 积分  回滚积分，需要传入
        /// </summary>
        public double Bonus { get; set; }
        #endregion
        #region 车费信息

        /// <summary>
        /// 待支付订单id （跳转订单快照页）
        /// </summary>
        public long WaitPayOrderId { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 条形码
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        public DateTime EntryTime { get; set; }

        /// <summary>
        /// 停车时长
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 总车费（分）
        /// </summary>
        public double ParkingTotalFee { get; set; }

        /// <summary>
        /// 本次需要支付金额（车场返回）
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        ///  已付金额
        /// </summary>
        public double PaidAmount { get; set; }

        /// <summary>
        /// 优惠总金额
        /// </summary>
        public double FreeAmount { get; set; }

        /// <summary>
        /// 是否支持0元支付
        /// </summary>
        public bool IsShowParkZeroPay { get; set; }

        /// <summary>
        /// 应付金额
        /// </summary>
        public double NeedPayAmount
        {
            get
            {
                var needPayAmount = (double)((decimal)ParkingFee - (decimal)FreeAmount);
                return needPayAmount < (double)0 ? (double)0 : needPayAmount;
            }
        }      

        /// <summary>
        /// 线下优惠描述
        /// </summary>
        public string OfflineDeduction { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string ParkTel { get; set; }

        /// <summary>
        /// 是否接入支付中心
        /// </summary>
        public bool IsAccessPC { get; set; }

        /// <summary>
        /// 注册引导
        /// </summary>
        public string RegisterGuide { get; set; }

        /// <summary>
        /// 缴费后可停留时长（分钟）
        /// </summary>
        public double DelayTime { get; set; }

        /// <summary>
        /// 是否使用用户权益
        /// </summary>
        public bool IsUseRights { get; set; }
        #endregion

        #region 优惠集合
        /// <summary>
        /// 优惠集合
        /// </summary>
        public List<RightsRuleModel> RightsRuleModelList { get; set; }
        #endregion

        #region 优惠核心2.0增加的优惠限制模块

        /// <summary>
        /// 返回包括上限、互斥等优惠限制条件
        /// </summary>
        public DiscountLimitModel DiscountLimit { get; set; }
        
        #endregion
        public GetParkFeeDiscountInitModel()
        {
            RightsRuleModelList = new List<RightsRuleModel>();
            DiscountLimit = new DiscountLimitModel();
        }
    }

    public class GetDiscountRequest : DiscountRuleModel, ISearchKey
    {
        #region 商场信息
        public long MallID { get; set; }

        /// <summary>
        /// 类型 车场0，影院1，团购2
        /// </summary>
        public int BusiType { get; set; }
        /// <summary>
        /// 对于ID  车场ID，影院ID，团购ID
        /// </summary>
        public string BusiID { get; set; }

        #endregion

        #region 用户信息 会员信息传这么详细的原因是不用再去第三方查会员，减少查询时间

        /// <summary>
        /// 猫酷会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级 下次优化去掉，使用CardTypeID
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 会员等级 - 第三方编号
        /// </summary>
        public string CardCode { get; set; }

        /// <summary>
        /// 积分（当前可用的）只有积分权益使用，需要传入
        /// </summary>
        public double Bonus { get; set; }
        #endregion

        #region 订单相关信息

        ///// <summary>
        ///// 总停车费
        ///// </summary>
        //public long OrderId { get; set; }

        #endregion

        /// <summary>
        /// 应付金额 只有积分权益使用，需要传入
        /// </summary>
        public double NeedPayAmount { get; set; }
        /// <summary>
        /// 停车时长 只有积分权益使用，需要传入
        /// </summary>
        public int ParkingMinutes { get; set; }
        
        /// <summary>
        /// 扩展字段 {"PlateNo":"","FeeId":""}
        /// </summary>
        public string ExtendFields { get; set; }

        /// <summary>
        /// 无感代扣 绑定车牌UID,主动缴费传0
        /// </summary>
        public long BindUID { get; set; }

        /// <summary>
        /// 是否车场无感
        /// </summary>
        public bool isNoSec { get; set; }

        /// <summary>
        /// 平台，0：未设置，1：微信，2：支付宝
        /// </summary>
        public int Platform { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{BusiType}_{BusiID}_{UID}";
        }
    }

    public class GetDiscountInitResponse : ResponseModel<GetDiscountInitModel>
    {

    }

    /// <summary>
    /// 获取优惠前的初始化工作,主要是用户信息，会员信息，车费信息
    /// </summary>
    public class GetDiscountInitModel
    {
        #region 用户信息
        public long UID { get; set; }
        #endregion
        #region 会员信息
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 积分  回滚积分，需要传入
        /// </summary>
        public double Bonus { get; set; }
        #endregion
        #region 车费信息

        /// <summary>
        /// 待支付订单id （跳转订单快照页）
        /// </summary>
        public long WaitPayOrderId { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 条形码
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        public DateTime EntryTime { get; set; }

        /// <summary>
        /// 停车时长
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 总车费（分）
        /// </summary>
        public double ParkingTotalFee { get; set; }

        /// <summary>
        /// 本次需要支付金额（车场返回）
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        ///  已付金额
        /// </summary>
        public double PaidAmount { get; set; }

        /// <summary>
        /// 优惠总金额
        /// </summary>
        public double FreeAmount { get; set; }

        /// <summary>
        /// 是否支持0元支付
        /// </summary>
        public bool IsShowParkZeroPay { get; set; }

        /// <summary>
        /// 应付金额
        /// </summary>
        public double NeedPayAmount
        {
            get
            {
                var needPayAmount = (double)((decimal)ParkingFee - (decimal)FreeAmount);
                return needPayAmount < (double)0 ? (double)0 : needPayAmount;
            }
        }

        /// <summary>
        /// 线下优惠描述
        /// </summary>
        public string OfflineDeduction { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string ParkTel { get; set; }

        /// <summary>
        /// 是否接入支付中心
        /// </summary>
        public bool IsAccessPC { get; set; }

        /// <summary>
        /// 注册引导
        /// </summary>
        public string RegisterGuide { get; set; }

        /// <summary>
        /// 缴费后可停留时长（分钟）
        /// </summary>
        public double DelayTime { get; set; }

        /// <summary>
        /// 是否使用用户权益
        /// </summary>
        public bool IsUseRights { get; set; }
        #endregion

        /// <summary>
        /// 车场流水号
        /// </summary>
        public string FeeId { get; set; }

        #region 优惠集合
        /// <summary>
        /// 优惠集合
        /// </summary>
        public List<RightsRuleModel> RightsRuleModelList { get; set; }
        #endregion

        #region 优惠核心2.0增加的优惠限制模块

        /// <summary>
        /// 返回包括上限、互斥等优惠限制条件
        /// </summary>
        public DiscountLimitModel DiscountLimit { get; set; }

        #endregion
        /// <summary>
        /// 额外信息
        /// </summary>
        public string Ext { get; set; }
        public GetDiscountInitModel()
        {
            RightsRuleModelList = new List<RightsRuleModel>();
            DiscountLimit = new DiscountLimitModel();
        }
    }

    public class DeductDiscountRequest : RequestModel, ISearchKey
    {
        #region 商场信息
        public long MallID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int BusiType { get; set; }
        /// <summary>
        /// 对于ID
        /// </summary>
        public string BusiID { get; set; }

        #endregion

        #region 用户信息 会员信息传这么详细的原因是不用再去第三方查会员，减少查询时间

        /// <summary>
        /// 猫酷会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级 下次优化去掉，使用CardTypeID
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long CardTypeID { get; set; }

        /// <summary>
        /// 会员等级 第三方卡代码
        /// </summary>
        public string CardCode { get; set; }

        #endregion

        #region 核销相关唯一标识

        /// <summary>
        /// 业务订单ID
        /// </summary>
        public string BusinessID { get; set; }

        /// <summary>
        /// 业务参与核销的扩展信息
        /// </summary>
        public string ExtendFields { get; set; }

        #endregion

        #region 车场冗余字段，用于兼容车场相关优惠

        /// <summary>
        /// 车场订单ID
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkId { get; set; }

        #endregion

        /// <summary>
        /// 核销内容
        /// </summary>
        public List<RightsModel> rightsList { get; set; }

        /// <summary>
        /// 无感代扣 绑定车牌UID,主动缴费传0
        /// </summary>
        public long BindUID { get; set; }

        /// <summary>
        /// 是否车场无感
        /// </summary>
        public bool isNoSec { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{BusiType}_{BusiID}";
        }
    }

    public class DeductDiscountResponse : ResponseModel<DeductDiscountModel>
    {

    }

    public class DeductDiscountModel
    {
        /// <summary>
        /// 核销结果
        /// </summary>
        public bool IsSuc { get; set; }

        /// <summary>
        /// 核销结果详情
        /// </summary>
        public List<DeductRightsModel> DeductResultList { get; set; }

        /// <summary>
        /// 总优惠金额
        /// </summary>
        public double TotalFreeAmount { get; set; }

        /// <summary>
        /// 总优惠金额
        /// </summary>
        public int TotalFreeMinutes { get; set; }

        /// <summary>
        /// 总计费金额
        /// </summary>
        public double TotalChargeAmount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DeductDiscountModel()
        {
            IsSuc = false;
            DeductResultList = new List<DeductRightsModel>();
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class RollBackDiscountRequest : RequestModel, ISearchKey
    {
        #region 基本信息
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int BusiType { get; set; }
        /// <summary>
        /// 对于ID
        /// </summary>
        public string BusiID { get; set; }
        /// <summary>
        /// 唯一标识
        /// </summary>
        public string BusinessID { get; set; }

        #endregion

        #region 用户信息

        /// <summary>
        /// 猫酷会员ID
        /// </summary>
        public long UID { get; set; }

        #endregion

        ///// <summary>
        ///// 回滚内容
        ///// </summary>
        //public List<RightsModel> rightsList { get; set; }

        /// <summary>
        /// 无感代扣 绑定车牌UID,主动缴费传0
        /// </summary>
        public long BindUID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{MallID}_{BusiType}_{BusiID}";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class RollBackDiscountResponse : ResponseModel<RollBackDiscountModel>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class RollBackDiscountModel
    {
        /// <summary>
        /// 回滚结果
        /// </summary>
        public bool IsSuc { get; set; }

        /// <summary>
        /// 回滚结果详情
        /// </summary>
        public List<RollbackRightsModel> RollBackResultList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public RollBackDiscountModel()
        {
            IsSuc = false;
            RollBackResultList = new List<RollbackRightsModel>();
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class GetDiscountSettingListRequest : DiscountRuleModel, ISearchKey
    {
        /// <summary>
        ///  商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 业务类型
        /// </summary>
        public int BusiType { get; set; }
        /// <summary>
        /// 业务ID
        /// </summary>
        public string BusiID { get; set; }
        /// <summary>
        /// 商场层，0:主动，1：免密
        /// </summary>
        public int mallRightsType { get; set; }
        /// <summary>
        /// 是否开启标准规则
        /// </summary>
        public bool IsOpen { get; set; } = true;
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{MallID}_{BusiType}_{BusiID}";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class GetDiscountSettingListResponse : ResponseModel<List<GetDiscountSettingListModel>>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class GetDiscountSettingListModel
    {
        /// <summary>
        /// 是否为标准优惠
        /// </summary>
        public bool IsStandard { get; set; }

        /// <summary>
        /// 优惠名称
        /// </summary>
        public string DiscountName { get; set; }

        /// <summary>
        /// 查询地址
        /// </summary>
        public string QueryUrl { get; set; }

        /// <summary>
        /// 核销地址
        /// </summary>
        public string DeductUrl { get; set; }

        /// <summary>
        /// 回滚地址
        /// </summary>
        public string RollbackUrl { get; set; }

        /// <summary>
        /// 是否开启
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public double SortWeight { get; set; }

        /// <summary>
        /// 后台配置地址
        /// </summary>
        public string BackUrl { get; set; }

        /// <summary>
        /// 类型 车场0，影院1，团购2
        /// </summary>
        public int BusiType { get; set; }

        /// <summary>
        /// 类型ID 如车场ID，影院ID
        /// </summary>
        public string BusiID { get; set; }

        /// <summary>
        /// 优惠类型
        /// </summary>
        public DiscountType DiscountType { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetDSInfoModel : GetDiscountSettingListModel
    {
        /// <summary>
        /// 
        /// </summary>
        public int Status { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetDSInfoResponse : ResponseModel<List<GetDSInfoModel>>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class DMRItem
    {
        public string OrderRecord { get; set; }

        public bool IsOpen { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class SetDSInfoRequest : DiscountRuleModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int BusiType { get; set; }
        /// <summary>
        /// 商场层，0:主动，1：免密;
        /// </summary>
        public int mallRightsType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<DMRItem> DMRItemList { get; set; }

        // <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        // <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{MallID}_{BusiType}_{mallRightsType}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class SetDSInfoResponse : ResponseModel
    {

    }

    /// <summary>
    /// 获取核销和回滚记录 可以做补偿措施 （买单）
    /// </summary>
    public class DiscountUseResponse : ResponseModel<DiscountUseModel>
    {
    }

    public class DiscountUseModel
    {
        /// <summary>
        /// 核销结果
        /// </summary>
        public bool IsSuc { get; set; }

        /// <summary>
        /// 核销结果详情
        /// </summary>
        public List<DeductRightsModel> DeductResultList { get; set; }

        /// <summary>
        /// 回滚结果详情
        /// </summary>
        public List<RollbackRightsModel> RollbackResultList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DiscountUseModel()
        {
            IsSuc = false;
            DeductResultList = new List<DeductRightsModel>();
            RollbackResultList = new List<RollbackRightsModel>();
        }
    }
}

