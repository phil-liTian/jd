package com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BasePageListParam;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.time.LocalDateTime;

/**
 * 券状态变更记录查询实体
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class SelCouponOpParam extends BasePageListParam {

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 券ID
     */
    @JsonProperty("CVIID")
    @Schema(description = "券ID")
    private Long cviid;

    /**
     * 变更类型
     *
     * <p>枚举类型: CouponChangeType</p>
     */
    @JsonProperty("ChangType")
    @Schema(description = "变更类型")
    private Integer changType;

    /**
     * 变更开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "变更开始时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime startTime;

    /**
     * 变更结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "变更结束时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime endTime;
}
