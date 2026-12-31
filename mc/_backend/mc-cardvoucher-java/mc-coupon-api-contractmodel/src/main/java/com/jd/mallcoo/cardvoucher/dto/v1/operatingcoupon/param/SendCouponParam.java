package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 多券领取接口[参数]
 */
@Data
public class SendCouponParam implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 用户信息集合【必填】
     */
    private List<SendCoupon_UserInfo> userList;

    /**
     * 集团ID【已废弃，使用NodeID代替】
     */
    @Deprecated
    @Schema(description = "已废弃，使用NodeID代替", deprecated = true)
    private Long groupID;

    /**
     * 商场ID【已废弃，使用NodeID代替】
     */
    @Deprecated
    @Schema(description = "已废弃，使用NodeID代替", deprecated = true)
    private Long mallID;

    /**
     * 节点ID【必填】
     */
    @Schema(description = "节点ID【必填】")
    private Long nodeID;

    /**
     * 是否必须全部成功（如果此字段等于true，则有一张券发送失败则全部券都将发送失败）【必填】
     */
    @JsonProperty("isAllSuccess")
    private Boolean allSuccess;

    /**
     * 领取平台类型【必填】
     */
    private Integer changePlatform;

    /**
     * 操作渠道【必填】
     */
    private Integer changeChannel;

    /**
     * 领取状态【必填，默认 Receive】
     */
    @Schema(description = "领取状态，默认 Receive")
    private int receiveState;

    /**
     * 发券人ID【选填】
     */
    private Long changePeopleID;

    /**
     * 发券人【选填】
     */
    private String changePeople;

    /**
     * 发券商户ID【已废弃】
     */
    @Deprecated
    @Schema(description = "已废弃", deprecated = true)
    private Long sendShopID;

    /**
     * 发券方【已废弃】
     */
    @Deprecated
    @Schema(description = "已废弃", deprecated = true)
    private Integer sendType;

    public SendCouponParam() {
        this.userList = new ArrayList<>();
        this.receiveState = ReceiveState.Receive.getCode();
    }
}
