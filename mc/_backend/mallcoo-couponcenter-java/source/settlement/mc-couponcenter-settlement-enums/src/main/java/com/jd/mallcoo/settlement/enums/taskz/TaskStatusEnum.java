package com.jd.mallcoo.settlement.enums.taskz;

/**
 * 任务执行状态枚举
 */
import com.jd.mallcoo.enums.CommonEnum;

public enum TaskStatusEnum implements CommonEnum {
    /**
     * 无意义
     */
    None(0, "无意义"),

    /**
     * 等待执行
     */
    Wait(1, "等待执行"),

    /**
     * 执行中
     */
    ExecuteIng(2, "执行中"),

    /**
     * 执行成功
     */
    Success(3, "执行成功"),

    /**
     * 执行失败
     */
    Fail(4, "执行失败"),

    /**
     * 无需执行
     */
    NoExecute(5, "无需执行");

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
}
