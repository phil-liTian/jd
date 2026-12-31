package com.jd.mallcoo.custom.common.enums;


/**
 * 商户租赁类型
 */
public enum ShopRentalTypeEnum implements CommonEnum{

    /**
     * 全局类型
     */
    SHOP_UNPAID(0, ""),
    /**
     * 列表
     */
    SHOP_LiST(1, "列表"),
    /**
     * 大图
     */
    SHOP_PHOTO(2, "大图");

    private final int code;
    private final String desc;

    ShopRentalTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        ShopRentalTypeEnum[] prints = ShopRentalTypeEnum.values();
        for (ShopRentalTypeEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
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
