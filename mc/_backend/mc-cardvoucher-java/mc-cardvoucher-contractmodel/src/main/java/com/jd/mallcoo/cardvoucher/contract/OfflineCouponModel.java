package com.jd.mallcoo.cardvoucher.contract;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 线下发券
 */
@Data
public class OfflineCouponModel {

    /**
     * 线下发券ID
     */
    @JsonProperty("ID")
    @Schema(description = "线下发券ID")
    private Long id;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

    /**
     * 投放ID
     */
    @JsonProperty("PIMID")
    @Schema(description = "投放ID")
    private Long pimid;

    /**
     * 是否固定日期
     */
    @JsonProperty("IsFixedDate")
    @Schema(description = "是否固定日期")
    private Boolean isFixedDate;

    /**
     * 固定结束日期
     */
    @JsonProperty("FixedEndTime")
    @Schema(description = "固定结束日期")
    private LocalDateTime fixedEndTime;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 卡券名称
     */
    @JsonProperty("CVRName")
    @Schema(description = "卡券名称")
    private String cvrName;

    /**
     * 有效期描述(拼接)
     */
    @JsonProperty("CVRValidity")
    @Schema(description = "有效期描述(拼接)")
    private String cvrValidity;
}
