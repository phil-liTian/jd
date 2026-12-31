package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 手机号验证类别
 */
public enum MobileType implements CommonEnum {
    
    Register(1, "注册"),
    ResetPassword(2, "重置密码"),
    UpdatePhone(3, "修改手机"),
    Login(4, "登录"),
    BuyTuan(5, "购买团购"),
    RealNameAuth(6, "实名认证"),
    GetCoupon(7, "领券中心"),
    ActivitySign(8, "活动报名"),
    Gift(9, "积分换礼");
    
    private final int code;
    private final String desc;
    
    MobileType(int code, String desc) {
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
