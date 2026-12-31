package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * Excel导出状态
 *
 * @author mallcoo
 */
public enum ExportExcelStatus implements CommonEnum {
    /**
     * 无
     */
    NONE(0, "无"),
    /**
     * 排队中
     */
    QUEUE(1, "排队中"),
    /**
     * 导出中
     */
    EXPORT_IN(2, "导出中"),
    /**
     * 导出成功
     */
    EXPORT_SUCCESS(3, "导出成功"),
    /**
     * 导出失败
     */
    FAILURE(4, "导出失败"),
    /**
     * 已失效
     */
    EXPIRED(5, "已失效");

    private final int code;
    private final String desc;

    ExportExcelStatus(int code, String desc) {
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
