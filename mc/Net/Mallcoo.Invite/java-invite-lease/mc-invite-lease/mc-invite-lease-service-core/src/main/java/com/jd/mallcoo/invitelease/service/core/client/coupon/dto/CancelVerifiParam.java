package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import java.util.List;

public class CancelVerifiParam {

    //
    // 摘要:
    //     待撤销券集合[必填]
    public List<CouponInfo_CancelVerifiParam> CouponInfoList;

    //
    // 摘要:
    //     是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置
    public boolean IsAllowCouponConfig;

    //
    // 摘要:
    //     变更渠道[必填]
    public Integer ChangeChannel;

    //
    // 摘要:
    //     变更人ID[必填]
    public long ChangePeopleID;

    //
    // 摘要:
    //     变更人[必填]
    public String ChangePeople;

    //
    // 摘要:
    //     变更平台[必填]
    public Integer ChangePlatform;


    //
    // 摘要:
    //     要核销的券信息【参数】
    public static class CouponInfo_CancelVerifiParam
    {
        //
        // 摘要:
        //     商场ID【必填】
        public long MallID;

        //
        // 摘要:
        //     商家(商家帐号登录时传入)
        public long ShopID;

        //
        // 摘要:
        //     券码【必填】
        public String VCode;

        //
        // 摘要:
        //     撤销原因类型（撤销核销check接口可以不传）
        public List<Integer> CancelTypeList;

        //
        // 摘要:
        //     撤销核销原因描述（撤销核销check接口可以不传）
        public String CancelDesc;

    }
}
