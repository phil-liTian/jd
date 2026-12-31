package com.jd.mallcoo.crm.enums;

public enum CrmTypeEnum {

    /**
     * 未设置
     */
    NONE(0),
    /**
     * 云单商场|1
     */
    CLOUDSINGLEMALL(1),
    /**
     * 第三方CRM|2
     */
    THIRDCRM(2),
    /**
     * 云集团版CRM|3
     */
    CLOUDGROUPCRM(3),

    /**
     *私有化集团版2.0|4
     */
    PRIVATEGROUPCRM2(4),

    /**
     *私有化集团版3.0|5
     */
    PRIVATEGROUPCRM3(5),

    /**
     *云集团版3.0|6
     */
    CLOUDGROUPCRM3(6);

    /**
     * 枚举值
     */
    private final int code;


    CrmTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }
}
