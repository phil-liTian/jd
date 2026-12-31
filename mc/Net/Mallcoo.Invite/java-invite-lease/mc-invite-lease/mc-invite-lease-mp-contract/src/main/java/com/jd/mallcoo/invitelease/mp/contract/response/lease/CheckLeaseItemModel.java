package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

 /**
  * 验证出借模型
  * 对应 C# CheckLeaseItem
  */
@Data
@Schema(description = "验证出借模型，对应 C# CheckLeaseItem")
public class CheckLeaseItemModel {

    /**
     * 是否成功
     */
    @JsonProperty("success")
    @Schema(description = "是否成功")
    private Boolean success;

    /**
     * 是否即将归还
     */
    @JsonProperty("isSoonRemand")
    @Schema(description = "是否即将归还")
    private Boolean isSoonRemand;
}