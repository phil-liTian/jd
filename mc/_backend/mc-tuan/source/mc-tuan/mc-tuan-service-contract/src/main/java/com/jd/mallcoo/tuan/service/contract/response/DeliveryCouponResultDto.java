package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.dto.DeliveryCouponInfo;
import com.jd.mallcoo.tuan.service.contract.dto.DeliveryErrorRecordDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 发券结果转换实体
 */
@Data
public class DeliveryCouponResultDto {

    @Schema(description = "是否有失败")
    @JsonProperty("HasFailed")
    private Boolean hasFailed;

    /**
     * 需要重试发券
     */
    @Schema(description = "需要重试发券")
    @JsonProperty("IsNeedReDelivery")
    private Boolean isNeedReDelivery;

    /**
     * 已发券列表
     */
    @Schema(description = "已发券列表")
    @JsonProperty("DeliveryedCoupons")
    private List<DeliveryCouponInfo> deliveryedCoupons;

    /**
     * 发券失败
     */
    @Schema(description = "发券失败")
    @JsonProperty("ErrorRecords")
    private List<DeliveryErrorRecordDto> errorRecords;
}
