package com.jd.mallcoo.cardvoucher.enums.Task;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 任务状态
 */
public enum TaskStatusEnum implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),

    /**
     * 待执行
     */
    Wait(1, "待执行"),

    /**
     * 执行中
     */
    Handling(2, "执行中"),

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
    NeedNotHandle(5, "无需执行");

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
