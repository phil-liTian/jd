package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 选择的券记录
 */
@Data
public class SelCouponRecord {

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private Long picmid;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

    /**
     * 券模板名称
     */
    @JsonProperty("CVRName")
    @Schema(description = "券模板名称")
    private String cvrName;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 券选择张数量
     */
    @JsonProperty("PutCount")
    @Schema(description = "券选择张数量")
    private Integer putCount;

    /**
     * 券有效期
     */
    @JsonProperty("CouponDesc")
    @Schema(description = "券有效期")
    private String couponDesc;
}
