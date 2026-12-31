package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 任务类型
 */
public enum TaskTypeEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    RecurringTask(1,"周期任务"),
    OneTimeTask(2,"单次任务"),
    ;

    private final int code;
    private final String desc;

    TaskTypeEnum(int code, String desc) {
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
        TaskTypeEnum[] prints = TaskTypeEnum.values();
        for (TaskTypeEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static TaskTypeEnum getEnum(int code) {
        TaskTypeEnum[] o = TaskTypeEnum.values();
        for (TaskTypeEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
