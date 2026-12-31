package com.jd.paas.custom.common.enums;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业等级变更来源
 */
public enum EnterpriseLevelChangeSourceEnum implements CommonEnum {
    /**
     * 手动
     */
    MANUAL(1, "手动"),
    /**
     * 接口
     */
    API(2, "接口"),
    /**
     * 批量导入
     */
    IMPORT(3, "批量导入");

    private final int code;
    private final String desc;

    EnterpriseLevelChangeSourceEnum(int code, String desc) {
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
