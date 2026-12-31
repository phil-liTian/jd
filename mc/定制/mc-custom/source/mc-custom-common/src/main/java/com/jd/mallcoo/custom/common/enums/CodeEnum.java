package com.jd.mallcoo.custom.common.enums;

/**
 * 错误码枚举<br/>
 * 系统错误码：[1,1000)<br/>
 * 业务错误码：[1001,5000)<br/>
 *
 * @author mallcoo
 */
public enum CodeEnum implements CommonEnum {
    // 系统错误码
    /**
     * 参数错误
     */
    SUCCESS(1, "成功"),
    FAIL(2, "失败"),
    SYSTEM_PARAM_ERROR(3, "参数错误"),

    // 业务错误码

    BIZ_STRATEGY_EMPTY(1001, "XXX不存在"),

    //绿能错误码
    BIZ_ENERGY_INVITE_HELP(1101, "已助力"),
    BIZ_ENERGY_INVITE_HELP_LIMIT(1102, "助力已达上限"),
    BIZ_ENERGY_INVITE_LIMIT_HELP(1103, "已达助力上限"),
    BIZ_ENERGY_READING_COMPLETE(1104, "当前阅读任务已完成"),
    BIZ_ENERGY_TASK_LIMIT(1105, "任务已达上限"),
    BIZ_ENERGY_TASK_REPEAT(1106, "重复完成"),
    BIZ_ENERGY_TASK_SCAN_FAIL(1107, "这不是任务码"),
    BIZ_ENERGY_TASK_WALKING_FAIL(1108, "步行任务未达标"),
    BIZ_ENERGY_TASK_SHOP_LIMIT(1109, "当前商户已达上限"),
    BIZ_ENERGY_TASK_WEEK_LIMIT(1110, "任务已达每周上限"),
    CARD_AUTHORIZATION(1111, "引导用户进入商场会员卡授权流程"),
    MALL_CARD_OPEN(1112, "引导用户进入项目应用端进行会员开卡"),
    NO_MALL_ID(1113, "商场编码没有对应的POCMallId"),
    POC_CARD_OPEN_FAILED(1114, "POC会员开卡操作失败"),
    USER_CARD_OPEN_FAILED(1115, "用户中心会员开卡操作失败"),
    NO_MEMBER(1116, "无会员信息"),
    PRIVILEGE_GRANT_FAILED(1117, "授权建立失败，应用方无用户"),

    //三亚太古里错误码
    BIZ_SYTGL_DATA_NOT_EXIST(1201, "数据不存在或已被删除，请重置页面"),

    BIZ_VIC_FREE_TEA_NOT_ENOUGH(3000, "该会员本月免费下午茶次数已用尽"),
    ;


    private final int code;
    private final String desc;

    CodeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
