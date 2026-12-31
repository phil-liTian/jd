package com.jd.mallcoo.crm.enums;

public enum ExportTaskTypeEnum {
    /**
     * 会员列表（集团层）
     */
    MEMBERLISTGROUP(1,"会员列表集团层"),
    /**
     * 会员列表（项目层）
     */
    MEMBERLISTPROJECT(2,"会员列表项目层"),
    /**
     * 用户列表
     */
    USERLIST(3,"用户列表"),
    /**
     * 用户可用积分列表
     */
    USERBONUSLIST(4,"用户可用积分列表"),
    /**
     * 升降级记录集团层
     */
    GRADERECORDLISTGROUP(5,"升降级记录集团层"),
    /**
     * 升降级记录项目层
     */
    GRADERECORDLISTPROJECT(6,"升降级记录项目层"),
    /**
     * 积分变更记录集团层
     */
    BONUSHISTORYLISTUSERGROUP(7,"积分变更记录集团层"),
    /**
     * 积分变更记录项目层
     */
    BONUSHISTORYLISTUSERPROJECT(8,"积分变更记录项目层"),
    /**
     * 消费积分记录集团层
     */
    CONSBONUSHISTORYLISTGROUP(9,"消费积分记录集团层"),
    /**
     * 消费积分记录项目层
     */
    CONSBONUSHISTORYLISTPROJECT(10,"消费积分记录项目层"),
    /**
     * 退货退积分记录集团层
     */
    RETURNBONUSHISTORYLISTGROUP(11,"退货退积分记录集团层"),
    /**
     * 退货退积分记录项目层
     */
    RETURNBONUSHISTORYLISTPROJECT(12,"退货退积分记录项目层"),
    /**
     * 客服台积分记录
     */
    CSTICKETBONUSLIST(13,"客服台积分记录"),
    /**
     * 异常积分审核记录
     */
    BONUSHISTORYAUDITLIST(14,"异常积分审核记录"),
    /**
     * 积分对账单
     */
    POINT_STATEMENT(15, "积分对账单"),

    /**
     * 将清零积分预计算（标准清零时间）
     */
    BONUS_PRE_CLEARING_STANDARD(16, "将清零积分预计算（标准清零时间）"),
    /**
     * 将清零积分预计算（指定统计时间）
     */
    BONUS_PRE_CLEARING_BEFOR_TIME(17, "将清零积分预计算（指定统计时间）"),
    /**
     * 业态列表
     */
    CATEGORYLIST(18, "业态列表"),
    /**
     * 商户列表
     */
    SHOPLIST(19, "商户列表"),
    /**
     * 用户积分清零预计算报表
     */
    USER_PRE_CLEAR_BONUS(20,"用户积分清零预计算报表"),
    /**
     * 会员降级进度列表
     */
    MEMBER_PRE_DE_LIST(21,"会员降级进度列表"),

    /**
     * 降级白名单列表
     */
    GRADE_WHITE_LIST(25,"降级白名单列表"),
    RISK_USER_RECORD_LIST_GROUP(26,"风控特殊名单用户集团层"),
    RISK_USER_RECORD_LIST_PROJECT(27,"风控特殊名单用户项目层"),
    ;

    private static final ExportTaskTypeEnum[] VALUES = ExportTaskTypeEnum.values();

    ExportTaskTypeEnum(int code, String desc) {
        this.code = code;
        this.desc=desc;
    }

    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    public static ExportTaskTypeEnum getEnum(int code) {
        for (ExportTaskTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
