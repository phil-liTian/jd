namespace Mc.Invite.MP.WebSite.Util
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        #region 积分规则
        /// <summary>
        /// 积分兑换规则设置
        /// </summary>
        PointExchangeRulesEdit,
        #endregion

        #region 积分兑换记录
        /// <summary>
        /// 兑换记录列表
        /// </summary>
        ExchangeRecordList,

        #endregion

        #region Custom站点
        /// <summary>
        /// 商场扩展信息配置 列表
        /// </summary>
        MallExtentionConfigList,
        /// <summary>
        /// 商场扩展信息配置 编辑
        /// </summary>
        MallExtentionConfigEdit,
        /// <summary>
        /// 商场扩展信息配置 删除
        /// </summary>
        MallExtentionConfigDelete,
        /// <summary>
        /// 微信会员卡配置 列表
        /// </summary>
        WeiXinMemberCardConfigList,
        /// <summary>
        /// 微信会员卡配置 编辑
        /// </summary>
        WeiXinMemberCardConfigEdit,
        /// <summary>
        /// 微信会员卡配置 删除
        /// </summary>
        WeiXinMemberCardConfigDelete,
        /// <summary>
        /// 微信会员卡支付即会员 管理
        /// </summary>
        WeiXinMemberCardPayGiveCard,
        /// <summary>
        /// 微信会员卡-特殊权限
        /// </summary>
        WeiXinMemberCardDevelop,
        /// <summary>
        /// 定制 储蓄卡
        /// </summary>
        CustomDepositCard,
        /// <summary>
        /// 定制 储蓄卡 会员列表
        /// </summary>
        CustomDepositMemberList,
        /// <summary>
        /// 定制 储蓄卡 充值记录列表
        /// </summary>
        CustomDepositPayList,



        #endregion

        #region 后台定制
        /// <summary>
        /// 后台定制功能列表
        /// </summary>
        CustomModuleList,

        /// <summary>
        /// 商场模块授权
        /// </summary>
        GrantModule,

        /// <summary>
        /// 轮播图
        /// </summary>
        FocusPhotoList,

        /// <summary>
        /// 分类管理
        /// </summary>
        CategoryList,
        /// <summary>
        /// 勋章管理
        /// </summary>
        MedalList,
        /// <summary>
        /// 标签列表
        /// </summary>
        KeywordList,

        /// <summary>
        /// 内容分类列表
        /// </summary>
       //CustomArticleCateogryList,
        /// <summary>
        /// 内容分类编辑
        /// </summary>
        //CustomArticleCateogryEdit,
        /// <summary>
        /// 内容列表
        /// </summary>
        CustomArticleList,
        /// <summary>
        /// 内容编辑
        /// </summary>
        CustomArticleEdit,
        /// <summary>
        /// 评论/回复列表
        /// </summary>
        //CustomArticleCommentList,

        /// <summary>
        /// 打卡点
        /// </summary>
        ClockInPointList,

        /// <summary>
        /// 运动云设备管理列表
        /// </summary>
        EquipmentList,

        /// <summary>
        /// 二维码导航列表
        /// </summary>
        QRNavigatorList,

        /// <summary>
        /// 被邀请人奖励
        /// </summary>
        InviteFriendsReward,

        /// <summary>
        /// 邀请有礼 标准产品
        /// </summary>
        InviteActivityList,

        /// <summary>
        /// 邀请有礼 标准产品 编辑
        /// </summary>
        InviteActivityEdit,

        /// <summary>
        /// 邀新 学生认证邀新
        /// </summary>
        StudentInvitationList,

        /// <summary>
        /// 编辑
        /// </summary>
        StudentInvitationEdit,

        /// <summary>
        /// 学生邀新被邀请人
        /// </summary>
        StudentInvitationFriendsReward,



        #region 生日礼升级礼
        /// <summary>
        /// 定制 生日礼升级礼发券规则
        /// </summary>
        CustomBirthdayGiftCouponList,

        /// <summary>
        /// 定制 新增 生日礼升级礼发券页面
        /// </summary>
        CustomBirthdayGiftCouponAdd,

        /// <summary>
        /// 定制 新增 生日礼升级礼券 投放
        /// </summary>
        CustomBirthdayGiftCouponPutIn,

        /// <summary>
        /// 定制 生日礼升级礼券 投放 分组 列表
        /// </summary>
        CustomBirthdayGiftCouponGroupList,

        /// <summary>
        /// 定制 生日礼升级礼 分组
        /// </summary>
        CustomBirthdayGiftCouponAddGroup,

        /// <summary>
        /// 定制 生日礼升级礼 分组 保存
        /// </summary>
        CustomBirthdayGiftCouponAddGroupSave,

        /// <summary>
        /// 定制 生日礼升级礼 分组 编辑
        /// </summary>
        CustomBirthdayGiftCouponEditGroup,

        #endregion

        #region 朝阳大悦城小程序首页相关后台配置
        /// <summary>
        /// 定制 兴趣标签维护
        /// </summary>
        CustomDYCInterestTag,
        /// <summary>
        /// 定制模板管理
        /// </summary>
        CustomDYCModuleConfigList,
        CustomDYCModuleConfigEdit,
        /// <summary>
        /// 定制 分类配置
        /// </summary>
        CustomDYCCategoryList,
        CustomDYCCategoryEdit,

        /// <summary>
        /// 定制 热门活动维护
        /// </summary>
        CustomDYCHotEvents,
        CustomDYCHotEventEdit,

        /// <summary>
        /// 定制 课程维护
        /// </summary>
        CustomDYCCourseList,
        CustomDYCCourseEdit,

        /// <summary>
        /// 定制 专属换礼
        /// </summary>
        CustomDYCPrivilegeGifts,
        CustomDYCPrivilegeGiftEdit,
        #endregion

        #region 朝阳大悦城
        /// <summary>
        /// 大悦城-发送定制微信模板消息
        /// </summary>
        CustomDYCSendWeChatTemplateMessage,
        #endregion

        #region 城市会员权益
        /// <summary>
        /// 内容列表
        /// </summary>
        CityMembershipRightsList,
        /// <summary>
        /// 内容编辑
        /// </summary>
        CityMembershipRightsEdit,

        /// <summary>
        /// 内容编辑
        /// </summary>
        CityMedalList,
        /// <summary>
        /// 内容编辑
        /// </summary>
        CityMedalEdit,
        #endregion

        #region Tab组件配置
        /// <summary>
        /// Tab组件配置
        /// </summary>
        TabModuleConfig,
        #endregion

        #endregion

        #region 扫码积分记录
        ScanQrRecord,
        #endregion

        #region 会员任务
        /// <summary>
        /// 会员任务列表
        /// </summary>
        MemberQuestList,
        /// <summary>
        /// 编辑会员任务
        /// </summary>
        MemberQuestEdit,
        /// <summary>
        /// 删除会员任务
        /// </summary>
        MemberQuestDelete,
        /// <summary>
        /// 编辑会员任务V3
        /// </summary>
        MemberQuestEditV3,
        #endregion

        #region 二维码开通指定会员
        /// <summary>
        /// 会员卡列表
        /// </summary>
        QROpenMallCardList,
        /// <summary>
        /// 会员卡信息编辑
        /// </summary>
        QROpenMallCardEdit,
        #endregion

        #region 物品租借
        /// <summary>
        /// 物品租借全局配置
        /// </summary>
        LeaseConfigEdit,
        /// <summary>
        /// 租借物品 列表
        /// </summary>
        LeaseItemList,
        /// <summary>
        /// 租借物品 编辑
        /// </summary>
        LeaseItemEdit,
        /// <summary>
        /// 租借物品 删除
        /// </summary>
        //LeaseItemDelete,
        /// <summary>
        /// 租借订单 列表
        /// </summary>
        LeaseOrderList,
        /// <summary>
        /// 租借订单 操作
        /// </summary>
        LeaseOrderEdit,
        /// <summary>
        /// 租借 猫管家接口
        /// </summary>
        LeaseOrderOA,
        #endregion

        #region 车位预约
        ///// <summary>
        ///// 车位预约全局配置
        ///// </summary>
        //ParkingConfigEdit,
        /// <summary>
        /// 停车区域 列表
        /// </summary>
        ParkingAreaList,
        /// <summary>
        /// 停车区域 编辑
        /// </summary>
        ParkingAreaEdit,
        /// <summary>
        /// 车位预约订单 列表
        /// </summary>
        ParkingReservationOrderList,
        /// <summary>
        /// 车位预约订单 操作
        /// </summary>
        ParkingReservationOrderEdit,
        #endregion

        #region 兴业太古汇
        /// <summary>
        /// 券同步配置列表
        /// </summary>
        XYTGHGiftCouponSettingList,
        /// <summary>
        /// 券同步配置修改
        /// </summary>
        XYTGHGiftCouponSettingEdit,
        /// <summary>
        /// 券同步配置新增
        /// </summary>
        XYTGHGiftCouponSettingAdd,
        /// <summary>
        /// 券同步配置删除
        /// </summary>
        XYTGHGiftCouponSettingRemove,
        /// <summary>
        /// 券记录列表
        /// </summary>
        XYTGHGiftCouponRecordList,
        /// <summary>
        /// 券审计报表配置列表
        /// </summary>
        XYTGHGiftCouponAuditSettingList,
        /// <summary>
        /// 券审计报表配置修改
        /// </summary>
        XYTGHGiftCouponAuditSettingEdit,
        /// <summary>
        /// 券审计报表配置修改
        /// </summary>
        XYTGHGiftCouponAuditSettingDelete,
        /// <summary>
        /// 券审计报表配置新增
        /// </summary>
        XYTGHGiftCouponAuditSettingAdd,
        /// <summary>
        /// 券审计报表-列表
        /// </summary>
        XYTGHGiftCouponAuditReportList,
        /// <summary>
        /// 券审计报表-导出
        /// </summary>
        XYTGHGiftCouponAuditReportExport,
        /// <summary>
        /// 兴业太古汇-定制券同步数据导入权限
        /// </summary>
        XYTGHGiftCouponImport,
        /// <summary>
        /// 券同步配置-导入
        /// </summary>
        XYTGHGiftCouponSettingImport,
        /// <summary>
        /// 券同步记录-导入
        /// </summary>
        XYTGHGiftCouponRecordImport,
        #endregion

        #region 太古里
        /// <summary>
        /// 太古里满赠核销报表
        /// </summary>
        TaikooLiReport,
        /// <summary>
        /// 太古里会员升降级报表
        /// </summary>
        TaikooLiMallCardGradeChangeReport,
        /// <summary>
        /// 太古里报表—开发权限
        /// </summary>
        TaikooLiReport_Develop,
        /// <summary>
        /// 太古里定制问卷--问卷列表
        /// </summary>
        SurveyActivityList,
        /// <summary>
        /// 太古里定制问卷--问卷编辑
        /// </summary>
        SurveyActivityEdit,
        /// <summary>
        /// 太古里定制问卷--问卷奖励列表
        /// </summary>
        SurveyRecord,
        /// <summary>
        /// 太古里定制问卷--问卷奖励重发
        /// </summary>
        SurveyRepeatSendReward,
        #endregion

        #region 新城
        XCBIReport,
        #endregion

        #region 会员功能定制

        /// <summary>
        /// 会员卡等级变更处理黑名单
        /// </summary>
        MallCardGradeChangeBlackList,

        /// <summary>
        /// 会员注销加密功能
        /// </summary>
        MallCardUnRegisterAdmin,

        #endregion

        #region 开卡送积分送券等等定制
        /// <summary>
        /// 渠道
        /// </summary>
        ChannelTypeList,
        /// <summary>
        /// 奖励配置
        /// </summary>
        RewardConfigList,
        #endregion

        #region 旅悦荟
        /// <summary>
        /// 卷配置列表
        /// </summary>
        LyhCouponSets,
        /// <summary>
        /// 卷修改
        /// </summary>
        LyhCouponSetEdit,
        /// <summary>
        /// 卷添加
        /// </summary>
        LyhCouponSetAdd,
        /// <summary>
        /// 卷删除
        /// </summary>
        LyhCouponSeDel,
        /// <summary>
        /// 现金券 领取日志
        /// </summary>
        LyhCashCouponLog,
        #endregion

        #region 贵阳花果园
        GyhgyPrizes,
        HGYCustomArticle,
        #endregion

        #region 天汇
        TianHuiReport,
        /// <summary>
        /// 天汇广场会员查询
        /// </summary>
        QueryMemberDetail,
        #endregion

        #region 红唐
        /// <summary>
        /// 红唐充值记录
        /// </summary>
        HTangRecharge,
        #endregion
        #region 吾悦会员统计报表
        WuYueNorthMemberReport,
        WuYueSouthMemberReport,
        WuYueMonthMemberReport,
        #endregion
        #region 瀑布流商户可空
        WaterFallEmpty,
        #endregion
        #region 客服台积分换礼
        CsTicketBonusList,
        ConsBonusHistoryEdit,
        #endregion
        #region 上海环球港-储值卡绑定记录
        /// <summary>
        /// 储值卡绑定记录
        /// </summary>
        ShhqgVirtualCard,
        #endregion
        #region 青岛金茂-标签积分配置
        /// <summary>
        /// 标签积分规则列表
        /// </summary>
        QDJinMaoTagsBonusRuleList,
        /// <summary>
        /// 标签积分规则添加
        /// </summary>
        QDJinMaoTagsBonusRuleEdit,
        #endregion

        #region 青岛金茂 会员签到活动
        JMClockInActivityList,
        JMClockInActivityEdit,
        #endregion
        //厦门加州商业广场会员冻结列表
        XMJZFreezeMembersList,
        ChangshaIFSLotteryCustomManage,

        #region 客服台满赠
        IncentiveList,
        #endregion

        #region 仁恒置地 电商订单表
        ChengDuYanlordTradeStatistic,
        #endregion

        #region 仁恒置地定制
        /// <summary>
        /// 消费核账发券-列表
        /// </summary>
        ChengDuYanlordConsumeCouponList,
        /// <summary>
        /// 消费核账发券-特殊管理权限
        /// </summary>
        ChengDuYanlordConsumeCouponListAdmin,
        #endregion

        #region 日志
        /// <summary>
        /// 扫码积分错误日志
        /// </summary>
        QRBonusErrorLog,
        #endregion

        #region 社群营销
        //圈子列表
        CircleList,
        //圈子编辑
        CircleEdit,
        //话题列表
        TopicList,
        //话题编辑
        TopicEdit,
        //内容发布列表
        CommunityContentList,
        /// <summary>
        /// 社群配置
        /// </summary>
        CommunityConfig,
        #endregion

        #region 小程序定制模块
        /// <summary>
        /// 模块列表
        /// </summary>
        CustomMiniProgramModuleList,
        /// <summary>
        /// 模块编辑
        /// </summary>
        CustomMiniProgramModuleEdit,
        /// <summary>
        /// 模块编辑-开发
        /// </summary>
        CustomMiniProgramModuleEditDevelop,
        #endregion

        #region 套餐大礼包
        PackageSpreeRule,
        PackageSpreeOrder,
        #endregion
        /// <summary>
        /// 定制批量更新会员等级
        /// </summary>
        ChangeCard,

        /// <summary>
        /// 物品租借猫管家页面
        /// </summary>
        Lease,
    }

    /// <summary>
    /// 服务市场权限
    /// </summary>
    public enum ServiceMarketPermissionList
    {
        /// <summary>
        /// 邀请有礼
        /// </summary>
        InviteActivity,

        /// <summary>
        /// 套餐大礼包
        /// </summary>
        PackageSpree,
    }
}