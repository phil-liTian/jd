using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Enum
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        #region 系统逻辑控制

        /// <summary>
        /// 无权限
        /// </summary>
        SYS_NonePermission,

        #endregion

        //---------------------------------------------后台用户管理   
        #region 后台用户管理
        /// <summary>
        /// 后台用户管理
        /// </summary>
        CMSUserManagement_Group,

        /// <summary>
        /// 用户列表
        /// </summary>
        CMSUserList,

        /// <summary>
        /// 用户编辑
        /// </summary>
        CMSUserEdit,

        /// <summary>
        /// 用户审核
        /// </summary>
        CMSUserAudit,

        /// <summary>
        /// 添加后台用户
        /// </summary>
        CMSUserAdd,

        /// <summary>
        /// 审计登录日志
        /// </summary>
        LoginLogList,

        /// <summary>
        /// 登录认证配置列表
        /// </summary>
        AuthConfigList,

        /// <summary>
        /// 登录认证配置编辑
        /// </summary>
        AuthConfigEdit,

        #endregion

        //---------------------------------------------角色管理  
        #region 角色管理
        /// <summary>
        /// 角色管理
        /// </summary>
        RoleManagement_Group,

        /// <summary>
        /// 角色列表
        /// </summary>
        RoleList,

        /// <summary>
        /// 角色编辑
        /// </summary>
        RoleEdit,

        #endregion

        #region 菜单管理
        /// <summary>
        /// 菜单管理
        /// </summary>
        MenuManagement_Group,

        /// <summary>
        /// 菜单列表
        /// </summary>
        MenuList,

        /// <summary>
        /// 菜单编辑
        /// </summary>
        MenuEdit,

        #endregion

        //---------------------------------------------权限管理   
        #region 权限管理
        /// <summary>
        /// 权限管理
        /// </summary>
        PermissionManagement_Group,

        /// <summary>
        /// 权限组列表
        /// </summary>
        GroupPermissionList,

        /// <summary>
        /// 权限组编辑
        /// </summary>
        GroupPermissionEdit,

        /// <summary>
        /// 权限列表
        /// </summary>
        PermissionList,

        /// <summary>
        /// 权限编辑
        /// </summary>
        PermissionEdit,

        /// <summary>
        /// 权限删除
        /// </summary>
        Permission_Del,

        /// <summary>
        /// 功能点拷贝
        /// </summary>
        PermissionCopy,

        #endregion

        //---------------------------------------------品牌管理   
        #region 品牌管理
        /// <summary>
        /// 品牌管理
        /// </summary>
        BrandManagement_Group,

        /// <summary>
        /// 品牌列表
        /// </summary>
        BrandList,

        /// <summary>
        /// 添加品牌
        /// </summary>
        BrandAdd,

        /// <summary>
        /// 品牌编辑
        /// </summary>
        BrandEdit,

        /// <summary>
        /// 品牌审核
        /// </summary>
        BrandAudit,

        #endregion

        //---------------------------------------------场外停车场管理   
        #region 场外停车场管理
        /// <summary>
        /// 场外停车场管理
        /// </summary>
        ParkManagement_Group,

        /// <summary>
        /// 停车场列表
        /// </summary>
        ParkList,

        /// <summary>
        /// 停车场编辑
        /// </summary>
        ParkEdit,

        /// <summary>
        /// 停车场审核
        /// </summary>
        ParkAudit,

        #endregion

        //---------------------------------------------商场管理   
        #region 商场管理
        /// <summary>
        /// 商场管理
        /// </summary>
        MallManagement_Group,

        /// <summary>
        /// 商场列表
        /// </summary>
        MallList,

        /// <summary>
        /// 商场编辑
        /// </summary>
        MallEdit,

        /// <summary>
        /// 商城详情（只可查看，不可编辑）
        /// </summary>
        MallView,

        /// <summary>
        /// 商城高级配置（可查看，可编辑）
        /// </summary>
        MallAdvancedConfig,

        /// <summary>
        /// 商场审核
        /// </summary>
        MallAudit,

        /// <summary>
        /// 添加商场
        /// </summary>
        MallAdd,

        /// <summary>
        /// 批量添加商场
        /// </summary>
        MallListAdd,

        /// <summary>
        /// 商场活动列表
        /// </summary>
        ActivityList,

        /// <summary>
        /// 商场活动编辑
        /// </summary>
        ActivityEdit,

        /// <summary>
        /// 自定义活动分类列表
        /// </summary>
        PromotionCategoryList,

        /// <summary>
        /// 自定义活动分类编辑
        /// </summary>
        PromotionCategoryEdit,

        /// <summary>
        /// 商场活动审核
        /// </summary>
        ActivityAudit,

        /// <summary>
        /// 商场活动与优惠券数据同步
        /// </summary>
        ActivitySyncInfo,

        /// <summary>
        /// 商场活动参与情况列表
        /// </summary>
        ActivityParticipationList,

        /// <summary>
        /// 活动参与审核
        /// </summary>
        ActivityParticipationAudit,

        /// <summary>
        /// 活动发布至多商场
        /// </summary>
        ActivityPubToMultiMall,

        /// <summary>
        /// 优惠发布至多商户
        /// </summary>
        PromotionPubToMultiShop,

        /// <summary>
        /// 推送活动/优惠（可管理推送活动和优惠）
        /// </summary>
        ElitePromotions,

        /// <summary>
        /// 仅推送活动
        /// </summary>
        EliteActivityOnly,

        /// <summary>
        /// 仅推送优惠
        /// </summary>
        ElitePromotionsOnly,

        /// <summary>
        /// 商场会员卡设置
        /// </summary>
        MallCardConfig,


        /// <summary>
        /// 商场会员编辑
        /// </summary>
        MallCardEdit,

        /// <summary>
        /// 商场会员列表
        /// </summary>
        MallCardList,

        /// <summary>
        /// 商场会员审核
        /// </summary>
        MallCardAudit,

        /// <summary>
        /// 会员卡绑定
        /// </summary>
        MallCardBind,

        /// <summary>
        /// 积分礼品编辑
        /// </summary>
        GiftEdit,

        /// <summary>
        /// 积分礼品列表
        /// </summary>
        GiftList,

        /// <summary>
        /// 积分礼品审核
        /// </summary>
        GiftAudit,

        /// <summary>
        /// 积分礼品兑换
        /// lyh@20131022 
        /// </summary>
        GiftExchange,

        /// <summary>
        /// 礼品批量验证
        /// </summary>
        GiftVerifyMulti,

        /// <summary>
        /// 礼品兑换列表
        /// </summary>
        GiftExchangeList,

        /// <summary>
        /// 积分兑换列表
        /// </summary>
        PointExchangeList,

        /// <summary>
        /// 积分兑换审核
        /// </summary>
        PointExchangeAudit,

        /// <summary>
        /// 商场配置
        /// </summary>
        MallConfig,

        /// <summary>
        /// 街区配置
        /// </summary>
        BlockConfig,

        /// <summary>
        /// 街区楼层配置
        /// </summary>
        BlockFloorConfig,

        /// <summary>
        /// 场内停车场列表
        /// </summary>
        MallParkList,

        /// <summary>
        /// 场内停车场配置
        /// </summary>
        MallParkEdit,

        /// <summary>
        /// 通知编辑
        /// </summary>
        NotificationEdit,

        /// <summary>
        /// 通知列表
        /// </summary>
        NotificationList,

        /// <summary>
        /// 通知审核
        /// </summary>
        NotificationAudit,

        /// <summary>
        /// 积分历史列表
        /// </summary>
        PointHistoryList,

        /// <summary>
        /// 积分登记编辑
        /// </summary>
        Point_CheckIn_Edit,

        /// <summary>
        /// 积分登记列表
        /// </summary>
        Point_CheckIn_List,

        /// <summary>
        /// 互动反馈列表
        /// </summary>
        QAList,

        /// <summary>
        /// 互动反馈回复
        /// </summary>
        QAReply,

        /// <summary>
        /// 商场积分规则设置
        /// </summary>
        PointRulesConfig,

        /// <summary>
        /// 游戏列表
        /// </summary>
        GameList,

        /// <summary>
        /// 添加游戏
        /// </summary>
        GameAdd,

        /// <summary>
        /// 编辑游戏
        /// </summary>
        GameEdit,

        /// <summary>
        /// 审核游戏
        /// </summary>
        GameAudit,

        /// <summary>
        /// 获奖列表
        /// </summary>
        GameAwardsList,

        /// <summary>
        /// 游戏兑奖
        /// </summary>
        GameAwardsExchage,

        /// <summary>
        /// 商家获奖列表(验证)
        /// </summary>
        ShopGameAwardsList,

        /// <summary>
        /// 商家游戏兑奖(验证)
        /// </summary>
        ShopGameAwardsExchage,

        /// <summary>
        /// 商场触摸屏图片管理（环球港）
        /// </summary>
        TouchPhotoList,

        /// <summary>
        /// 电影订单管理
        /// </summary>
        MovieOrderManagerList,

        /// <summary>
        /// 团购订单管理
        /// </summary>
        GrouponOrderManagerList,

        /// <summary>
        /// 补发团购券
        /// </summary>
        GrouponReplacementSecurities,

        /// <summary>
        /// 团购退货管理
        /// </summary>
        GrouponRefundManagerList,

        /// <summary>
        /// 团购退款
        /// </summary>
        GrouponRefund,


        /// <summary>
        /// 特卖订单管理
        /// </summary>
        ProductOrderManagerList,

        /// <summary>
        /// 特卖退货管理
        /// </summary>
        ProductRefundManagerList,

        /// <summary>
        /// 车场缴费订单管理
        /// </summary>
        ParkFeeOrderManagerList,

        /// <summary>
        /// 车场缴费支付记录管理
        /// </summary>
        ParkFeePayManagerList,

        /// <summary>
        /// 彩票订单管理
        /// </summary>
        LotteryOrderManagerList,

        /// <summary>
        /// 专属场景列表
        /// </summary>
        WSActivityList,

        /// <summary>
        /// 专属场景编辑
        /// </summary>
        WSActivityEdit,

        /// <summary>
        /// 潮流资讯列表
        /// </summary>
        WSMagazineList,

        /// <summary>
        /// 九宫格编辑
        /// </summary>
        WSNineGridEdit,

        #endregion

        //---------------------------------------------商户管理   
        #region 商户管理
        /// <summary>
        /// 商户管理
        /// </summary>
        ShopManagement_Group,

        /// <summary>
        /// 商户列表
        /// </summary>
        ShopList,

        /// <summary>
        /// 商户编辑
        /// </summary>
        ShopEdit,

        /// <summary>
        /// 商户审核
        /// </summary>
        ShopAudit,

        /// <summary>
        /// 添加商户
        /// </summary>
        ShopAdd,

        /// <summary>
        /// 商户特殊项编辑
        /// </summary>
        ShopSpecialEdit,

        /// <summary>
        /// 商户促销列表
        /// </summary>
        PromotionList,

        /// <summary>
        /// 商户促销编辑
        /// </summary>
        PromotionEdit,

        /// <summary>
        /// 商户促销审核
        /// </summary>
        PromotionAudit,

        /// <summary>
        /// 优惠参与情况列表
        /// </summary>
        PromotionParticipationList,

        /// <summary>
        /// 优惠参与审核
        /// </summary>
        PromotionParticipationAudit,

        /// <summary>
        /// 商户会员卡配置管理
        /// </summary>
        CardPromotionEdit,

        /// <summary>
        /// 商户会员编辑
        /// </summary>
        CardMemberEdit,

        /// <summary>
        /// 商户会员列表
        /// </summary>
        CardMemberList,

        /// <summary>
        /// 商户会员审核
        /// </summary>
        CardMemberAudit,

        /// <summary>
        /// 商户会员卡绑定
        /// </summary>
        ShopCardBind,

        /// <summary>
        /// 商户礼品编辑
        /// </summary>
        ShopGiftEdit,

        /// <summary>
        /// 商户礼品列表
        /// </summary>
        ShopGiftList,

        /// <summary>
        /// 商户礼品审核
        /// </summary>
        ShopGiftAudit,

        /// <summary>
        /// 商户礼品兑换
        /// </summary>
        ShopGiftExchange,

        /// <summary>
        /// 修改商户酷评
        /// </summary>
        ChangeShopScore,

        /// <summary>
        /// 商户配置
        /// </summary>
        ShopConfig,

        /// <summary>
        /// 编辑营业状态和开业时间
        /// </summary>
        OperatingStateEdit,

        ///// <summary>
        ///// 编辑开业时间
        ///// </summary>
        //OpenTimeEdit,



        #endregion

        //---------------------------------------------评论管理   
        #region 评论管理

        /// <summary>
        /// 评论管理
        /// </summary>
        CommentManagement_Group,

        /// <summary>
        /// 评论列表
        /// </summary>
        CommentList,

        /// <summary>
        /// 评论审核
        /// </summary>
        CommentAudit,

        /// <summary>
        /// 评论编辑（回复）
        /// </summary>
        CommentEdit,

        /// <summary>
        /// 评论删除（回复）
        /// </summary>
        CommentDelete,
        #endregion

        //---------------------------------------------App用户管理   
        #region App用户管理
        /// <summary>
        /// App用户管理
        /// </summary>
        MallcooUserManagement_Group,

        /// <summary>
        /// App用户列表
        /// </summary>
        MallcooUserList,

        /// <summary>
        /// App用户编辑
        /// </summary>
        MallcooUserEdit,

        #endregion

        #region 订单管理（餐饮类）
        /// <summary>
        /// 订餐列表
        /// </summary>
        Book_Restaurant_List,
        /// <summary>
        /// 订餐情况
        /// </summary>
        Book_Restaurant_Situation,
        /// <summary>
        /// 检查页面
        /// </summary>
        Book_Restaurant_Check,

        /// <summary>
        /// 订餐列表(编辑)
        /// </summary>
        Book_Restaurant_Edit,
        #endregion

        #region 菜单管理
        /// <summary>
        /// 菜单管理
        /// </summary>
        RestaurantMenu_Group,
        /// <summary>
        /// 菜单列表
        /// </summary>
        RestaurantMenu_List,
        /// <summary>
        /// 菜单编辑
        /// </summary>
        RestaurantMenu_Edit,
        /// <summary>
        /// 菜单类别列表
        /// </summary>
        RestaurantMenuCategory_List,
        /// <summary>
        /// 菜单类别编辑
        /// </summary>
        RestaurantMenuCategory_Edit,
        #endregion

        #region 桌位配置
        /// <summary>
        /// 桌位区域配置
        /// </summary>
        SeatRegion_List,
        /// <summary>
        /// 桌位区域编辑
        /// </summary>
        SeatRegion_Edit,
        /// <summary>
        /// 桌位类型配置
        /// </summary>
        SeatType_List,
        /// <summary>
        /// 桌位类型编辑
        /// </summary>
        SeatType_Edit,
        /// <summary>
        /// 桌位列表
        /// </summary>
        Seat_List,
        /// <summary>
        /// 桌位编辑
        /// </summary>
        Seat_Edit,
        #endregion

        #region 商家详情的设备管理
        /// <summary>
        /// 桌位区域/类型配置
        /// </summary>
        ShopDevice_List,
        #endregion

        #region 商家详情的部门配置
        /// <summary>
        /// 部门管理
        /// </summary>
        ShopDepartment_List,
        /// <summary>
        /// 部门修改
        /// </summary>
        ShopDepartment_Edit,
        /// <summary>
        /// 员工列表
        /// </summary>
        ShopRestaurantUser_List,
        /// <summary>
        /// 员工修改
        /// </summary>
        ShopRestaurantUser_Edit,
        #endregion

        #region 商家详情的班次管理
        /// <summary>
        /// 班次列表
        /// </summary>
        Shift_List,
        /// <summary>
        /// 班次修改
        /// </summary>
        Shift_Edit,
        #endregion

        #region 商家详情的餐段管理
        /// <summary>
        /// 班次列表
        /// </summary>
        MSection_List,
        /// <summary>
        /// 班次修改
        /// </summary>
        MSection_Edit,
        #endregion

        #region 餐饮系统的设备管理
        /// <summary>
        /// 设备列表
        /// </summary>
        ResShopDevice_List,
        /// <summary>
        /// 设备修改
        /// </summary>
        ResShopDevice_Edit,
        #endregion
        #region 餐饮系统的小票模板管理
        /// <summary>
        /// 小票模板列表
        /// </summary>
        ResReportInfo_List,
        /// <summary>
        /// 小票模板修改
        /// </summary>
        ResReportInfo_Edit,
        #endregion
        #region 餐饮系统的帐号管理
        /// <summary>
        /// 餐饮系统自定义角色列表
        /// </summary>
        ResRole_List,
        /// <summary>
        /// 餐饮系统自定义角色修改
        /// </summary>
        ResRole_Edit,
        /// <summary>
        /// 餐饮系统权限列表
        /// </summary>
        ResPermission_List,
        /// <summary>
        /// 餐饮系统权限修改
        /// </summary>
        ResPermission_Edit,
        #endregion
        #region 餐厅设备
        /// <summary>
        /// 餐厅设备管理
        /// </summary>
        RestaurantDevice_Group,
        /// <summary>
        /// 餐厅设备列表
        /// </summary>
        RestaurantDevice_List,
        /// <summary>
        /// 餐厅设备编辑
        /// </summary>
        RestaurantDevice_Edit,
        #endregion

        #region 电影管理
        /// <summary>
        /// 电影列表
        /// </summary>
        Movie_List,

        /// <summary>
        /// 电影编辑
        /// </summary>
        Movie_Edit,

        /// <summary>
        /// 电影排片
        /// </summary>
        Movie_Schedule_List,

        /// <summary>
        /// 电影排片
        /// </summary>
        Movie_Schedule_Edit,
        #endregion

        #region 活动管理(Campaign)

        /// <summary>
        /// 活动管理
        /// </summary>
        Campaign_Group,

        /// <summary>
        /// 奖券列表
        /// </summary>
        Lottery_List,

        /// <summary>
        /// 奖券编辑
        /// </summary>
        Lottery_Edit,

        #endregion

        #region 奖项管理

        /// <summary>
        /// 奖项列表
        /// </summary>
        Prize_List,

        /// <summary>
        /// 奖项编辑
        /// </summary>
        Prize_Edit,

        #endregion

        #region POS盒子
        /// <summary>
        /// 编辑商家参数
        /// </summary>
        PosParaEdit,

        #endregion

        #region 猫酷美食权限

        /// <summary>
        /// 美食商户列表
        /// </summary>
        MS_ShopList,

        /// <summary>
        /// 美食商户编辑
        /// </summary>
        MS_ShopEdit,

        /// <summary>
        /// 美食商户添加
        /// </summary>
        MS_ShopAdd,

        /// <summary>
        /// 美食商户审核
        /// </summary>
        MS_ShopAudit,

        /// <summary>
        /// 修改美食商户酷评
        /// </summary>
        MS_ChangeShopScore,

        /// <summary>
        /// 美食商户会员卡编辑
        /// </summary>
        MS_ShopCardEdit,

        /// <summary>
        /// 美食商户会员列表
        /// </summary>
        MS_ShopCardMemberList,

        /// <summary>
        /// 美食商户会员审核
        /// </summary>
        MS_ShopCardMemberAudit,

        /// <summary>
        /// 打印报表编辑
        /// </summary>
        MS_ReportEdit,

        #endregion

        #region 官网后台管理
        /// <summary>
        /// 新闻管理
        /// </summary>
        NewsList,

        /// <summary>
        /// 新闻发布
        /// </summary>
        NewsEdit,

        /// <summary>
        /// 猫酷点评管理
        /// </summary>
        ReviewList,

        /// <summary>
        /// 猫酷点评编辑
        /// </summary>
        ReviewEdit,

        /// <summary>
        /// APP列表管理
        /// </summary>
        AppList,

        /// <summary>
        /// APP编辑
        /// </summary>
        AppEdit,

        /// <summary>
        /// 网站模板列表管理
        /// </summary>
        TemplateList,

        /// <summary>
        /// 网站模板编辑
        /// </summary>
        TemplateEdit,

        /// <summary>
        /// 网站模板新增
        /// </summary>
        TemplateCreate,

        #endregion

        #region 猫酷互动商场管理系统（CMS-V2）

        /// <summary>
        /// 商家基础信息编辑
        /// </summary>
        ShopBasicEdit,

        /// <summary>
        /// 商家功能开通
        /// </summary>
        ShopConfigEdit,

        /// <summary>
        /// 错误报告处理
        /// </summary>
        ShopReportManage,

        /// <summary>
        /// 错误报告处理
        /// </summary>
        MallReportManage,

        /// <summary>
        /// 影厅编辑
        /// </summary>
        MovieRoomEdit,

        /// <summary>
        /// 每日精选管理(增删改查)
        /// </summary>
        DailyPicksManage,

        /// <summary>
        /// 滚动屏管理(增删改查)（商场）
        /// </summary>
        FocusPhotos,


        /// <summary>
        /// 滚动屏管理(增删改查)（商城）
        /// </summary>
        MMallFocusPhotosEdit,

        /// <summary>
        /// 控制新版商城
        /// </summary>
        Mall_Management,

        /// <summary>
        /// 最热推荐管理(增删改查)
        /// </summary>
        RecommendationsEdit,

        /// <summary>
        /// 团购特卖管理(增删改查)
        /// </summary>
        GroupProductEdit,

        /// <summary>
        /// App首页模板（商场）
        /// </summary>
        TempleteActivityLsit,

        /// <summary>
        /// App首页模板（商场）
        /// </summary>
        TempleteActivityEdit,


        /// <summary>
        /// App首页模板（商城）
        /// </summary>
        MallTempleteActivityLsit,

        /// <summary>
        /// App首页模板（商城）
        /// </summary>
        MallTempleteActivityEdit,

        /// <summary>
        /// 容易网内容管理
        /// </summary>
        RongyiEdit,

        /// <summary>
        /// 容易网内容管理
        /// </summary>
        RongyiActivityEdit,

        /// <summary>
        /// 消息推送(增删改查)
        /// </summary>
        PushMsg,

        #region 短信群发管理

        /// <summary>
        /// 短信群发新增、编辑、删除
        /// </summary>
        MallMessagesEdit,

        /// <summary>
        /// 短信群发列表
        /// </summary>
        MallMessagesList,


        /// <summary>
        /// 短信群发新增、编辑、删除
        /// </summary>
        ShopMessagesEdit,

        /// <summary>
        /// 短信群发列表
        /// </summary>
        ShopMessagesList,

        #endregion

        #region 新品展示

        /// <summary>
        /// 新品展示列表
        /// </summary>
        ShopNewProductList,

        /// <summary>
        /// 新品展示编辑
        /// </summary>
        ShopNewProductEdit,

        #endregion

        #region 团购

        /// <summary>
        /// 团购列表
        /// </summary>
        MallGrouponList,

        /// <summary>
        /// 团购编辑
        /// </summary>
        MallGrouponEdit,

        /// <summary>
        /// 团购审核
        /// </summary>
        MallGrouponAudit,

        /// <summary>
        /// 团购发券
        /// </summary>
        MallGrouponAddCoupon,

        /// <summary>
        /// 团购列表
        /// </summary>
        ShopGrouponList,

        /// <summary>
        /// 团购编辑
        /// </summary>
        ShopGrouponEdit,

        /// <summary>
        /// 团购审核
        /// </summary>
        ShopGrouponAudit,

        /// <summary>
        /// 团购验证
        /// </summary>
        GrouponParticipationAudit,

        /// <summary>
        /// 团购订单列表
        /// </summary>
        ShopGrouponOrderList,

        /// <summary>
        /// 商场团购验证
        /// </summary>
        MallGrouponParticipationAudit,

        /// <summary>
        /// 团购编辑（已签订合同的情况）
        /// </summary>
        GrouponEditForSignContract,

        #endregion

        #region 特卖

        /// <summary>
        /// 特卖审核
        /// </summary>
        ShopProductAudit,

        /// <summary>
        /// 特卖列表
        /// </summary>
        ShopProductList,

        /// <summary>
        /// 特卖编辑
        /// </summary>
        ShopProductEdit,

        /// <summary>
        /// 特卖验证
        /// </summary>
        ProductParticipationAudit,

        /// <summary>
        /// 特卖订单列表
        /// </summary>
        ShopProductOrderList,

        /// <summary>
        /// 特卖库存列表
        /// </summary>
        ProductStoreHistoryList,
        #endregion

        #region 统计

        /// <summary>
        /// 商场会员统计
        /// </summary>
        MallUserStatistics,

        /// <summary>
        /// 商户会员统计
        /// </summary>
        ShopUserStatistics,

        /// <summary>
        /// APP统计
        /// </summary>
        AppStatistics,

        /// <summary>
        /// 餐饮排号统计
        /// </summary>
        QueueStatistics,

        /// <summary>
        /// 餐饮订座统计
        /// </summary>
        BookSeatStatistics,

        /// <summary>
        /// 餐饮点菜统计
        /// </summary>
        OrderDishesStatistics,

        /// <summary>
        /// 活动统计
        /// </summary>
        MallActivityStatistics,

        /// <summary>
        /// 促销统计
        /// </summary>
        ShopPromotionStatistics,

        /// <summary>
        /// 商场团购统计
        /// </summary>
        MallGrouponStatistics,

        /// <summary>
        /// 商户团购统计
        /// </summary>
        ShopGrouponStatistics,

        /// <summary>
        /// 特卖统计
        /// </summary>
        MallProductStatistics,

        /// <summary>
        /// 商户特卖统计
        /// </summary>
        ShopProductStatistics,

        /// <summary>
        /// 商场客流统计
        /// </summary>
        MallCustomerStatistics,

        /// <summary>
        /// 商户客流统计
        /// </summary>
        ShopCustomerStatistics,

        /// <summary>
        /// 电影统计
        /// </summary>
        CinemaStatistics,

        /// <summary>
        /// 商场问卷调查统计
        /// </summary>
        MallQuestionNaireStatistics,

        #endregion

        #region 结算

        /// <summary>
        /// 团购结算
        /// </summary>
        GrouponSettlement,

        /// <summary>
        /// 团购结算编辑管理
        /// </summary>
        GrouponSettlementEdit,

        /// <summary>
        /// 特卖结算
        /// </summary>
        ProductSettlement,

        /// <summary>
        /// 特卖结算编辑管理
        /// </summary>
        ProductSettlementEdit,

        /// <summary>
        /// 电影票结算
        /// </summary>
        MovieSettlement,

        /// <summary>
        /// 电影票结算编辑管理
        /// </summary>
        MovieSettlementEdit,

        /// <summary>
        /// 短信结算
        /// </summary>
        SmsSettlement,

        /// <summary>
        /// 短信结算编辑管理
        /// </summary>
        SmsSettlementEdit,

        #endregion

        #endregion

        #region App反馈管理
        /// <summary>
        /// App反馈列表
        /// </summary>
        AppFeedBackList,
        #endregion


        #region APP信息设置

        /// <summary>
        /// APP信息配置列表
        /// </summary>
        AppInfoList,

        /// <summary>
        /// APP信息配置编辑
        /// </summary>
        AppInfoEdit,

        /// <summary>
        ///  AppSetting配置列表
        /// </summary>
        AppSettingList,


        /// <summary>
        ///  AppSetting配置编辑
        /// </summary>
        AppSettingEdit,

        #endregion

        #region 积分活动管理
        /// <summary>
        /// 积分活动编辑
        /// </summary>
        PointEventEdit,

        /// <summary>
        /// 积分活动列表
        /// </summary>
        PointEventList,

        /// <summary>
        /// 积分活动审核
        /// </summary>
        PointEventAudit,

        #endregion

        #region 汇总活动管理
        /// <summary>
        /// 汇总活动审核
        /// </summary>
        ActivitySummaryAudit,

        /// <summary>
        /// 汇总活动列表
        /// </summary>
        ActivitySummaryList,
        #endregion

        #region 大悦汇-权益管理

        /// <summary>
        /// 权益编辑
        /// </summary>
        RightEdit,

        /// <summary>
        /// 权益列表
        /// </summary>
        RightList,

        /// <summary>
        /// 用户权益列表
        /// </summary>
        UserRightList,

        /// <summary>
        /// 权益验证
        /// </summary>
        UserRightParticipationAudit,

        #endregion

        #region 大悦汇-电子卡管理

        /// <summary>
        /// 电子卡编辑
        /// </summary>
        ECardEdit,

        /// <summary>
        /// 电子卡列表
        /// </summary>
        ECardList,

        /// <summary>
        /// 用户电子卡列表
        /// </summary>
        UserECardList,

        #endregion

        #region 大悦汇-获取条件管理（权益、电子卡）

        /// <summary>
        /// 权益电子卡条件编辑
        /// </summary>
        ConditionEdit,

        /// <summary>
        /// 权益电子卡条件列表
        /// </summary>
        ConditionList,

        #endregion

        #region 大悦汇-签到管理

        /// <summary>
        /// 签到活动编辑
        /// </summary>
        CheckinActivityEdit,

        /// <summary>
        /// 签到活动列表
        /// </summary>
        CheckinActivityList,

        #endregion

        #region 大悦汇-活动礼品管理

        /// <summary>
        /// 活动礼品编辑
        /// </summary>
        ActivityGiftEdit,

        /// <summary>
        /// 活动礼品列表
        /// </summary>
        ActivityGiftList,

        //活动礼品验证
        ActivityGiftParticipationAudit,

        #endregion

        #region 万菱汇 微信

        /// <summary>
        /// 微信菜单列表
        /// </summary>
        WeixinMenuList,

        /// <summary>
        /// 微信菜单编辑
        /// </summary>
        WeixinMenuEdit,

        /// <summary>
        /// 微信关键字列表
        /// </summary>
        WeixinKeywordsList,

        /// <summary>
        /// 微信关键字编辑
        /// </summary>
        WeixinKeywordsEdit,

        /// <summary>
        /// 微信自定义菜单
        /// </summary>
        WeixinSelfmenu,

        /// <summary>
        /// 微信欢迎词列表
        /// </summary>
        WeixinSalutatorysList,

        /// <summary>
        /// 微信欢迎词编辑
        /// </summary>
        WeixinSalutatorysEdit,

        /// <summary>
        /// 微信默认回复列表
        /// </summary>
        WeixinDefaultReplyList,

        /// <summary>
        /// 微信默认回复编辑
        /// </summary>
        WeixinDefaultReplyEdit,

        /// <summary>
        /// 微信带参二维码列表
        /// </summary>
        WeixinParamQRCodeList,

        /// <summary>
        /// 微信带参二维码编辑
        /// </summary>
        WeiXinParamQRCodeEdit,

        /// <summary>
        /// 微信二维码被扫列表
        /// </summary>
        WeixinQRScanRecordList,

        /// <summary>
        /// 微信基础配置编辑
        /// </summary>
        WeixinConfigEdit,

        #endregion

        #region 微信公共账号管理
        /// <summary>
        /// 微信公共账号列表
        /// </summary>
        WeixinMpConfigList,

        /// <summary>
        /// 微信公共账号编辑
        /// </summary>
        WeixinMpConfigEdit,

        #endregion

        #region 特卖商品分类
        /// <summary>
        /// 特卖商品分类编辑
        /// </summary>
        ProductCategoryEdit,

        /// <summary>
        /// 特卖商品分类列表
        /// </summary>
        ProductCategoryList,

        #endregion

        #region 网站模板管理(大悦城官网、xxx官网)
        /// <summary>
        /// 模板编辑
        /// </summary>
        WebTemplateEdit,

        /// <summary>
        /// 模板列表
        /// </summary>
        WebTemplateList,
        /// <summary>
        /// App模板编辑
        /// </summary>
        APPTemplateEdit,
        /// <summary>
        /// APP模板列表
        /// </summary>
        APPTemplateList,

        #endregion

        #region 模板管理


        #endregion

        #region 商户Cube管理

        /// <summary>
        /// Cube列表
        /// </summary>
        CubeShopList,

        /// <summary>
        /// Cube编辑
        /// </summary>
        CubeShopEdit,
        #endregion

        #region portal设置

        /// <summary>
        /// portal页面设置列表
        /// </summary>
        PortalLoginList,

        /// <summary>
        /// portal页面设置编辑
        /// </summary>
        PortalLoginEdit,

        /// <summary>
        /// 发送短信列表
        /// </summary>
        SendMessagesList,

        /// <summary>
        /// 发送短信编辑
        /// </summary>
        SendMessagesEdit,

        /// <summary>
        /// 广告模板编辑
        /// </summary>
        PopTemplateEdit,

        /// <summary>
        /// 广告模板列表
        /// </summary>
        PopTemplateList,

        /// <summary>
        /// Portal规则配置
        /// </summary>
        PortalConfigEdit,

        #endregion

        #region 首页对象配置
        /// <summary>
        /// 区域列表
        /// </summary>
        PageAreaList,

        /// <summary>
        /// 区域编辑
        /// </summary>
        PageAreaEdit,

        /// <summary>
        /// 区域实例列表
        /// </summary>
        PageAreaInstanceList,

        /// <summary>
        /// 区域实例编辑
        /// </summary>
        PageAreaInstanceEdit,


        #endregion

        #region beacon活动管理

        /// <summary>
        /// beacon活动列表
        /// </summary>
        MallEventList,

        /// <summary>
        /// beacon活动修改
        /// </summary>
        MallEventEdit,

        #endregion

        #region 积分体系管理-商场

        /// <summary>
        /// 积分活动编辑
        /// </summary>
        BonusActionEdit,

        /// <summary>
        /// 积分活动列表
        /// </summary>
        BonusActionList,

        /// <summary>
        /// 积分规则编辑
        /// </summary>
        BonusRuleEdit,

        /// <summary>
        /// 积分规则列表
        /// </summary>
        BonusRuleList,

        /// <summary>
        /// 会员消费（后台手动操作）
        /// </summary>
        UserConsumeAdd,

        /// <summary>
        /// 会员加积分（后台手动操作）
        /// </summary>
        UserBonusAdd,

        /// <summary>
        /// 商家奖励
        /// </summary>
        ShopRewardAdd,

        /// <summary>
        /// 商家权益使用
        /// </summary>
        ShopRightUse,

        /// <summary>
        /// 会员积分查询
        /// </summary>
        UserHistoryList,

        /// <summary>
        /// 会员积分导出
        /// </summary>
        UserHistoryExport,

        /// <summary>
        /// 商家积分查询
        /// </summary>
        ShopHistoryList,

        #endregion

        #region 消费-积分体系管理-商场


        /// <summary>
        /// 消费-积分规则编辑
        /// </summary>
        ConsBonusRuleEdit,

        /// <summary>
        /// 消费-积分规则列表
        /// </summary>
        ConsBonusRuleList,

        /// <summary>
        /// 消费-添加会员积分（后台手动操作）
        /// </summary>
        ConsUserConsumeAdd,

        /// <summary>
        /// 消费-会员积分查询
        /// </summary>
        ConsUserHistoryList,

        /// <summary>
        /// 消费-会员积分导出
        /// </summary>
        ConsUserHistoryExport,

        #endregion

        #region 积分体系管理-商家

        /// <summary>
        /// 积分活动编辑
        /// </summary>
        ShopBonusActionEdit,

        /// <summary>
        /// 积分活动列表
        /// </summary>
        ShopBonusActionList,

        /// <summary>
        /// 积分规则编辑
        /// </summary>
        ShopBonusRuleEdit,

        /// <summary>
        /// 积分规则列表
        /// </summary>
        ShopBonusRuleList,

        /// <summary>
        /// 会员消费
        /// </summary>
        ShopUserConsumeAdd,

        /// <summary>
        /// 会员积分查询
        /// </summary>
        ShopUserHistoryList,

        #endregion

        #region  车场管理

        /// <summary>
        /// 发票验证
        /// </summary>
        InvoiceParticipationAudit,

        #endregion

        #region  发放优惠券管理

        /// <summary>
        /// 发放优惠券查询
        /// </summary>
        CouponGrantList,
        /// <summary>
        /// 发放优惠券编辑
        /// </summary>
        CouponGrantEdit,


        #endregion

        #region 微信相关
        /// <summary>
        /// 微信消息列表
        /// </summary>
        WeixinUserMessageList,

        /// <summary>
        /// 微信活动列表
        /// </summary>
        WeixinActivityList,

        #endregion

        #region 商城图片管理

        /// <summary>
        ///商城图片管理
        /// </summary>
        PhotoList,

        #endregion

        #region 问卷相关

        /// <summary>
        /// 问卷题目列表
        /// </summary>
        QuestionList,

        /// <summary>
        ///问卷题目编辑 
        /// </summary>
        QuestionEdit,

        /// <summary>
        /// 问卷编辑
        /// </summary>
        QuestionNaireEdit,
        /// <summary>
        /// 问卷列表
        /// </summary>
        QuestionNaireList,

        /// <summary>
        /// 问卷用户列表
        /// </summary>
        QuestionNaireUserList,
        #endregion

        #region 商场AP点信息

        /// <summary>
        ///商场AP点信息
        /// </summary>
        MallAPInfoList,

        #endregion

        #region  页面浏览来源

        /// <summary>
        /// 页面浏览来源统计
        /// </summary>      
        PageViewLoglist,

        #endregion

        #region Pos小票拍照积分

        /// <summary>
        /// Pos小票拍照积分编辑
        /// </summary>      
        PosTicketBonusEdit,

        /// <summary>
        /// Pos小票拍照积分列表
        /// </summary>      
        PosTicketBonusList,

        #endregion

        #region 礼品管理

        /// <summary>
        /// 礼品编辑
        /// </summary>      
        GiftVerifyHistoryEdit,

        /// <summary>
        /// 礼品列表
        /// </summary>      
        GiftVerifyHistoryList,

        #endregion

        #region 第三方控件管理

        /// <summary>
        /// 第三方验证码上传
        /// </summary>      
        CouponVCodeUpload,

        /// <summary>
        /// 第三方验证码列表
        /// </summary>
        CouponVCodeList,


        #endregion

        #region  关键字管理
        /// <summary>
        /// 关键字编辑
        /// </summary>
        KeyWrodEdit,

        /// <summary>
        /// 关键字列表
        /// </summary>
        KeyWrodList,

        #endregion

        #region  关键字管理

        #endregion

        #region 商城管理

        /// <summary>
        /// 商城管理
        /// </summary>
        EMall_Menu,
        /// <summary>
        /// 商品编辑
        /// </summary>
        ItemEdit,

        /// <summary>
        /// 商品列表
        /// </summary>
        ItemList,

        /// <summary>
        /// SKU编辑
        /// </summary>
        SkuEdit,

        /// <summary>
        /// SKU列表
        /// </summary>
        SkuList,

        /// <summary>
        /// SKU属性列表
        /// </summary>
        AttributeList,

        /// <summary>
        /// SKU属性编辑
        /// </summary>
        AttributeEdit,

        /// <summary>
        /// 属性列表
        /// </summary>
        PropertyList,

        /// <summary>
        /// 属性编辑
        /// </summary>
        PropertyEdit,

        /// <summary>
        /// 分类SKU属性列表
        /// </summary>
        CategoryAttributeList,

        /// <summary>
        /// 分类SKU属性编辑
        /// </summary>
        CategoryAttributeEdit,

        /// <summary>
        /// 运费模板列表
        /// </summary>
        FreightTemplateList,

        /// <summary>
        /// 运费模板编辑
        /// </summary>
        FreightTemplateEdit,

        /// <summary>
        /// 结算列表
        /// </summary>
        SettlementList,

        /// <summary>
        /// 结算操作
        /// </summary>
        SettlementEdit,

        /// <summary>
        /// 商品分类编辑
        /// </summary>
        CategoryEdit,

        /// <summary>
        /// 商户商品分类编辑
        /// </summary>
        ShopCategoryEdit,

        /// <summary>
        /// 商户商品分类关联编辑
        /// </summary>
        CategoryRelationEdit,

        /// <summary>
        /// 提货券验证
        /// </summary>
        CouponVerifyList,

        #region 预付卡

        /// <summary>
        /// 预付卡列表
        /// </summary>
        PrePaidCardList,

        /// <summary>
        /// 预付卡编辑
        /// </summary>
        PrePaidCardEdit,

        /// <summary>
        /// 预付卡订单列表
        /// </summary>
        PrePaidCardOrderList,

        /// <summary>
        /// 预付卡密钥列表
        /// </summary>
        SecretKeyList,

        /// <summary>
        /// 预付卡密钥编辑
        /// </summary>
        SecretKeyEdit,

        #endregion

        /// <summary>
        /// 商品评价列表
        /// </summary>
        OrderEvaluationList,
        /// <summary>
        /// 商品分析报表
        /// </summary>
        ItemAnalysisReport,

        /// <summary>
        /// 数据字典列表
        /// </summary>
        CommonDictList,
        /// <summary>
        /// 数据字典编辑
        /// </summary>
        CommonDictEdit,

        /// <summary>
        /// 商品精选
        /// </summary>
        ItemChosenCategoryEdit,

        /// <summary>
        /// 分类精选
        /// </summary>
        CategoryChosenList,

        #region 订单管理
        /// <summary>
        /// 订单查看功能
        /// </summary>
        OrderView,
        /// <summary>
        /// 订单明细查看功能
        /// </summary>
        OrderDetailView,
        /// <summary>
        /// 订单关闭
        /// </summary>
        OrderClose,
        /// <summary>
        /// 订单发货
        /// </summary>
        OrderSend,
        /// <summary>
        /// 订单退款审核
        /// </summary>
        OrderReturnAudit,
        /// <summary>
        /// 订单退款确认
        /// </summary>
        OrderReturnConfirm,
        /// <summary>
        /// 修改订单价格
        /// </summary>
        OrderUpdatePrice,
        /// <summary>
        /// 商户订单结算确认
        /// </summary>
        OrderSettlement,
        /// <summary>
        /// 订单结算查询
        /// </summary>
        OrderSettlementList,
        /// <summary>
        /// 订单结算编辑
        /// </summary>
        OrderSettlementEdit,

        #endregion

        #endregion

        #region 礼品分类
        /// <summary>
        /// 商场礼品分类编辑
        /// </summary>
        MallGiftCategoryEdit,

        /// <summary>
        /// 商场礼品分类列表
        /// </summary>
        MallGiftCategoryList,

        /// <summary>
        /// 商户礼品分类编辑
        /// </summary>
        ShopGiftCategoryEdit,

        /// <summary>
        /// 商户礼品分类列表
        /// </summary>
        ShopGiftCategoryList,

        #endregion

        #region 活动设置积分

        /// <summary>
        /// 活动积分
        /// </summary>
        ActivityBonus,

        #endregion

        #region 商场业态
        /// <summary>
        /// 业态列表
        /// </summary>
        MallCategoryList,

        /// <summary>
        /// 业态编辑
        /// </summary>
        MallCategoryEdit,


        #endregion

        #region 用户勋章管理

        /// <summary>
        /// 用户勋章编辑
        /// </summary>
        UserTitleEdit,

        /// <summary>
        /// 用户勋章列表
        /// </summary>
        UserTitleList,

        /// <summary>
        /// 用户勋章等级编辑
        /// </summary>
        UserTitleGradeEdit,

        /// <summary>
        /// 用户勋章等级列表
        /// </summary>
        UserTitleGradeList,

        /// <summary>
        /// 用户勋章等级规则编辑
        /// </summary>
        UserGradeRuleEdit,

        /// <summary>
        /// 用户勋章等级规则列表
        /// </summary>
        UserGradeRuleList,

        /// <summary>
        /// 用户勋章列表
        /// </summary>
        UserGradeRelationList,

        #endregion

        #region 账单标语

        /// <summary>
        /// 账单标语编辑
        /// </summary>
        BillSloganEdit,

        #endregion

        #region 促销规则

        /// <summary>
        /// 满减-编辑
        /// </summary>
        PromMinusRuleEdit,

        /// <summary>
        /// 满减-列表
        /// </summary>
        PromMinusRuleList,

        /// <summary>
        /// 满赠-编辑
        /// </summary>
        PromGiftRuleEdit,

        /// <summary>
        /// 满赠-列表
        /// </summary>
        PromGiftRuleList,

        /// <summary>
        /// 满减-审核
        /// </summary>
        PromMinusRuleCheckList,

        /// <summary>
        /// 满赠-审核
        /// </summary>
        PromGiftRuleCheckList,

        #endregion

        #region 活动报名

        //向参与活动的报名者发放优惠券
        PPInfoGrant,

        #endregion

        #region 新版游戏

        /// <summary>
        /// 游戏列表
        /// </summary>
        NewGameList,

        /// <summary>
        /// 添加游戏
        /// </summary>
        NewGameAdd,

        /// <summary>
        /// 编辑游戏
        /// </summary>
        NewGameEdit,

        /// <summary>
        /// 审核游戏
        /// </summary>
        NewGameAudit,

        /// <summary>
        /// 获奖列表（商场）
        /// </summary>
        NewGameAwardCouponList,

        //中奖列表
        NewGameAwardList,

        /// <summary>
        /// 游戏兑奖（商场）
        /// </summary>
        NewGameAwardCouponVerify,

        /// <summary>
        /// 获奖列表（商家）
        /// </summary>
        NewGameAwardCouponListShop,

        /// <summary>
        /// 游戏兑奖（商家）
        /// </summary>
        NewGameAwardCouponVerifyShop,

        /// <summary>
        ///抽奖机会发放 
        /// </summary>
        ChanceGrantEdit,

        /// <summary>
        /// 抽奖机会列表
        /// </summary>
        ChanceGrantList,

        /// <summary>
        /// 抽奖记录列表
        /// </summary>
        AwardInfoList,


        /// <summary>
        /// 每日中奖列表
        /// </summary>
        DayAwardInfoList,


        /// <summary>
        /// 每日抽奖列表
        /// </summary>
        DrawAwardOfDayList,

        /// <summary>
        /// 第三方兑换码列表
        /// </summary>
        ThirdCodeList,

        /// <summary>
        /// 第三方兑换码编辑
        /// </summary>
        ThirdCodeEdit,

        /// <summary>
        /// 
        /// </summary>
        GameModifyCoupon,

        #endregion

        #region Mall新闻管理

        /// <summary>
        /// 新闻分类列表
        /// </summary>
        MallNewsCategoryList,

        /// <summary>
        /// 新闻分类编辑
        /// </summary>
        MallNewsCategoryEdit,

        /// <summary>
        /// 新闻列表
        /// </summary>
        MallNewsList,

        /// <summary>
        /// 新闻编辑
        /// </summary>
        MallNewsEdit,

        /// <summary>
        /// 新闻审核
        /// </summary>
        MallNewsAudit,

        #endregion

        #region 系统基础字典管理

        /// <summary>
        /// 字典编辑
        /// </summary>
        BasicDictEdit,

        /// <summary>
        /// 字典列表
        /// </summary>
        BasicDictList,

        /// <summary>
        /// 字典编辑(商场)
        /// </summary>
        MallBasicDictEdit,

        /// <summary>
        /// 字典列表（商场）
        /// </summary>
        MallBasicDictList,

        #endregion

        #region 消息推送管理

        #region 消息配置

        /// <summary>
        /// 模板分类列表
        /// </summary>
        MsgCategoryList,

        /// <summary>
        /// 模板分类编辑
        /// </summary>
        MsgCategoryEdit,

        /// <summary>
        /// 微信模板消息列表
        /// </summary>
        WMSTemplateList,

        /// <summary>
        /// 微信模板消息编辑
        /// </summary>
        WMSTemplateEdit,

        /// <summary>
        /// 短信模板消息列表
        /// </summary>
        SMSTemplateList,

        /// <summary>
        /// 短信模板消息编辑
        /// </summary>
        SMSTemplateEdit,

        /// <summary>
        /// 消息内容列表
        /// </summary>
        MsgContentList,

        /// <summary>
        /// 消息内容编辑
        /// </summary>
        MsgContentEdit,

        /// <summary>
        /// 短消息发送列表
        /// </summary>
        SMSHistoryList,

        #endregion

        #region  消息推送

        /// <summary>
        /// 消息推送列表
        /// </summary>
        PushMessageList,

        /// <summary>
        /// 消息推送编辑
        /// </summary>
        PushMessageEdit,

        #endregion

        #endregion

        #region APP广告内容配置

        /// <summary>
        /// APP广告列表
        /// </summary>
        APPAdvertisementList,

        /// <summary>
        /// APP广告编辑
        /// </summary>
        APPAdvertisementEdit,

        #endregion

        #region 微信服务器配置管理
        /// <summary>
        /// 微信服务器配置列表
        /// </summary>
        WeixinMpServiceList,

        /// <summary>
        /// 微信服务器配置编辑
        /// </summary>
        WeixinMpServiceEdit,

        #endregion

        #region 特殊功能权限

        /// <summary>
        /// 批量开设商家账号
        /// </summary>
        CreateShopAccounts,

        #endregion

        #region BI权限控制
        /// <summary>
        /// 导出
        /// </summary>
        BIExport,
        /// <summary>
        /// 搜索列表
        /// </summary>
        BISearchList,
        /// <summary>
        /// 分页
        /// </summary>
        BIPaging,
        /// <summary>
        /// 精确搜索
        /// </summary>
        KeySearch,
        /// <summary>
        /// 下载
        /// </summary>
        BIDownLoad,

        /// <summary>
        /// 全部用户按钮
        /// </summary>
        PersonAllUserBtn,

        /// <summary>
        /// app用户按钮
        /// </summary>
        PersonAppUserBtn,

        /// <summary>
        /// 微信用户按钮
        /// </summary>
        PersonWXUserBtn,

        /// <summary>
        /// 短信用户按钮
        /// </summary>
        PersonSMSUserBtn,

        /// <summary>
        /// 发短信
        /// </summary>
        PersonSendBySMS,

        /// <summary>
        /// 发微信
        /// </summary>
        PersonSendByWX,
        /// <summary>
        /// 推送app
        /// </summary>
        PersonSendByAPP,

        #endregion

        #region 集团商场管理
        /// <summary>
        /// 集团商场列表
        /// </summary>
        GroupMallList,

        /// <summary>
        /// 集团商场列表
        /// </summary>
        GroupMallEdit,





        #endregion

        #region 猫酷会员管理


        /// <summary>
        /// 商场会员卡配置
        /// </summary>
        MallCardEditor,


        /// <summary>
        /// 会员列表
        /// </summary>
        List,

        /// <summary>
        /// 会员列表编辑
        /// </summary>
        Edit,


        #endregion

        #region 支付管理
        /// <summary>
        /// 支付宝配置功能
        /// </summary>
        AliPayEdit,
        /// <summary>
        /// 支付宝支付列表
        /// </summary>
        AliPayList,

        /// <summary>
        /// 银联支付
        /// </summary>
        UnionPayList,

        /// <summary>
        /// 银联支付配置
        /// </summary>
        UnionPayEdit,

        /// <summary>
        /// 银联全渠道支付
        /// </summary>
        UnionPayAllWayList,

        /// <summary>
        /// 银联全渠道支付配置
        /// </summary>
        UnionPayAllWayEdit,

        /// <summary>
        /// 微信开放平台
        /// </summary>
        WeixinPayList,

        /// <summary>
        /// 微信开放平台配置
        /// </summary>
        WeixinPayEdit,


        /// <summary>
        /// 微信公众平台
        /// </summary>
        MpPayList,

        /// <summary>
        /// 微信公众平台配置
        /// </summary>
        MpPayEdit,

        /// <summary>
        /// 商场支付列表
        /// </summary>
        PayTargetTypeList,

        /// <summary>
        /// 商场支付编辑
        /// </summary>
        PayTargetTypeEdit,

        #endregion

        #region 研发管理

        /// <summary>
        /// 友盟推送配置
        /// </summary>
        UMPushConfig,

        /// <summary>
        /// App版本配置
        /// </summary>
        AppVersion,

        /// <summary>
        /// App版本配置修改
        /// </summary>
        AppVersionEdit,

        #endregion


        #region 密钥管理

        /// <summary>
        /// 商场密钥修改
        /// </summary>
        MallSecretEdit,

        /// <summary>
        /// 商场密钥列表
        /// </summary>
        MallSecretList,

        #endregion

        #region BI纬度管理

        /// <summary>
        /// 商家纬度修改
        /// </summary>
        BIShopLatitudeEdit,

        /// <summary>
        /// 商家纬度列表
        /// </summary>
        BIShopLatitudeList,

        #endregion

        #region 查看订单日志
        /// <summary>
        /// 查看电影票订单日志
        /// </summary>
        MovieOrderLog,

        /// <summary>
        /// 查看团购订单日志
        /// </summary>
        GrouponOrderLog,

        /// <summary>
        /// 查看特卖订单日志
        /// </summary>
        ProductOrderLog,

        /// <summary>
        /// 停车场订单日志
        /// </summary>
        ParkFeeOrderLog,
        #endregion

        #region 设备管理

        /// <summary>
        /// 探针管理列表
        /// </summary>
        ShopProbeList,

        /// <summary>
        /// 探针编辑
        /// </summary>
        ProdeEdit,

        /// <summary>
        /// 查看探针信息
        /// </summary>
        LookPordeInfo,
        #endregion

        #region 省市区-区域管理
        /// <summary>
        /// 区域管理
        /// </summary>
        RegionList,

        #endregion

        #region //退订管理
        /// <summary>
        /// 退订管理列表
        /// </summary>
        TDManageList,

        /// <summary>
        /// 退订管理列表管理
        /// </summary>
        TDManageEdit,

        #endregion

        #region 账户申请管理
        /// <summary>
        /// 账户申请列表
        /// </summary>
        MallRegApplyList,
        /// <summary>
        /// 账户申请编辑
        /// </summary>
        MallRegApplyEdit,
        /// <summary>
        /// 账户申请审核
        /// </summary>
        MallRegApplyAudit,
        #endregion

        #region 配置中心
        /// <summary>
        /// 配置中心
        /// </summary>
        ConfigCenter,
        #endregion

        #region Pos盒子配置
        /// <summary>
        /// Pos带参二维码管理
        /// </summary>
        ShopPosConfigList,
        /// <summary>
        /// 编辑Pos二维码
        /// </summary>
        ShopPosConfigEdit,
        /// <summary>
        /// 批量刷新Pos二维码
        /// </summary>
        ShopPosConfigRefresh,
        #endregion

        #region 积分规则管理
        /// <summary>
        /// 消费积分规则列表
        /// </summary>
        MBonusRuleList,
        /// <summary>
        /// 消费积分规则新增、编辑、复制、删除
        /// </summary>
        MBonusRuleEdit,
        #endregion

        //---------------------------------------------------------------------------
        /// <summary>
        /// 升降级记录
        /// </summary>
        GradeRecordList,

        /// <summary>
        /// 站点信息
        /// </summary>
        SiteList,

        /// <summary>
        /// 活跃积分规则列表
        /// </summary>
        ActiveBonusRuleList,

        /// <summary>
        /// 活跃积分规则编辑
        /// </summary>
        ActiveBonusRuleEdit,

        /// <summary>
        /// 积分清除历史
        /// </summary>
        BonusClearHistoryList,

        /// <summary>
        /// 积分清除历史导出
        /// </summary>
        BonusClearHistoryExport,

        //-------------------弱口令
        /// <summary>
        /// 弱口令列表
        /// </summary>
        WeakPasswordUserList,

        /// <summary>
        /// 弱口令导出
        /// </summary>
        ExportListView,

        /// <summary>
        /// 强化弱口令
        /// </summary>
        StrengthenPwd,

        /// <summary>
        /// 弱口令导入
        /// </summary>
        WeakPasswordImport,


        保底用勿删,
    }
}
