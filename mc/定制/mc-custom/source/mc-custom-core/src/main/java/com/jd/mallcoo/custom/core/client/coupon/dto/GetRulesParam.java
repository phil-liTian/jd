package com.jd.mallcoo.custom.core.client.coupon.dto;

public class GetRulesParam {

    //
    // 摘要:
    //     商场ID
    public long MallID;

    //
    // 摘要:
    //     券平台类别
    public int PlatformType;

    //
    // 摘要:
    //     卡券类型【猫酷券专用，传入枚举值，逗号隔开，例"1,4,5",可空"" Vouchers|1，DiscountCoupon|2，ExchangeVoucher|3，Coupon|4，ParkingTicket|5，BuyCoupons|6，EntranceVoucher|7】
    public String Type;

    //
    // 摘要:
    //     每页数量，默认为10
    public int pageSize;

    //
    // 摘要:
    //     分页 页码，默认为1
    public int pageIndex;

    //
    // 摘要:
    //     所属方类别（查询用）
    public int BlevelType;

    //
    // 摘要:
    //     是否仅获取有效可用的数据
    public boolean isOnlyValidData;


    public String createTimeStart;

    public String createTimeEnd;

    public String updateTimeStart;

    public String updateTimeEnd;

    public String PlatformRuleNo;

}
