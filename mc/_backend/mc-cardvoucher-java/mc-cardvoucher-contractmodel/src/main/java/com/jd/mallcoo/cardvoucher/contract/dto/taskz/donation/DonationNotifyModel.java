package com.jd.mallcoo.cardvoucher.contract.dto.taskz.donation;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 转赠消息通知Model
 */
@Data
@Schema(description = "转赠消息通知Model")
public class DonationNotifyModel {

    /**
     * 商场ID
     * @deprecated 已废弃，新代码勿引用，改用 {@link #sendNodeID}
     */
    @Deprecated
    @JsonProperty("MallID")
    @Schema(description = "商场ID（已废弃）")
    private Long mallID;

    /**
     * 发放节点ID[CardVoucherInfoV2.SendNodeID]
     */
    @JsonProperty("SendNodeID")
    @Schema(description = "发放节点ID")
    private Long sendNodeID;

    /**
     * 转赠标识号（全表唯一，GUID）
     */
    @JsonProperty("DonationNo")
    @Schema(description = "转赠标识号（全表唯一，GUID）")
    private String donationNo;

    /**
     * 券ID[CardVoucherInfo.ID]
     */
    @JsonProperty("CVIID")
    @Schema(description = "券ID[CardVoucherInfo.ID]")
    private Long cviID;

    /**
     * 赠与人UID
     */
    @JsonProperty("BestowUserID")
    @Schema(description = "赠与人UID")
    private Long bestowUserID;

    /**
     * 受赠人UID
     */
    @JsonProperty("AcceptUserID")
    @Schema(description = "受赠人UID")
    private Long acceptUserID;

    /**
     * 受赠领取时间
     */
    @JsonProperty("AcceptTime")
    @Schema(description = "受赠领取时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime acceptTime;
}
