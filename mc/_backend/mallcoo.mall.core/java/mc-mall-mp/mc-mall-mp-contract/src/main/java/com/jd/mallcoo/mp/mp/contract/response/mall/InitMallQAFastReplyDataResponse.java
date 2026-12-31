package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 初始化快速回复数据响应
 * 对应 .NET: InitMallQAFastReplyData
 *
 * @author mallcoo
 */
@Data
@Schema(description = "初始化快速回复数据响应")
public class InitMallQAFastReplyDataResponse {

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;
}
