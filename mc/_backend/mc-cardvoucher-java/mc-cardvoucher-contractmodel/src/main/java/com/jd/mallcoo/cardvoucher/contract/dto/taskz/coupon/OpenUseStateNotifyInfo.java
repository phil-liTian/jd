package com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券状态变更通知开放平台的业务数据
 * 对应C#: OpenUseStateNotifyInfo
 */
@Data
@Schema(description = "券状态变更通知开放平台的业务数据")
public class OpenUseStateNotifyInfo {

    /**
     * 券状态变更类型
     * <p>枚举类型: CouponChangeType</p>
     */
    @JsonProperty("ChangeType")
    @Schema(description = "券状态变更类型")
    private int changeType;

    /**
     * JSON格式的业务回调数据
     */
    @JsonProperty("BizData")
    @Schema(description = "JSON格式的业务回调数据")
    private String bizData;
}
