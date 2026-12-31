package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 任务分类 枚举
 */
public enum TaskClassificationEnum implements CommonEnum {
    /**
     * 无意义数据
     * 隐藏分类：兑换
     */
    None(0,"无意义数据"),
    NewUser(1,"拉新"),
    Invite(2,"邀请"),
    GreenTravel(3,"绿色出行"),
    GreenConsumption(4,"绿色消费"),
    GreenLiving(5,"绿色生活"),
    IKEA(6,"宜家家居"),
    EXCHANGE(7,"兑换"),
    ModifyEnergy(8,"手动调整"),
    HUIJU_OFFICE(9,"荟聚办公"),
    ENERGY_REWARD(10,"绿能奖励"),
    CLEAR(101,"绿能清零"),

    ;

    private final int code;
    private final String desc;

    TaskClassificationEnum(int code, String desc) {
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
        TaskClassificationEnum[] prints = TaskClassificationEnum.values();
        for (TaskClassificationEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static TaskClassificationEnum getEnum(int code) {
        TaskClassificationEnum[] o = TaskClassificationEnum.values();
        for (TaskClassificationEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
