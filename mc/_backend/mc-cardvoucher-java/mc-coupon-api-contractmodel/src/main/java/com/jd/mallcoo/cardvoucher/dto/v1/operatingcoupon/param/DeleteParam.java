package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import lombok.Data;

import java.io.Serializable;

/**
 * [删除券接口]参数
 */
@Data
public class DeleteParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private Long mallID;

    /**
     * 用户ID【必填】
     */
    private Long userID;

    /**
     * 券ID【必填】
     */
    private Long couponID;

    /**
     * 变更渠道【必填】
     */
    private Integer changeChannel;

    /**
     * 变更平台【必填】
     */
    private Integer changePlatform;

    /**
     * 变更人ID【必填】（如果是在券包删除这里就是用户ID）
     */
    private Long changePeopleID;

    /**
     * 变更人【必填】（如果是在券包删除这里就是用户昵称+用户姓名【格式：string.Format("{0}[{1}]", NickName, UserName)】）
     */
    private String changePeople;
}
