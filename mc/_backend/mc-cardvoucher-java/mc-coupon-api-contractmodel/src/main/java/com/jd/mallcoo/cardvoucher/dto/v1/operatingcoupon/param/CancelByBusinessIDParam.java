package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import lombok.Data;
import java.io.Serializable;

/**
 * 通过BusinessID取消券参数
 */
@Data
public class CancelByBusinessIDParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     *
     * @deprecated 已废弃，改用 {@link #nodeID}（与券上 SendNodeID 匹配）
     */
    @Deprecated
    private Long mallID;

    /**
     * 操作方节点ID【必填】（与券上 CardVoucherInfoV2.SendNodeID 匹配）
     */
    private Long nodeID;

    /**
     * 用户ID【必填】
     */
    private Long uid;

    /**
     * 事务ID【必填】
     */
    private String bussinessID;

    /**
     * 变更渠道【必填】（CouponChangeChannelV2枚举）
     */
    private int changeChannel;

    /**
     * 变更人ID【必填】
     */
    private Long changePeopleID;

    /**
     * 变更人【必填】
     */
    private String changePeople;

    /**
     * 变更平台【必填】（CouponChangePlatformV2枚举）
     */
    private int changePlatform;

    /**
     * 是否必须全部成功（如果此字段等于true，则有一张券撤销失败则全部券都将撤销失败）【必填】
     * 默认是：true
     */
    private Boolean isAllSuccess = true;
}
