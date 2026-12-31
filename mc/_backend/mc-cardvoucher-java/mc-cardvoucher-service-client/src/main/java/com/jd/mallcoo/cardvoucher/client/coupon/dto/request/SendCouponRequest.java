package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Info.OperationMethod;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.ArrayList;
import java.util.List;

/**
 * 发放优惠券请求
 */
@Data
@Accessors(chain = true)
public class SendCouponRequest {
    //
    // 摘要:
    //     用户信息集合【必填】
    public List<SendCoupon_UserInfo> userList ;

    //
    // 摘要:
    //     集团ID【集团业务发券必填，否则请勿填写】
    public long groupID ;

    //
    // 摘要:
    //     商场ID【必填】
    public long mallID ;

    //
    // 摘要:
    //     是否必须全部成功（如果此字段等于true，则有一张券发送失败则全部券都将发送失败）【必填】
    public boolean isAllSuccess ;

    //
    // 摘要:
    //     领取平台类型【必填】
    public int changePlatform ;

    //
    // 摘要:
    //     操作渠道【必填】
    public int changeChannel ;

    //
    // 摘要:
    //     领取状态【必填】
    public int receiveState ;

    //
    // 摘要:
    //     发券人ID【选填】
    public long  changePeopleID ;

    //
    // 摘要:
    //     发券人【选填】
    public String changePeople ;

    //
    // 摘要:
    //     发券商户ID（主动发券请务必照实填写（没有为0），用户手动领取请无视） 猫管家发券、后台发券、盒子发券、……
    public long sendShopID ;

    //
    // 摘要:
    //     发券方（主动发券请务必照实填写，用户手动领取请无视） 猫管家发券、后台发券、盒子发券
    public int sendType ;

    public SendCouponRequest() {
        userList=new ArrayList<>();
        receiveState = ReceiveState.Receive.getCode();
        sendShopID = 0L;
        sendType = OperationMethod.None.getCode();
    }
}