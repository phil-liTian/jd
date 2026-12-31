package com.jd.mallcoo.custom.core.client.coupon.dto;

//
// 摘要:
//     根据券ID获取其对应商户以及业态基本信息 入参
public class GetShopByCouponIDParam {

    //
    // 摘要:
    //     商场ID【选填】【传入后会在适用商场中匹配此商场并放到集合第一个】
    public long MallID;

    //
    // 摘要:
    //     券模板ID【必填】
    public long CVRID;
}
