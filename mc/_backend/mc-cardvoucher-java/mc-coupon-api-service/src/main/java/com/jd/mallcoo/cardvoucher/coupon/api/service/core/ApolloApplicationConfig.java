package com.jd.mallcoo.cardvoucher.coupon.api.service.core;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import javax.annotation.PostConstruct;

/**
 * Apollo配置类
 * 对应 C#: Mc.Coupon.API.Service.Core.ApolloApplicationConfig
 *
 * 券核销相关配置开关
 */
@Component
public class ApolloApplicationConfig {

    /**
     * 券核销是否校验用户开关（true：校验，false：不校验）
     * 配置项: coupon.use.checkUser.switch
     */
    @Value("${coupon.use.checkUser.switch:false}")
    private boolean couponUseCheckUserSwitch;

    public static boolean COUPON_USE_CHECK_USER_SWITCH;

    @PostConstruct
    public void init() {
        COUPON_USE_CHECK_USER_SWITCH = this.couponUseCheckUserSwitch;
    }

    /**
     * 获取券核销是否校验用户开关
     *
     * @return true: 校验, false: 不校验
     */
    public static boolean isCouponUseCheckUserSwitch() {
        return COUPON_USE_CHECK_USER_SWITCH;
    }

    /**
     * 设置券核销是否校验用户开关
     *
     * @param switchValue 开关值
     */
    public static void setCouponUseCheckUserSwitch(boolean switchValue) {
        COUPON_USE_CHECK_USER_SWITCH = switchValue;
    }
}
