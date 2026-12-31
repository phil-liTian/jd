package com.jd.mallcoo.crm.enums;

/**
 * 客服台可操作
 *
 * @author wangchongfei
 * @date 2024/04/22 20:05
 */
public enum MSDCanOperateActionEnum {
    /**
     * 未设置
     */
    NONE(0, ""),

    LogOffUser(1, "注销用户"),

    FreezeThawUser(2, "冻结/解冻用户"),

    ChangeMobile(3, "修改用户手机号"),

    UpdateUserInfo(4, "编辑用户资料"),

    NewUser(5, "新增会员"),

    LogOffMember(6, "注销会员"),

    FreezeThawMember(7, "冻结/解冻会员"),

    GradeChange(8, "会员等级调整"),

    ModifyBonus(9, "调整积分"),

    ;

    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    MSDCanOperateActionEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
}
