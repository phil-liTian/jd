package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "创建订单返回模型")
public class CreateModel {

    @Schema(description = "订单号")
    @JsonProperty("OrderId")
    private String orderId;

    @Schema(description = "支付单已创建")
    @JsonProperty("PayOrderCreated")
    private Boolean payOrderCreated;

    @Schema(description = "图形验证码")
    @JsonProperty("Captch")
    private String captch;

    @Schema(description = "图形验证码Key")
    @JsonProperty("CaptchKey")
    private String captchKey;

    @Schema(description = "全积分支付")
    @JsonProperty("IsFullScorePayment")
    private Boolean isFullScorePayment;

    @Schema(description = "支付中心订单号")
    @JsonProperty("PayOrderId")
    private String payOrderId;

}
