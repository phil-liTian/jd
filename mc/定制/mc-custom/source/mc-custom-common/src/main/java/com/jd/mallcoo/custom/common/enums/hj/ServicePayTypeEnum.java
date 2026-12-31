package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.WuYueEnum;

/**
 * 荟聚服务 支付方式 类型枚举
 */
public enum ServicePayTypeEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    /**
     * 现金
     */
    CASH(1,"现金"),
    /**
     * 积分
     */
    SCORE(2,"积分"),
    /**
     * 混合支付
     */
    RADIOBROADCAST(3,"混合支付");
    private final int code;
    private final String desc;

    ServicePayTypeEnum(int code, String desc) {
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
        ServicePayTypeEnum[] prints = ServicePayTypeEnum.values();
        for (ServicePayTypeEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }

}
