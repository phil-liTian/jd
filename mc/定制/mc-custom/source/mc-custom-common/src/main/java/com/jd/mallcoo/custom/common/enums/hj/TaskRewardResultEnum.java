package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 任务奖励结果
 */
public enum TaskRewardResultEnum implements CommonEnum {

    WAIT_INIT(0, "待激活"),
    INIT_FAIL(1, "激活失败"),
    WAIT_RECEIVE(2, "待领取"),
    RECEIVED(3, "已领取"),
    EXPIRED(4, "已过期");

    private final int code;
    private final String desc;

    TaskRewardResultEnum(int code, String desc) {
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
        TaskRewardResultEnum[] prints = TaskRewardResultEnum.values();
        for (TaskRewardResultEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static TaskRewardResultEnum getEnum(int code) {
        TaskRewardResultEnum[] o = TaskRewardResultEnum.values();
        for (TaskRewardResultEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
