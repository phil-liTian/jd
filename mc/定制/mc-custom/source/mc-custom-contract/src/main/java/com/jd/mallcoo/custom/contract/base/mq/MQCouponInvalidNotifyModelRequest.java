package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class MQCouponInvalidNotifyModelRequest implements ICustomValidate {

    //
    // 摘要:
    //     作废时间
    public String InvalidTime ;
    //
    // 摘要:
    //     商场ID
    public Long MallID ;

    //
    // 摘要:
    //     用户ID
    public Long UserID ;

    //
    // 摘要:
    //     券码 - 发券时仅第三方券会有值且与券包展示逻辑一致；核销、过期、作废时都有值。
    public String VCode ;

    //
    // 摘要:
    //     券投放渠道枚举
    public Integer ChannelEnumValue ;

    //
    // 摘要:
    //     第三方ID【一级渠道ID】
    public String ThirdPartyID ;

    //
    // 摘要:
    //     第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
    public String ThirdPartyItemID ;

    //
    // 摘要:
    //     事务ID【三级渠道ID】
    public String BussinessID ;

    //
    // 摘要:
    //     追踪ID【四级渠道ID】
    public String TraceID ;

    @Override
    public String validate() {
        return null;
    }
}
