package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 任务审核状态
 */
public enum TaskAuditStatusEnum implements CommonEnum {

    WAIT_AUDIT(0, "待审核"),
    SUCCESS(1, "审核通过"),
    FAIL(2, "审核失败"),
    NO_AUDIT(4, "无需审核");

    private final int code;
    private final String desc;

    TaskAuditStatusEnum(int code, String desc) {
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

    public static String getDesc(int code) {
        TaskAuditStatusEnum[] prints = TaskAuditStatusEnum.values();
        for (TaskAuditStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static TaskAuditStatusEnum getEnum(int code) {
        TaskAuditStatusEnum[] o = TaskAuditStatusEnum.values();
        for (TaskAuditStatusEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
