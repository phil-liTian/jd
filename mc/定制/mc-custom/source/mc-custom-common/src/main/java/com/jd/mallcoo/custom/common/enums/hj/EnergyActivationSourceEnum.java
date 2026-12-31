package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 绿能激活类型
 */
public enum EnergyActivationSourceEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    QUERY(1,"查询激活"),
    TRD_QUERY(2, "第三方查询激活"),
    COMPLETE_TASK(3, "完成任务"),
    LEASE(4,"物品租借"),
    HJ_LEASE(5,"荟聚租借"),
    CONSUME_BONUS(6, "消费积分"),
    EVENT_ENTRY(7, "参与活动"),
    PARK_FEE(8, "新能源缴费"),
    BIND_CAR(9, "绑新能源车"),
    UPGRADE_MEMBERSHIP(10, "升级联名会员"),
    DATA_SOURCE(11, "一期绿能用户"),
    DATA_BIND_CAR(12, "一期绑车牌数据"),
    ;

    private final int code;
    private final String desc;

    EnergyActivationSourceEnum(int code, String desc) {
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
        EnergyActivationSourceEnum[] prints = EnergyActivationSourceEnum.values();
        for (EnergyActivationSourceEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static EnergyActivationSourceEnum getEnum(int code) {
        EnergyActivationSourceEnum[] o = EnergyActivationSourceEnum.values();
        for (EnergyActivationSourceEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
