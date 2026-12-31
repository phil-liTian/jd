package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;

/**
 * [口令核销接口]参数
 */
@Data
public class PasswordUseParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private Long mallID;

    /**
     * 商场名称【必填】
     */
    private String mallName;

    /**
     * 核销口令【必填】
     */
    private String password;

    /**
     * 用户ID【必填】
     */
    private Long userID;

    /**
     * 券码【必填】
     */
    private String vCode;

    /**
     * 变更渠道【必填】
     */
    private Integer changeChannel;

    /**
     * 变更平台【必填】
     */
    private Integer changePlatform;
}
