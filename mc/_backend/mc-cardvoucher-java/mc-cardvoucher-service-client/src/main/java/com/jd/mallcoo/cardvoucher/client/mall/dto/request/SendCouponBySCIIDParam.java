package com.jd.mallcoo.cardvoucher.client.mall.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 通过SCIID发送优惠券参数
 */
@Data
@Accessors(chain = true)
public class SendCouponBySCIIDParam {

    /**
     * SCIID
     */
    private String SCIID;

    /**
     * 用户ID
     */
    private Long UserID;

    /**
     * 用户名
     */
    private String UserName;

    /**
     * 昵称
     */
    private String NickName;

    /**
     * 卡号
     */
    private String CardNo;

    /**
     * 手机号
     */
    private String Mobile;

    /**
     * 获取操作类型
     */
    private Integer GetOPType;
}