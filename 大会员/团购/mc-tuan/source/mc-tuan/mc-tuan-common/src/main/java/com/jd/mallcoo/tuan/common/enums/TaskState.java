package com.jd.mallcoo.tuan.common.enums;

public enum TaskState implements CommonEnum {
    /**
     * 未知
     */
    None(0, "未知"),
    /**
     * 导出中
     */
    Watting(1, "导出中"),
    /**
     * 导出成功
     */
    Success(2, "导出成功"),
    /**
     * 导出失败
     */
    OutOfRetry(3, "导出失败");

    private final int code;
    private final String desc;

    TaskState(int code, String desc) {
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

    public static TaskState getEnum(int code) {
        for (TaskState e : TaskState.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }
        return None;
    }
}
