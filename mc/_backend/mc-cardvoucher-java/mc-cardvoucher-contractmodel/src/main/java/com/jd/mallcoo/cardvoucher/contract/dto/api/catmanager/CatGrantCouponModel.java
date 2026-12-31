package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.ArrayList;

/**
 * 领取返回数据
 */
@Data
@Schema(description = "领取返回数据")
public class CatGrantCouponModel {

    /**
     * 冻结ID
     */
    @JsonProperty("FrozenID")
    @Schema(description = "冻结ID")
    private Long frozenID;

    /**
     * 成功数量
     */
    @JsonProperty("SuccessCount")
    @Schema(description = "成功数量")
    private Integer successCount;

    /**
     * 失败数量
     */
    @JsonProperty("FaileCount")
    @Schema(description = "失败数量")
    private Integer faileCount;

    /**
     * 成功
     */
    @JsonProperty("SuccessList")
    @Schema(description = "成功")
    private List<ReceiveCouponResult> successList;

    /**
     * 失败
     */
    @JsonProperty("FaileList")
    @Schema(description = "失败")
    private List<ReceiveCouponResult> faileList;

    /**
     * 构造函数
     */
    public CatGrantCouponModel() {
        successList = new ArrayList<>();
        faileList = new ArrayList<>();
    }
}
