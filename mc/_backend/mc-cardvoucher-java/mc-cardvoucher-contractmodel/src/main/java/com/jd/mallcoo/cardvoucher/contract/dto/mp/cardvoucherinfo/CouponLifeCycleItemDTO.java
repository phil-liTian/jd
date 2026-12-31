package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券生命周期列表项
 */
@Data
@Schema(description = "券生命周期列表项")
public class CouponLifeCycleItemDTO {

    @JsonProperty("OperateNodeName")
    @Schema(description = "节点")
    private String operateNodeName;

    @JsonProperty("ChangeTime")
    @Schema(description = "发生时间")
    private LocalDateTime changeTime;

    @JsonProperty("ChangeChannel")
    @Schema(description = "操作业务")
    private int changeChannel;

    @JsonProperty("ChangePeople")
    @Schema(description = "操作主体")
    private String changePeople;

    @JsonProperty("OperationType")
    @Schema(description = "操作账号类型")
    private int operationType;

    @JsonProperty("ChangeType")
    @Schema(description = "变更类型")
    private int changeType;
}
