package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 微信领取列表返回
 */
@Data
@Schema(description = "微信领取列表返回")
public class WXReceiveListModel {

    /**
     * ID（冻结表）
     */
    @JsonProperty("ID")
    @Schema(description = "ID（冻结表）")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 是否已经领取
     */
    @JsonProperty("IsReceived")
    @Schema(description = "是否已经领取")
    private Boolean isReceived;

    /**
     * 标识
     */
    @JsonProperty("GUID")
    @Schema(description = "标识")
    private String guid;

    /**
     * 券数据列表
     */
    @JsonProperty("RefCouponRecordList")
    @Schema(description = "券数据列表")
    private List<RefCouponRecord> refCouponRecordList;
}
