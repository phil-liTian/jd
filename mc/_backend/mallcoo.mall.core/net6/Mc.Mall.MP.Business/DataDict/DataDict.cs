using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using System.Collections.Generic;

namespace Mc.Mall.MP.Business
{
    public static class DataDict
    {
        #region 状态字典
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDict = new Dictionary<Status, string>()
        {
            {Status.Normal, "启用"},
            {Status.Freezed,"禁用"},
            {Status.Deleted,"删除"}
        };

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<int, string> IntStatusDict = new Dictionary<int, string>()
        {
            {(int)Status.Normal, "启用"},
            {(int)Status.Freezed,"禁用"},
            {(int)Status.Deleted,"删除"}
        };

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDictSimple = new Dictionary<Status, string>()
        {
            {Status.Normal, "启用"},
            {Status.Freezed,"禁用"}
        };
        #endregion

        #region APP种类
        /// <summary>
        /// APP种类
        /// </summary>
        public readonly static Dictionary<int, string> AppCategoryDic = new Dictionary<int, string>()
        {
            {1,"商场App"},
            {2,"商家App"},
            {3,"猫酷集合App"},
            {4,"其他App"}
        };
        #endregion

        #region 基础数据字典

        /// <summary>
        /// 手机系统类型
        /// </summary>
        public static Dictionary<Enum.MobileOSType, string> MobileOSTypeDict = new Dictionary<MobileOSType, string>()
        {
            {MobileOSType.Android, "Android"},
            {MobileOSType.iOS, "iOS"},
            {MobileOSType.WP, "WP"}
        };
        #endregion

        #region 口令核销
        /// <summary>
        /// 口令核销模块
        /// </summary>
        public static Dictionary<int, string> PasswordForVerifyDict = new Dictionary<int, string>()
        {
            {1, "代金券"},
            {2, "折扣券"},
            {3, "兑换券"},
            {4, "优惠券"},
            {5, "停车券"},
            {7, "入场券" }
        };
        #endregion

        #region 默认业态
        /// <summary>
        /// 所属品类
        /// </summary>
        public readonly static Dictionary<int, string> MallCategoryTag = new Dictionary<int, string>()
        {
            {1, "购物" },
            {2, "餐饮" },
            {3, "休闲娱乐" },
            {4, "儿童" },
            {5, "配套服务" }
        };
        #endregion

        #region 品类
        /// <summary>
        /// 猫酷所属品类
        /// </summary>
        public readonly static Dictionary<int, List<int>> CommercialTag = new Dictionary<int, List<int>>()
        {
            {1, new List<int>(){ 100,110,120,130,135,140,150,160 } },//购物
            {2, new List<int>(){ 170 } },//餐饮
            {3, new List<int>(){ 180 } },//休闲娱乐
            {4, new List<int>(){ 190 } },//儿童
            {5, new List<int>(){ 200 } } //配套服务
        };
        #endregion

        #region 商户类型
        /// <summary>
        /// 商户类型
        /// </summary>
        public readonly static Dictionary<ShopType, string> ShopTypeDict = new Dictionary<ShopType, string>()
        {
            {ShopType.Noraml,"普通"},
            {ShopType.Restaurant,"餐饮"},
            {ShopType.Cinema,"影院"},
            {ShopType.KTV,"KTV"},
            {ShopType.SkatingRink,"冰场"},
            {ShopType.PublicFacilities,"公共设施"}
        };

        #endregion

        #region 商户模式
        /// <summary>
        /// 商户模式
        /// </summary>
        public static Dictionary<ShopMode, string> ShopModelDict = new Dictionary<ShopMode, string>()
        {
            {ShopMode.RealityShop, "实体商户"},
            {ShopMode.VisualShop, "虚拟商户"},

        };
        #endregion

        #region 租赁方式
        /// <summary>
        /// 商户模式
        /// </summary>
        public static Dictionary<ShopLeaseType, string> ShopLeaseTypeDict = new Dictionary<ShopLeaseType, string>()
        {
            {ShopLeaseType.None, "请选择"},
            {ShopLeaseType.FixedRent, "固定租金"},
            {ShopLeaseType.Proportionate, "抽成比例"},
            {ShopLeaseType.Both, "固定+抽成"},

        };
        #endregion

        #region 商户模式
        /// <summary>
        /// 商户模式
        /// </summary>
        public static Dictionary<CommentType, string> CommentTypeDict = new Dictionary<CommentType, string>()
        {
            {CommentType.FilmComment, "电影评论"},
            {CommentType.ShopComment, "商户评论"},

        };
        #endregion

        #region 业务类型
        /// <summary>
        /// 商户类型
        /// </summary>
        public readonly static Dictionary<PQRBusinessType, string> PQRBusinessTypeDict = new Dictionary<PQRBusinessType, string>()
        {
            {PQRBusinessType.Park,"停车场"},
            {PQRBusinessType.Wifi,"场内WiFi"},
            {PQRBusinessType.Poster,"场内海报"},
            {PQRBusinessType.Shop,"商户店铺"},
            {PQRBusinessType.GroundStaff,"地推人员"},
            {PQRBusinessType.Other,"其它"}
        };

        #endregion

        #region 营业状态
        /// <summary>
        /// 审批状态类别
        /// </summary>
        public static Dictionary<Enum.OperatingStatus, string> OperatingStatusDict = new Dictionary<Enum.OperatingStatus, string>()
        {
            {Enum.OperatingStatus.Open, "营业中"},
            {Enum.OperatingStatus.Close, "停止营业"},
            {Enum.OperatingStatus.Decorating, "装修中"},
            {Enum.OperatingStatus.OpenSoon, "即将开业"}
        };
        #endregion

        #region 链接跳转的页面类型（滚动屏、首页模板）

        /// <summary>
        /// 链接跳转的页面类型
        /// </summary>
        public static Dictionary<Enum.TargetPageType, string> TargetPageTypeDict = new Dictionary<Enum.TargetPageType, string>()
        {
            {Enum.TargetPageType.List, "列表"},
            {Enum.TargetPageType.Detail, "详情"},
            {Enum.TargetPageType.WebView, "链接"},
            {Enum.TargetPageType.Link, "系统功能"}
        };

        #region 活动类型
        public readonly static Dictionary<ActivityType, string> ActivityTypeDic = new Dictionary<ActivityType, string>
        {
            {ActivityType.Activity ,"商场活动"},
           
            //{ActivityType.MallGroupon ,"商场团购"}
        };


        #endregion
        #endregion

        #region 推广活动类型

        /// <summary>
        /// 推广活动类型
        /// </summary>
        public static Dictionary<Enum.ActivityType, string> ActivityTypeDict = new Dictionary<Enum.ActivityType, string>()
        {
            {Enum.ActivityType.Activity, "活动"},
            {Enum.ActivityType.Promotion, "优惠"},
            {Enum.ActivityType.MallGroupon,"团购"},
            //{Enum.ActivityType.ShopGroupon, "商家团购"},
            //{Enum.ActivityType.LuckDraw,"抽奖"},
            //{Enum.ActivityType.PointEvent,"积分活动"},
            //{Enum.ActivityType.MallNews,"文章"},
            {Enum.ActivityType.Shop,"商户"},//目前只有万菱汇使用 
            {Enum.ActivityType.ResShop,"餐饮商户" },
            //{ Enum.ActivityType.Mine,"我的"}
            //{Enum.ActivityType.Game,"游戏"},
            //{Enum.ActivityType.Food,"美食"},
            //{Enum.ActivityType.Park,"停车场"},
            {Enum.ActivityType.Movie,"电影" },
        };

        /// <summary>
        /// 推广活动类型（“链接”页面类型下的）
        /// </summary>
        public static Dictionary<Enum.ActivityType, string> ActivityTypeDict_Link = new Dictionary<Enum.ActivityType, string>()
        {
            //{Enum.ActivityType.Map,"室内导航"},
            {Enum.ActivityType.Mine,"我的"},
            {Enum.ActivityType.BonusSearch,"积分查询" },
            {Enum.ActivityType.MemberBenefits,"会员权益" },
            {Enum.ActivityType.CheckIn,"签到" },
            {Enum.ActivityType.Notice,"消息" },
            {Enum.ActivityType.Park,"停车场" },
            {Enum.ActivityType.SelfIntegral,"自助积分"},
            //{Enum.ActivityType.Scan,"扫一扫"},
            {Enum.ActivityType.Wait,"敬请期待" },
        };

        /// <summary>
        /// 推广活动类型（“链接”页面类型下的） 用于个人中心配置，过渡字典，后续统一用组件
        /// </summary>
        public static Dictionary<Enum.ActivityType, string> ActivityTypeDict_UcSetting = new Dictionary<Enum.ActivityType, string>()
        {
            {Enum.ActivityType.BonusSearch,"积分查询" },
            {Enum.ActivityType.MemberBenefits,"会员权益" },
            {Enum.ActivityType.CheckIn,"签到" },
            {Enum.ActivityType.Notice,"消息" },
            {Enum.ActivityType.Park,"停车场" },
            {Enum.ActivityType.SelfIntegral,"自助积分"},
            {Enum.ActivityType.Wait,"敬请期待" },
            {Enum.ActivityType.Feedback,"意见反馈" },
            {Enum.ActivityType.CouponPack,"我的券包" },
            {Enum.ActivityType.MyQueue,"我的排号" },
            {Enum.ActivityType.MallGroupon,"团购" },
            {Enum.ActivityType.ParkOrder,"车场缴费记录" },
            {Enum.ActivityType.MovieOrder,"电影订单" },
        };
        #endregion

        #region 微信配置

        #region 微信菜单
        public static Dictionary<WeixinMenuPubStatus, string> WeixinMenuStatus = new Dictionary<WeixinMenuPubStatus, string>
        {
            //{1,"上线"},
            //{0,"下线"}
            {WeixinMenuPubStatus.Normal,"待发布"},
            {WeixinMenuPubStatus.Using,"使用中"},
            {WeixinMenuPubStatus.Expired,"已过期"}
        };
        #endregion
        #endregion

        #region 微信使用状态字典
        /// <summary>
        /// 微信状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> WeixinStatusDict = new Dictionary<Status, string>()
        {
            {Status.Normal, "上线"},
            {Status.Freezed,"下线"}
        };
        #endregion

        #region 数据渠道来源
        /// <summary>
        /// 数据渠道来源
        /// </summary>
        public static Dictionary<DataSource, string> DataSourceDict = new Dictionary<DataSource, string>()
        {
            {DataSource.Android, "手机(Android)"},
            {DataSource.IOS, "手机(IOS)"},
            {DataSource.Weixin,"微信"},
            {DataSource.Web,"轻应用"},
            {DataSource.ShopDevice, "商家设备"},
            {DataSource.Portal,"Portal"}

        };

        /// <summary>
        /// 协议授权数据渠道来源
        /// </summary>
        public readonly static Dictionary<DataSource, string> AgreementAuthSourceDict = new Dictionary<DataSource, string>()
        {
            {DataSource.Android,"Android" },
            { DataSource.IOS,"IOS"},
            {DataSource.Web,"网站" },
            {DataSource.Weixin,"微信" },
            {DataSource.AliPay,"支付宝" },
            {DataSource.MeiTuan,"点评"},
            {DataSource.MiniWeixin,"微信小程序"},
            {DataSource.WeixinCard,"微信会员卡"},
            {DataSource.Meiwei,"美味"},
            {DataSource.Portal,"Portal" },
            {DataSource.Taobao,"淘宝" },
            {DataSource.ShopDevice,"商家设备" },
            {DataSource.CMB,"招商银行" },
            {DataSource.JiKeKuaiYingYong,"及刻快应用" },
            {DataSource.Park_ChenWan,"车场成万定制" },
            {DataSource.PinganFU,"平安付" },
            {DataSource.ManagementBackstage,"管理后台" },
            {DataSource.Pos,"Pos" },
            {DataSource.Screen,"智慧大屏" },
            {DataSource.ScreenToMobile,"智慧大屏至移动端" },
            {DataSource.MiniAliPay,"支付宝小程序" },
            {DataSource.Yunshanfu,"云闪付" }
        };
        #endregion

        #region 系统功能
        /// <summary>
        /// 下级选项是一级分类数据的系统功能，比如活动一级分类
        /// 一般使用ContainsKey判断系统功能的下级选项是否要加载一级分类数据
        /// </summary>
        public static Dictionary<Enum.MSysfunctionList, string> SysfuncDict_Category = new Dictionary<Enum.MSysfunctionList, string>()
        {
            { MSysfunctionList.ActivityCategory,"Category"},
            { MSysfunctionList.PromotionCategory,"Category"},
            { MSysfunctionList.MallGrouponCategory,"Category"},
        };

        /// <summary>
        /// 下级选项是详情数据的系统功能，比如活动详情，其交互一般是出现详情列表，然后选中其中一个详情
        /// 一般使用ContainsKey判断系统功能的下级选项是否要加载详情数据
        /// </summary>
        public static Dictionary<Enum.MSysfunctionList, string> SysfuncDict_Detail = new Dictionary<Enum.MSysfunctionList, string>()
        {
            { MSysfunctionList.ActivityDetail,"Detail"},
            { MSysfunctionList.PromotionDetail,"Detail"},
            { MSysfunctionList.CinemaDetail,"Detail"},
            { MSysfunctionList.ContentDetail,"Detail"},
            { MSysfunctionList.MallGrouponDetail,"Detail"},
            { MSysfunctionList.ShopDetail,"Detail"},
        };
        #endregion

        #region APP广告字典
        /// <summary>
        /// 广告类型字典
        /// </summary>
        public static readonly Dictionary<AdvertisementType, string> AdvertisementTypeDict = new Dictionary<AdvertisementType, string>()
        {
            {AdvertisementType.LoadPageAdvertisement, "加载页广告" }
        };

        /// <summary>
        /// 广告动画效果字典
        /// </summary>
        public static readonly Dictionary<AnimationEffectsType, string> AnimationEffectsTypeDict = new Dictionary<AnimationEffectsType, string>()
        {
            {AnimationEffectsType.AutomaticSkip, "自动跳过" }
        };

        #endregion

        #region 优惠&活动
        /// <summary>
        /// 活动审核状态
        /// </summary>
        public static readonly Dictionary<AuditStatus, string> AuditStatusTypeDict = new Dictionary<AuditStatus, string>()
        {
            {AuditStatus.NotAudit, "待审核" },
            {AuditStatus.AuditYes, "已通过" },
            {AuditStatus.AuditNo, "未通过" },
            {AuditStatus.Cancelled, "已取消" }
        };

        /// <summary>
        /// 活动报名字段类型
        /// </summary>
        public static readonly Dictionary<MallCardFieldsType, string> SignFieldTypeDict = new Dictionary<MallCardFieldsType, string>()
        {
            {MallCardFieldsType.Text, "文本类" },
            {MallCardFieldsType.Number, "数字类" },
            {MallCardFieldsType.Dropdownbox, "单选类" },
            {MallCardFieldsType.Checkbox, "多选类" },
            {MallCardFieldsType.Linkeddropdownbox, "省市区" },
            {MallCardFieldsType.Datepicker, "年月日" },
            {MallCardFieldsType.Photo, "图片类" },
            {MallCardFieldsType.Area, "文本类【多行】" },
            {MallCardFieldsType.Radiobutton, "单选类【Radio button】" },
            {MallCardFieldsType.ManyCheckBox, "多选类【CheckBox】" },
        };

        /// <summary>
        /// 活动支付方式
        /// </summary>
        public static readonly Dictionary<PromotionPayType, string> PromotionPayTypeDict = new Dictionary<PromotionPayType, string>()
        {
            {PromotionPayType.Free, "免费" },
            {PromotionPayType.AllBonus, "全积分" },
            {PromotionPayType.AllMoney, "全金额" },
            {PromotionPayType.Mixed, "混支" }
        };

        /// <summary>
        /// 活动支付渠道
        /// </summary>
        public static readonly Dictionary<Mc.PayCenter.Enum.Std.PayChannel, string> PromotionPayChannelDict = new Dictionary<Mc.PayCenter.Enum.Std.PayChannel, string>()
        {
            {Mc.PayCenter.Enum.Std.PayChannel.AliAppPayV1, "支付宝" },
            {Mc.PayCenter.Enum.Std.PayChannel.AliWapPayV1, "支付宝wap" },
            {Mc.PayCenter.Enum.Std.PayChannel.WxMpPay, "微信公众平台支付" },
            {Mc.PayCenter.Enum.Std.PayChannel.WxOpenPay, "微信开放平台支付" },
            {Mc.PayCenter.Enum.Std.PayChannel.AliAppPay, "支付宝App支付" },
            {Mc.PayCenter.Enum.Std.PayChannel.AliWapPay, "支付宝收银台支付" },
            {Mc.PayCenter.Enum.Std.PayChannel.UnionPay, "银联全渠道" },
            {Mc.PayCenter.Enum.Std.PayChannel.UmsWxPay, "银联商务" },
            {Mc.PayCenter.Enum.Std.PayChannel.WxMin, "微信小程序" },
            {Mc.PayCenter.Enum.Std.PayChannel.AliMinPay, "支付宝小程序" },
            {Mc.PayCenter.Enum.Std.PayChannel.YunShanFuMinPay, "云闪付小程序" },

        };

        /// <summary>
        /// 活动支付方式
        /// </summary>
        public static readonly Dictionary<PromotionOrderStatus, string> PromotionOrderStatusDict = new Dictionary<PromotionOrderStatus, string>()
        {
            {PromotionOrderStatus.Unpay, "待支付" },
            {PromotionOrderStatus.Payed, "已支付" },
            {PromotionOrderStatus.Expired, "订单关闭" },
            {PromotionOrderStatus.AuditSuccess, "交易成功" },
            {PromotionOrderStatus.AuditFaile, "交易失败" },
            //{PromotionOrderStatus.SubmitSuccess, "提交成功" },
        };

        /// <summary>
        /// 活动支付方式
        /// </summary>
        public static readonly Dictionary<PromotionSignStatus, string> PromotionSignStatusDict = new Dictionary<PromotionSignStatus, string>()
        {
            {PromotionSignStatus.UnAudited, "待审核" },
            {PromotionSignStatus.SignSuccess, "报名成功" },
            {PromotionSignStatus.SignFaile, "报名失败" },
        };

        /// <summary>
        /// 退单状态
        /// </summary>
        public static readonly Dictionary<PromotionRefundOrderStatus, string> PromotionRefundOrderStatusDict = new Dictionary<PromotionRefundOrderStatus, string>()
        {
            {PromotionRefundOrderStatus.Refunding, "退还中" },
            {PromotionRefundOrderStatus.RefundSuccess, "退还成功" },
            {PromotionRefundOrderStatus.RefundFaile, "退还失败" },
            {PromotionRefundOrderStatus.RefundAudit, "退款待审核" },
            {PromotionRefundOrderStatus.CancelRefund, "取消退款" },
            {PromotionRefundOrderStatus.RefundAuditing, "退款中" },
            {PromotionRefundOrderStatus.RefundAuditReject, "退款审核驳回" },
        };

        /// <summary>
        /// 发券状态
        /// </summary>
        public static readonly Dictionary<PromotionCouponStatus, string> PromotionCouponStatusDict = new Dictionary<PromotionCouponStatus, string>()
        {
            {PromotionCouponStatus.SendSuccess, "发券成功" },
            {PromotionCouponStatus.SendFaile, "发券失败" },
            {PromotionCouponStatus.Sending, "发券中" },
        };


        #endregion

        #region Excel导出
        /// <summary>
        /// 导出任务类型状态
        /// </summary>
        public static readonly Dictionary<ExportExcelType, string> ExportExcelTypeDict = new Dictionary<ExportExcelType, string>()
        {
            {ExportExcelType.UserList, ExportExcelType.UserList.Description() },
            {ExportExcelType.MallCardList, ExportExcelType.MallCardList.Description() },
            {ExportExcelType.MallQAList, ExportExcelType.MallQAList.Description() },
            {ExportExcelType.CheckInRecordList, ExportExcelType.CheckInRecordList.Description() },
            {ExportExcelType.ReturnBonusHistoryList,ExportExcelType.ReturnBonusHistoryList.Description()},
            {ExportExcelType.IncentiveList,ExportExcelType.IncentiveList.Description()},
            {ExportExcelType.SpendRecor, ExportExcelType.SpendRecor.Description() },
            {ExportExcelType.BookList, ExportExcelType.BookList.Description() },
            {ExportExcelType.PosTicketBonusList, ExportExcelType.PosTicketBonusList.Description() },
            {ExportExcelType.VoucherRecord, ExportExcelType.VoucherRecord.Description() },
            {ExportExcelType.LotteryRecordList, ExportExcelType.LotteryRecordList.Description() },
            {ExportExcelType.SignRecordList, ExportExcelType.SignRecordList.Description() },
            {ExportExcelType.UserQrCode, ExportExcelType.UserQrCode.Description() },
                {ExportExcelType.VIP_OrderList, ExportExcelType.VIP_OrderList.Description() },
                {ExportExcelType.VIP_RedeemCodeDetail, ExportExcelType.VIP_RedeemCodeDetail.Description() },
                {ExportExcelType.VIP_MemberPlus, ExportExcelType.VIP_MemberPlus.Description() },
                {ExportExcelType.ShoppingMall_Order, ExportExcelType.ShoppingMall_Order.Description() },
                {ExportExcelType.CatSendVoucherList, ExportExcelType.CatSendVoucherList.Description() },
                {ExportExcelType.OpRecordList, ExportExcelType.OpRecordList.Description() },
                {ExportExcelType.RecordList, ExportExcelType.RecordList.Description() },
                {ExportExcelType.DeliveryPointList, ExportExcelType.DeliveryPointList.Description() },
                {ExportExcelType.CMCustomerList, ExportExcelType.CMCustomerList.Description() },
            {ExportExcelType.FunDrawList, ExportExcelType.FunDrawList.Description() },
        {ExportExcelType.FunWinList, ExportExcelType.FunWinList.Description() },
          {ExportExcelType.InvoiceOrderList, ExportExcelType.InvoiceOrderList.Description() },
          {ExportExcelType.GiftOrder, ExportExcelType.GiftOrder.Description() },
          {ExportExcelType.ShopLogo, ExportExcelType.ShopLogo.Description() }
    };
        #endregion

        #region 维保状态

        /// <summary>
        /// 维保状态
        /// </summary>
        public static readonly Dictionary<MaintenanceStatus, string> MaintenanceStatusDict = new Dictionary<MaintenanceStatus, string>()
        {
            {MaintenanceStatus.DueSoon, "即将到期" },
            {MaintenanceStatus.Expired, "已过期" },
            {MaintenanceStatus.Normal, "正常" },
            {MaintenanceStatus.Delayed, "已延期" },
            {MaintenanceStatus.Deactivated, "已停用" },
            {MaintenanceStatus.None, "空缺" },
            {MaintenanceStatus.WaitAudit, "待审核" }
        };

        #endregion

        #region 人脸识别基准厂商
        public static readonly Dictionary<FaceBaseVendorType, string> FaceBaseVendorTypeDict = new Dictionary<FaceBaseVendorType, string>()
        {
            {FaceBaseVendorType.HuangXiaoLu, "黄小鹿（HuangXiaoLu，id:1）" },
            {FaceBaseVendorType.HorizonRobotics, "地平线（HorizonRobotics，id:2）" },
            {FaceBaseVendorType.Vion, "文安智能（Vion，id:3）" },
            {FaceBaseVendorType.Aibee, "爱彼（Aibee，id:4）" },
            {FaceBaseVendorType.Actiview, "星视度（Actiview，id:5）" },
            {FaceBaseVendorType.SenseTime, "商汤科技（SenseTime，id:6）" },
            {FaceBaseVendorType.Reconova, "瑞为（Reconova，id:7）" },
            {FaceBaseVendorType.ZhiMaTech, "芝麻科技（ZhiMaTech，id:8）" }
        };
        #endregion

        #region 投放点类型
        /// <summary>
        /// 投放点类型
        /// </summary>
        public readonly static Dictionary<PQRTPutInType, string> DeliveryDict = new Dictionary<PQRTPutInType, string>()
        {
            {PQRTPutInType.Shop,PQRTPutInType.Shop.Description() },
            {PQRTPutInType.Mall,PQRTPutInType.Mall.Description() },
            {PQRTPutInType.Other,PQRTPutInType.Other.Description() }
        };
        #endregion

        #region 跳转链接
        /// <summary>
        /// 跳转链接
        /// </summary>
        public readonly static Dictionary<JumpType, string> JumpTypeDict = new Dictionary<JumpType, string>()
        {
            {JumpType.Lottery,JumpType.Lottery.Description() },
            {JumpType.GetCouponPage,JumpType.GetCouponPage.Description() },
            {JumpType.Activity,JumpType.Activity.Description() },
            {JumpType.Preferential,JumpType.Preferential.Description() },
            {JumpType.Link,JumpType.Link.Description() }
        };
        #endregion

        #region 下载类型

        /// <summary>
        /// 下载类型
        /// </summary>
        public readonly static Dictionary<PQRTDownLoadType, string> PQRTDownLoadTypeDict = new Dictionary<PQRTDownLoadType, string>()
        {
            {PQRTDownLoadType.All,PQRTDownLoadType.All.Description() },
            {PQRTDownLoadType.NotDownLoad,PQRTDownLoadType.NotDownLoad.Description() },
            {PQRTDownLoadType.SelSection,PQRTDownLoadType.SelSection.Description() }
        };

        #endregion

        #region 导出状态
        /// <summary>
        /// 导出状态
        /// </summary>
        public readonly static Dictionary<ExportExcelStatus, string> ExportStatusDict = new Dictionary<ExportExcelStatus, string>()
        {
            {ExportExcelStatus.Queue, ExportExcelStatus.Queue.Description()},
            {ExportExcelStatus.ExportIn, ExportExcelStatus.ExportIn.Description()},
            {ExportExcelStatus.ExportSuccess, ExportExcelStatus.ExportSuccess.Description()},
            {ExportExcelStatus.Failure, ExportExcelStatus.Failure.Description()},
            {ExportExcelStatus.Expired, ExportExcelStatus.Expired.Description()}
        };
        #endregion

        #region 页面类型
        /// <summary>
        /// 发布的页面
        /// </summary>
        public static readonly Dictionary<PageType, string> PageTypeDict = new Dictionary<PageType, string>()
        {
            { PageType.None,"请选择"},
            { PageType.IndexPage,"首页"},
            { PageType.UCPage,"个人中心"},
            { PageType.ShoppingIndex,"电商"},
            { PageType.VipMember,"付费会员"},
            /*{ PageType.MemberEquity,"会员权益"},*/
            { PageType.Custom,"自定义"}
        };

        #endregion

        #region 平台类型
        public static readonly Dictionary<PlatForm, string> PlatFormDict = new Dictionary<PlatForm, string>()
        {
            { PlatForm.WeiXin,"H5"},
            { PlatForm.Ali,"口碑商圈H5"},
            { PlatForm.WeixinMini,"微信小程序"},
            { PlatForm.AliPayMini,"支付宝小程序"},
            { PlatForm.YunShanFuMini,"云闪付小程序"}
        };
        #endregion

        #region 订单退款状态 
        /// <summary>
        /// 订单退款状态
        /// </summary>
        public static readonly Dictionary<PromotionRefundStatus, string> PromotionRefundStatusDict = new Dictionary<PromotionRefundStatus, string>()
        {
            {PromotionRefundStatus.NotRefund, "未退款" },
            {PromotionRefundStatus.RefundAudit, "退款审核中" },
            {PromotionRefundStatus.Refunding, "退款中" },
            {PromotionRefundStatus.Refunded, "已退款" },
        };
        #endregion

        #region 商户活动审核状态
        public static readonly Dictionary<MerchantReviewStatus, string> MerchantReviewStatusDict = new Dictionary<MerchantReviewStatus, string>()
        {
            {MerchantReviewStatus.None, "全部" },
            /*{MerchantReviewStatus.Staging, "暂存" },*/
            {MerchantReviewStatus.UnAudited, "待审核" },
            {MerchantReviewStatus.AuditReject, "审核驳回" },
            {MerchantReviewStatus.OnLine, "已上线" },
            {MerchantReviewStatus.OffLine, "已下线" },
        };
        #endregion
    }
}
