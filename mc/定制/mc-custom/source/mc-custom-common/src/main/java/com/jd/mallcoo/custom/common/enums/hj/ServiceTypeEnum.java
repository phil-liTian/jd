package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 荟聚服务 类型枚举
 */
public enum ServiceTypeEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    /**
     * 物品领取-便民服务
     */
    GOODSCOLLECTION(1,"便民服务"),
    /**
     * 礼品包装
     */
    GIFTWRAPPING(2,"礼品包装"),
    /**
     * 广播服务
     */
    RADIOBROADCAST(3,"广播服务"),
    /**
     * 失物招领
     */
    LOSTANDFOUND(4,"失物登记"),
    /**
     * 租赁服务-物品租借
     */
    LEASE(5, "物品租借"),
    /**
     * 排队
     */
    QUEUE(6, "排队"),
    /**
     * 预约
     */
    APPOINTMENT(7, "预约"),
    /**
     * 第三方服务
     */
    THIRDSERVICE(8, "第三方服务"),
    /**
     * 其他服务
     */
    OTHERSERVICE(9, "其他服务"),
    /**
     * 失物招领
     */
    LOST_ARTICLE_Found(10,"客服台失物招领");

    private final int code;
    private final String desc;

    ServiceTypeEnum(int code, String desc) {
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
        ServiceTypeEnum[] prints = ServiceTypeEnum.values();
        for (ServiceTypeEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }
}
