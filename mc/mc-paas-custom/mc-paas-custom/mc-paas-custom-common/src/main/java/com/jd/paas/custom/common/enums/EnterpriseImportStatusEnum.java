package com.jd.paas.custom.common.enums;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业批量导入处理状态
 */
public enum EnterpriseImportStatusEnum implements CommonEnum {
    /**
     * 未开始
     */
    NOT_STARTED(1, "未开始"),
    /**
     * 排队中
     */
    QUEUED(2, "排队中"),
    /**
     * 处理中
     */
    PROCESSING(3, "处理中"),
    /**
     * 处理完成
     */
    COMPLETED(4, "处理完成"),
    /**
     * 处理失败
     */
    FAILED(5, "处理失败"),
    /**
     * 已取消
     */
    CANCELLED(6, "已取消");

    private final int code;
    private final String desc;

    EnterpriseImportStatusEnum(int code, String desc) {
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
