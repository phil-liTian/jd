package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class TuanGoodsInfoDto {
    /**
     * 卡券名
     */
    @Schema(description = "卡券名")
    @JsonProperty("GoodsName")
    private String goodsName;

    /**
     * 有效期
     */
    @Schema(description = "有效期")
    @JsonProperty("ExpDate")
    private String expDate;

    /**
     * 剩余数量
     */
    @Schema(description = "剩余数量")
    @JsonProperty("RemainingCount")
    private int remainingCount;

    /**
     * 总数
     */
    @Schema(description = "总数")
    @JsonProperty("TotalCount")
    private int totalCount;

    /**
     * 二维码地址
     */
    @Schema(description = "二维码地址")
    @JsonProperty("ImageUrl")
    private String imageUrl;

    @JsonProperty("CardVcode")
    private String cardVcode;

    /**
     * 卡券类型
     */
    @Schema(description = "卡券类型")
    @JsonProperty("CardVoucherType")
    private int cardVoucherType;

    /**
     * 卡券类型简写
     */
    @Schema(description = "卡券类型简写")
    @JsonProperty("CardVoucherTypeShort")
    private String cardVoucherTypeShort;

    /**
     * 投放ID
     */
    @Schema(description = "投放ID")
    @JsonProperty("CouponPutId")
    private long couponPutId;

    /**
     * 三级渠道ID列表
     */
    @Schema(description = "三级渠道ID列表")
    @JsonProperty("BusinessIDList")
    private List<String> businessIDList;
}