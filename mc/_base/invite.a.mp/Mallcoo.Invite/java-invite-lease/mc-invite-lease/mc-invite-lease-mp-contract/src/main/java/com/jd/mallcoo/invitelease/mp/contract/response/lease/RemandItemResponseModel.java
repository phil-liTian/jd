package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

 /**
  * 归还物品响应模型
  */
@Data
@Schema(description = "归还物品响应模型")
public class RemandItemResponseModel {

    /**
     * 成功
     */
    @JsonProperty("success")
    @Schema(description = "成功")
    private Boolean success;

    /**
     * 消息
     */
    @JsonProperty("msg")
    @Schema(description = "消息")
    private String msg;
}