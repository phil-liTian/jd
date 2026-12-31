package com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 撤销核销入参（V2）
 */
@Data
@Schema(description = "撤销核销入参（V2）")
public class ResetCouponV2Request {

    @Schema(description = "券码", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("VCode")
    private String vCode;

    @Schema(description = "用户ID", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("UserID")
    private Long userID;

    @Schema(description = "撤销原因类型（1：其他；2：服务人员失误；3：核销错了）", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("CancelTypeList")
    private List<Integer> cancelTypeList;

    @Schema(description = "撤销核销原因描述")
    @JsonProperty("CancelDesc")
    private String cancelDesc;
}
