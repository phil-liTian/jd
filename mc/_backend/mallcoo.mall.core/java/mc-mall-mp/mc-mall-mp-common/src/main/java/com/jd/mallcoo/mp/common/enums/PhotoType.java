package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 图片类型
 */
public enum PhotoType implements CommonEnum {
    
    MallPhoto(1, "商城图片"),
    ShopPhoto(2, "商户图片"),
    Activity(3, "活动图片"),
    Discount(4, "优惠图片"),
    Film(5, "影讯图片"),
    RealTimePromotion(6, "实时促销"),
    MeishiPhoto(7, "美食用户评论"),
    FeedBackPhoto(8, "意见反馈"),
    ServicePhoto(9, "服务模块图片"),
    CheckCodePhoto(100, "验证码图片"),
    MallGuideTouchScreen(1000, "商场导览客户端"),
    MallEdmPhoto(2000, "商场EDM图片"),
    Tuan(3000, "团购");
    
    private final int code;
    private final String desc;
    
    PhotoType(int code, String desc) {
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
