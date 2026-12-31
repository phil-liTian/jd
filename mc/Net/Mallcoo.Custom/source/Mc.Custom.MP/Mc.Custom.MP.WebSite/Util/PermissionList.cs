namespace Mc.Custom.MP.WebSite.Util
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
        /// 商场扩展信息配置 克隆
        /// </summary>
        MallExtentionConfigClone,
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
        /// <summary>
        /// 定制 储蓄卡 红包充值记录列表
        /// </summary>
        CustomDepositRedEnvelopePayList,
        /// <summary>
        /// 定制 储蓄卡 金额+券抵扣消费金额记录
        /// </summary>
        CustomDepositCouponOrderList,
        /// <summary>
        /// 定制 储蓄卡 商户付款码
        /// </summary>
        CustomDepositShopQRList,
        /// <summary>
        /// 定制 储蓄卡 金额兑换积分配置
        /// </summary>
        CustomDepositExchangeConfig,
        /// <summary>
        /// 定制 储蓄卡 金额兑换积分记录列表
        /// </summary>
        CustomDepositExchangeRecordList,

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
        /// 上宾生活广场 邀请，好友奖励
        /// </summary>
        InviteFriendsReward,

        /// <summary>
        /// 邀请有礼 标准产品
        /// </summary>
        InviteActivityList,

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

        #region 客服台积分录入
        /// <summary>
        /// 客服台积分编辑
        /// </summary>
        CsTicketBonusEdit,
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
        /// 租借订单 列表 导出
        /// </summary>
        LeaseOrderListExport,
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
        /// 停车区域-步步高
        /// </summary>
        ParkingAreaEditLiteBBG,
        /// <summary>
        /// 车位预约订单 列表
        /// </summary>
        ParkingReservationOrderList,
        /// <summary>
        /// 车位预约订单 操作
        /// </summary>
        ParkingReservationOrderEdit,
        /// <summary>
        /// 车位预约订单-步步高
        /// </summary>
        ParkingReservationOrderLiteBBG,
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
        /// <summary>
        /// 兴业太古汇车场报表
        /// </summary>
        XYTGHParkingReport,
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
        /// <summary>
        /// 太古里中台报表
        /// </summary>
        TaikooLiSPLBIReport,
        /// <summary>
        /// 前滩太古里报表
        /// </summary>
        TaikooLiQTCRMMonthlyReport,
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
        /// <summary>
        /// 积分上限
        /// </summary>
        QDJinMaoBonuSupperLimit,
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
        /// <summary>
        /// 客户经理过期券
        /// </summary>
        CustomerCouponList,
        /// <summary>
        /// 客户经理过期券-导出
        /// </summary>
        CustomerCouponListExport,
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
        /// <summary>
        /// 内容导出
        /// </summary>
        CommunityContentExport,
        /// <summary>
        /// 圈子用户导出
        /// </summary>
        CircleUserExport,
        /// <summary>
        /// 社群用户
        /// </summary>
        CommunityUser,
        /// <summary>
        /// 社群主理人
        /// </summary>
        CommunityOwner,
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
        /// 新城组织关系
        /// </summary>
        WYOrganization,
        /// <summary>
        /// 新城岗位配置
        /// </summary>
        WYPosition,
        /// <summary>
        /// 万达商户会员
        /// </summary>
        WDShopMenber,
        /// <summary>
        /// 三亚国际领券活动
        /// </summary>
        SYGJActivity,
        #region ITC
        /// <summary>
        /// itc升级审核查看
        /// </summary>
        ITCChangeUserInfo,
        /// <summary>
        /// itc升级审核查看
        /// </summary>
        ITCAuditUserInfo,
        /// <summary>
        /// ITC商户消费凭证列表
        /// </summary>
        ITCShopConsumeVoucher,
        /// <summary>
        /// ITC添加商户消费凭证
        /// </summary>
        ITCAddShopConsumeVoucher,
        /// <summary>
        /// ITC修改商户消费凭证
        /// </summary>
        ITCUpdateShopConsumeVoucher,
        #endregion
        #region 中大国际
        /// <summary>
        /// 中大国际券兑换列表
        /// </summary>
        ZDGJCouponExchange,
        /// <summary>
        /// 中大国际券兑换规则
        /// </summary>
        ZDGJCouponExchangeRule,
        #endregion

        #region 北京荟聚

        /// <summary>
        #region 报表
        /// 北京荟聚积分抵扣规则
        /// <summary>
        /// </summary>
        /// 新天地积分清零报表
        IntegralDeductionRule,
        #endregion

        #region BFC
        /// <summary>
        /// BFC黑卡客服
        /// </summary>
        BFCBlackCardParkingCustomerService,
        /// <summary>
        /// BFC线上支付送积分
        /// </summary>
        BFCPayRewardBonusConfig,
        #endregion

        #region 报表
        /// <summary>
        /// 新天地积分清零报表
        /// </summary>
        #endregion
        XTDPointClearStatistics,
        #endregion
        #region 上海豫园
        /// <summary>
        /// 小电设备
        /// </summary>
        YYXiaoDianDevice,
        /// <summary>
        /// 小电会员
        /// </summary>
        YYXiaoDianMemer,
        #endregion

        #region 新鸿基权限规则
        HasCommonPolicys,
        HasSpecialPolicys,
        HasSpecialBonusRules,
        /// <summary>
        /// 单笔消费多倍积分规则
        /// </summary>
        SingleConsumption,
        #endregion

        #region 朝阳大悦城
        /// <summary>
        /// 朝阳大悦城定制任务活动
        /// </summary>
        CYDYCCustomTask,
        #endregion
        #region 新鸿基积分换礼配置
        XHGHomeGiftConfig,
        #endregion
        #region 悠方
        YouFangModifyBonus,
        HJConsumeBonusConfigure,
        HJConsumeBonusConfigureInsert,
        HJConsumeBonusActivityConfigure,
        HJConsumeBonusActivityConfigureInsert,
        #endregion

        #region 长沙ifs
        /// <summary>
        /// 添加积分规则
        /// </summary>
        CSIFSCreateBonusRule,
        /// <summary>
        /// 积分规则列表
        /// </summary>
        CSIFSBonusRuleList,
        /// <summary>
        /// 修改积分规则
        /// </summary>
        CSIFSUpdateBonusRule,
        /// <summary>
        /// 积分赠送记录
        /// </summary>
        CSIFSBonusRecordList,
        #endregion
        #region 恒隆机械车位
        /// <summary>
        /// 武汉恒隆机械车位
        /// </summary>
        WHHLParking,
        /// <summary>
        /// 地锁降锁列表
        /// </summary>
        HLUpdownlist,
        /// <summary>
        /// 绑定车牌列表
        /// </summary>
        HLCarNoList,
        #endregion


        #region 太古里
        /// <summary>
        /// 太古里娃娃机
        /// </summary>
        TGLDollMachine,
        /// <summary>
        /// 编辑智能跑道奖励配置
        /// </summary>
        TGLEditSportConfig,
        /// <summary>
        /// 保存智能跑道奖励配置
        /// </summary>
        TGLSaveSportConfig,
        /// <summary>
        /// 智能跑道奖励领取记录
        /// </summary>
        TGLSportsRewardList,
        /// <summary>
        /// 智能跑道奖励详情
        /// </summary>
        TGLSportsRewardDetail,
        /// <summary>
        /// 太古里运动数据
        /// </summary>
        TGLSportsRecordData,
        #endregion
        #region 金茂社群营销
        //圈子列表
        JMCircleList,
        //圈子编辑
        JMCircleEdit,
        //话题列表
        JMTopicList,
        //话题编辑
        JMTopicEdit,
        //内容发布列表
        JMCommunityContentList,
        /// <summary>
        /// 社群配置
        /// </summary>
        JMCommunityConfig,
        /// <summary>
        /// 内容导出
        /// </summary>
        JMCommunityContentExport,
        /// <summary>
        /// 圈子用户导出
        /// </summary>
        JMCircleUserExport,
        /// <summary>
        /// 社群用户
        /// </summary>
        JMCommunityUser,
        /// <summary>
        /// 社群主理人
        /// </summary>
        JMCommunityOwner,
        /// <summary>
        /// 内容评论
        /// </summary>
        JMCommunityContentComment,
        #endregion
        /// <summary>
        /// 天环试用中心
        /// </summary>
        OnTrial,

        #region 荟聚
        HJComponentsConfig,
        HJServiceConfig,
        UnbindMallcard,
        WHHJShopPhotos,

        /// <summary>
        /// 宜家荟聚报表
        /// </summary>
        IKEAReport,
        IKEAParkingPageReport,
        IKEAWechatMenuClickReport,

        #endregion
        /// <summary>
        /// 卓越券
        /// </summary>
        ZhuoyueCoupon,

        #region 合景
        /// <summary>
        /// 合景定制报表 - 商户与券
        /// </summary>
        KWGReport_ShopAndCoupon,
        #endregion

        #region IMS营销
        /// <summary>
        /// IMS_ToB营销推送
        /// </summary>
        IMS_ToBMarketingNotify,
        #endregion
        #region 社群营销
        //圈子列表
        YuBei_Circle,
        //话题列表
        YuBei_Topic,
        //内容发布列表
        YuBei_CommunityContent,
        /// <summary>
        /// 社群配置
        /// </summary>
        YuBei_CommunityConfig,
        /// <summary>
        /// 内容导出
        /// </summary>
        YuBei_CommunityContentExport,
        /// <summary>
        /// 圈子用户导出
        /// </summary>
        YuBei_CircleUserExport,
        /// <summary>
        /// 社群用户
        /// </summary>
        YuBei_CommunityUser,
        /// <summary>
        /// 社群主理人
        /// </summary>
        YuBei_CommunityOwner,
        #endregion

        #region 新天地
        /// <summary>
        /// 新天地自定义组件内容配置
        /// </summary>
        XTD_CustomComponents,
        /// <summary>
        /// 新天地团购聚合页
        /// </summary>
        XTD_Tuan,
        /// <summary>
        /// 会员日
        /// </summary>
        XTD_VIPDay,
        /// <summary>
        /// 信息收集
        /// </summary>
        XTD_AncillaryInfoGathering,
        /// <summary>
        /// 预约车位
        /// </summary>
        XTD_ParkingPlace,
        /// <summary>
        /// 积分换礼全局配置
        /// </summary>
        XTD_GiftConfig,
        /// <summary>
        /// 商户信息同步
        /// </summary>
        XTD_ShopSync,
        /// <summary>
        /// 预约车位
        /// </summary>
        XTD_ReservedParkingSpace,
        /// <summary>
        /// 绿色聚合页
        /// </summary>
        XTD_GreenPolymerization,
        /// <summary>
        /// 黑卡聚合页
        /// </summary>
        XTD_BlackCardPageConfig,
        /// <summary>
        /// 定制卡等级规则配置
        /// </summary>
        XTD_CardRuleConfig,
        /// <summary>
        /// 预约车位-高级配置
        /// </summary>
        XTD_ReservedParkingSpace_Senior,
        #endregion

        #region 商户同步
        /// <summary>
        /// 商户同步
        /// </summary>
        ShopSyncList,
        /// <summary>
        /// 商户重新同步
        /// </summary>
        ShopReSync,

        /// <summary>
        /// 商户同步配置
        /// </summary>
        ShopSyncConfig,
        #endregion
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
