package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券模板状态（线上生命周期状态）
 * 仅控制未发出的券是否还能发放，不控制已发出的券是否还能使用
 */
public enum RuleStatus implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),

    /**
     * 待激活
     */
    Pending(1, "待激活"),

    /**
     * 已激活
     */
    Active(2, "已激活"),

    /**
     * 过期停用(暂不会存在数据库，仅业务逻辑上展示)
     */
    ExpiredDisabled(3, "过期停用"),

    /**
     * 手动停用
     */
    ManualDisabled(4, "手动停用"),

    /**
     * 已删除
     */
    Deleted(5, "已删除");

    private final int code;
    private final String desc;

    RuleStatus(int code, String desc) {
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
