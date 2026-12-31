package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 任务类型
 */
public enum TaskStatusEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    /**
     * 正常
     */
    NORMAL(1, "启用"),
    /**
     * 冻结
     */
    FROZEN(2, "禁用"),
    /**
     * 删除
     */
    DELETED(3, "删除");
    ;

    private final int code;
    private final String desc;

    TaskStatusEnum(int code, String desc) {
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
        TaskStatusEnum[] prints = TaskStatusEnum.values();
        for (TaskStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static TaskStatusEnum getEnum(int code) {
        TaskStatusEnum[] o = TaskStatusEnum.values();
        for (TaskStatusEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
