package com.jd.mallcoo.crm.code.mp;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
public enum MpBizCodeEnum {
    /**
     *
     */
    GROUP_NAME_CANNOT_NULL(100, "集团id或集团名称不为同时为空"),
    ORGANIZE_TYPE_CANNOT_NULL(101, "集团类型不能为空"),
    MEMBER_POOL_NAME_CANNOT_NULL(102, "会员池名称不能为空"),
    BONUS_POOL_NAME_CANNOT_NULL(103, "积分池名称不能为空"),
    ORGANIZE_NOT_EXISTS(104, "集团不存在"),
    GROUP_NAME_ALREADY_EXISTS(105, "集团名称已被使用"),
    PROJECT_NAME_ALREADY_EXISTS(106, "项目名称已被使用"),
    BUSINESS_POOL_NAME_ALREADY_EXISTS(107, "业务池名称已被使用"),
    PROJECT_NOT_EXISTS(108, "项目不存在"),
    CARD_CONFIG_NOT_EXISTS(109, "会员卡等级不存在"),
    USER_IS_FREEZED(110, "用户已冻结"),
    ORGANIZE_WITH_MEMBER_AND_BONUS_CANNOT_INSERT_BUSINESS_POOL(111, "全集团会员积分通的集团不允许创建新的会员池或积分池"),
    MEMBER_IS_NULL(112, "会员卡不存在或已冻结"),
    BUSINESS_POOL_NOT_EXISTS(113, "业务池不存在"),
    MEMBER_POOL_CONFIG_ALREADY_EXISTS(114, "会员池配置已经存在"),
    MEMBER_POOL_CONFIG_NOT_EXISTS(115, "会员池配置不存在"),
    MEMBER_CARD_CONFIG_NOT_EXISTS(116, "会员等级配置不存在"),
    GRADE_CHANGE_RULE_NOT_EXISTS(117, "升降级规则不存在"),
    GRADE_UP_MUST_GREATER_THAN_MIN_CARD_LEVEL(118, "升级后的会员等级必须大于最低等级"),
    GRADE_UP_PLEVEL_MUST_BE_GREATER_THAN_CLEVEL(119, "升级后的会员等级必须大于升级前的等级"),
    GRADE_DE_PLEVEL_MUST_BE_LESS_THAN_CLEVEL(120, "降级后的会员等级必须小于降级前的等级"),
    GRADE_UP_REPEATED(121, "升级条件重复"),
    GRADE_DE_REPEATED(122, "降级等级或条件重复"),
    SMS_SENDER_CONFIG_ALREADY_EXISTS(123, "短信通道配置已经存在"),
    SMS_SENDER_CONFIG_NOT_EXIST(124, "短信通道配置不存在"),
    OPEN_CONFIG_ALREADY_EXISTS(125, "项目的开放平台配置已经存在"),
    OPEN_CONFIG_NOT_EXISTS(126, "开放平台配置不存在"),
    GROUP_NOT_EXIST(127, "集团不存在"),
    GROUP_ID_INVALID(128, "集团id错误"),
    MEMBER_CARD_CONFIG_NOT_EXISTS_DEFAULT_CONFIG(129, "默认会员等级配置不存在"),
    PROJECT_MEMBER_POOL_NOT_EXISTS(130, "项目没有配置会员池"),
    MEMBER_CARD_NO_BY_CUSTOM_IS_CONFLICT_WITH_HEAD(131, "自定义卡号前缀与%s冲突"),
    MEMBER_INSERT_FAILED(132, "添加会员失败"),
    MEMBER_WITH_MOBILE_ALREADY_EXISTS(133, "该手机号已经注册会员"),
    MEMBER_UPDE_REMIND_SETTING_NOT_EXISTS(134, "会员升降级预提醒规则不存在"),
    MEMBER_UPDE_REMIND_SETTING_ALREADY_EXISTS(134, "会员升降级预提醒规则已存在"),
    MEMBER_DISABLE_ERROR(135, "冻结会员失败"),
    MEMBER_ENABLE_ERROR_ALREADY_EXISTS_MEMBER(136, "会员解冻失败，会员池下已存在相同手机号码的会员"),
    MEMBER_ENABLE_ERROR(137, "解冻会员失败"),
    MEMBER_IS_NULL_OR_DELETED(138, "会员不存在"),
    CHANGE_MEMBER_CARD_LEVEL_ERROR(139, "修改会员等级失败"),
    CHANGE_MEMBER_CARD_LEVEL_FAILED_EQUAL_TARGET_LEVEL(140, "修改会员等级失败，不能修改为相同等级"),
    BUSINESS_POOL_ID_CANNOT_NULL(141, "业务池id不能为空"),
    USER_NOT_EXISTS(142, "用户不存在"),
    USER_ENABLE_FAILED_ALREADY_EXIST_SAME_MEMBER(143, "解冻用户失败，已存在相同的会员卡"),
    BUSINESS_POOL_UPDATE_FAILED_PROJECT_IDS_INVALID(144, "更新业务池失败，项目id列表错误"),
    BUSINESS_POOL_UPDATE_FAILED_PROJECT_EXISTS_BUSINESS_POOL(145, "更新业务池失败，项目已有业务池"),
    USER_WITH_MOBILE_ALREADY_EXISTS(146, "手机号已被使用"),
    CHANGE_MOBILE_FAILED_WITH_OPEN_API(147, "修改手机号失败"),
    CONS_BONUS_HISTORY_NOT_EXISTS(148, "消费积分记录不存在"),
    USER_INFO_NOT_EXISTS(149, "用户资料不存在"),
    MEMBER_NOT_EXISTS(150, "会员不存在"),
    CS_TICKET_BONUS_OUTOF_LIMIT_DAYS(151, "消费时间超出有效期"),
    SHOP_NOT_EXISTS(152, "商户不存在"),
    BONUS_HISTORY_USER_NOT_EXISTS(153, "会员积分变更记录不存在"),
    BONUS_HISTORY_USER_IS_FINISHED(154, "异常积分已处理结束"),
    CS_TICKET_BONUS_NOT_EXISTS(155, "客服台积分记录存在"),
    SEND_SMS_CODE_RETRY_AFTER_60_SECOND(156, "请60秒后再试"),
    SEND_SMS_CODE_FAILED(157, "发送短信验证码失败"),
    SMS_CODE_NOT_EXISTS_OR_EXPRIED(158, "验证码不存在或已过期"),
    CHANGE_MOBILE_ERROR_WITH_OPEN_API(159, "修改手机号失败"),
    RETURN_BONUS_HISTORY_NOT_EXISTS(160, "退货退积分记录不存在"),
    RETURN_BONUS_HISTORY_NOT_HAVE_DIFFERENCE(161, "当前记录不需要补差价"),
    CATEGORY_WITH_NAME_EXISTS(162, "业态名称已存在"),
    CATEGORY_WITH_3RD_ID_EXISTS(163, "外部系统业态ID已存在"),
    CATEGORY_NOT_EXISTS(164, "业态不存在"),
    CATEGORY_HAS_CHILD(165, "该业态已创建二级业态，无法删除"),
    CATEGORY_HAS_SHOP(166, "业态下已创建商户，无法删除"),
    SHOP_WITH_SEARCH_NUM_EXISTS(167, "快速查询号已存在"),
    SHOP_WITH_THIRD_SHOP_ID_EXISTS(168, "外部系统商户ID已存在"),
    PHONE_FORMAT_INVALID(169, "联系电话格式错误"),
    ORGANIZE_NAME_EXISTS(170, "集团名称已存在"),
    MEMBER_CARD_CONFIG_CARD_LEVEL_EXISTS(171, "会员等级已存在"),
    BUSINESS_POOL_ONLY_ONE(172, "全集团会员积分通的集团只能创建一个业务池"),
    BUSINESS_POOL_TYPE_ERROR_BY_ORGANIZE(173, "全集团会员积分通的集团只能创建会员积分池"),
    GRADE_DE_CANNOT_JUMP(174, "会员卡降级不能配置跨级降级"),
    EXISTS_PRE_DE_TASK_CANNOT_CHANGE_GRADE_CHANGE_RULE(175, "正在进行降级预计算，不能修改升降级规则"),
    GRADE_DE_TIME_YEAR_CONDITION_MUST_BE_SAME(176, "降级失败，降级时间条件必须一致"),
    MEMBER_CARD_CONFIG_DEFAULT_LEVEL_CANNOT_DELETED(177, "请重新指定新会员默认等级再删除"),
    BONUS_TIME_MUST_BE_LESS_THAN_NOW(178, "积分时间不能大于当前时间"),
    BONUS_NOT_EXISTS(179, "可用积分记录不存在"),
    MEMBER_CARD_CONFIG_TITLE_EXISTS(180, "会员等级名称已存在"),
    SHOP_WITH_NAME_EXISTS(181, "商户名称已存在"),
    INSERT_CLEAR_PRECOMPUTATION_BONUS_ENDTIME_NOT_NULL(182, "时间不能为空"),
    CARD_NO_PRE_REPEAT_WITH_SYSTEM(183, "卡号与系统生成的卡号前缀重复"),
    CARD_NO_EXISTS_IN_MEMBER_POOL(184, "卡号已存在"),
    MEMBER_CARD_CONFIG_EXIST_MEMBER(185, "会员等级下存在会员卡"),
    DOWNLOAD_TEMPLATE_FAILED(186, "文件模板下载失败"),
    BUSINESS_POOL_NAME_NOT_NULL_FOR_ORGANIZE_IS_MEMBER_AND_BONUS(187, "集团会员积分池名称不能为空"),
    TRADE_TIME_MUST_BE_LESS_THAN_TWO_DAYS(188, "消费时间不能大于当前时间"),
    MEMBER_IS_FREEZED(189, "会员已被冻结"),
    MEMBER_UP_REMIND_PRE_REMIND_VALUE_MUST_BE_LESS_THAN_REAL_VALUE(190, "提醒值必须小于条件值"),
    MEMBER_DE_REMIND_RULE_CANNOT_BE_NULL(191, "请设置降级提醒规则"),
    CANNOT_UPDATE_ON_PROJECT_LEVEL(192, "项目层暂不支持编辑"),
    MEMBER_UP_REMIND_PRE_REMIND_VALUE_CANNOT_BE_NULL(193, "请设置升级提醒值"),
    MEMBER_DE_REMIND_RULE_REPEATED(194, "降级提醒请勿设置重复值"),
    BONUS_HISTORY_USER_HANDLE_BONUS_MUST_LESS_THAN_ORIGIN_BONUS(195, "手动调整积分值要小于等于应得积分值"),
    DOWNLOAD_EXPORT_NOTFOUND(196, "未找到导出文件"),
    DOWNLOAD_EXPORT_FAILED(197, "下载导出文件失败"),
    CRM_REPORT_FORMS_EXPORT_DATA_NOT_EXIST(198, "积分对账单导出任务不存在"),
    CONSUME_BONUS_DISCARD(199, "消费积分已经作废"),
    CONSUME_NOT_EXIST(200, "消费记录不存在"),
    USER_INFO_FIELD_SETTING_NOT_EXIST(201, "用户资料字段配置不存在"),
    BONUS_CLEAR_REMIND(202, "积分池的积分清零消息提醒开启了，方能在项目中设置"),
    OPENAPI_REQUEST_CONTENT_IS_EMPTY(203, "开放平台接口请求参数不能为空"),
    MESSAGE_TYPE_INVALID(204, "消息类型错误"),
    MESSAGE_MQ_NOT_SUPPORT_SYNC(205, "MQ消息不支持同步"),
    MESSAGE_API_CONTENT_TYPE_NOT_VALID(206, "API消息体格式不正确"),
    MESSAGE_MQ_CONTENT_TYPE_NOT_VALID(207, "MQ消息体格式不正确"),
    MEMBER_FREEZE_REASON_CONFIG_ALREADY_EXIST(208, "冻结备注已存在"),
    MEMBER_FREEZE_REASON_CONFIG_NOT_EXIST(209, "冻结备注不存在"),
    CHANGE_MEMBER_CARD_LEVEL_FAILED_CURRENT_GREATER(210, "当前等级高于目标调整等级，无法升级"),
    CHANGE_MEMBER_CARD_LEVEL_FAILED_CURRENT_LESS(211, "当前等级低于目标调整等级，无法降级"),
    MEMBER_CARD_CONFIG_IS_ALREAY(212, "已经是目标会员等级"),
    USER_INFO_NOT_VALID(213, "用户资料格式错误"),
    AUTO_DEGRADE_IS_FALSE(420, "未开启降级开关"),
    GRADE_WHITE_LIST_EXIST(421, "降级白名单已存在"),
    PAYTYPE_AMOUNT_INVALID(450, "支付方式金额必填"),
    PAYTYPE_ENUM_INVALID(451, "请选择有效的支付方式"),
    DATA_IS_NULL(6, "暂无数据");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    MpBizCodeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static MpBizCodeEnum getEnum(int code) {
        for (MpBizCodeEnum e : MpBizCodeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
