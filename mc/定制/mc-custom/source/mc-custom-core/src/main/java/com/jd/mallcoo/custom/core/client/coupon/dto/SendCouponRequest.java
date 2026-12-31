package com.jd.mallcoo.custom.core.client.coupon.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-03-13
 */
public class SendCouponRequest {
    /**
     *  用户信息集合【必填】
     */
    public List<SendCouponUserInfo> UserList ;

    /**
     *   商场ID【必填】
     */
    public Long MallID ;

    /**
     * 是否必须全部成功（如果此字段等于true，则有一张券发送失败则全部券都将发送失败）【必填】
      */

    public boolean IsAllSuccess ;

    /**
     *  领取平台类型【必填】
     */
    public Integer ChangePlatform ;

    /**
     *  操作渠道【必填】
      */
    public Integer ChangeChannel ;

    /**
     *  领取状态【必填】
     */
    public Integer  ReceiveState ;

    /**
     * 发券人ID【选填】
     */
    public long ChangePeopleID ;

    /**
     * 发券人【选填】
     */
    public String ChangePeople ;

    /**
     *  发券商户ID（主动发券请务必照实填写（没有为0），用户手动领取请无视） 猫管家发券、后台发券、盒子发券、……
     */
    public long SendShopID ;

    /**
     *  发券方（主动发券请务必照实填写，用户手动领取请无视） 猫管家发券、后台发券、盒子发券
     */
    public long SendType ;
}
