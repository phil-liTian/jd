package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存商场商户标签响应DTO
 * 对应 .NET MallController.SaveMallTag 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存商场商户标签响应")
public class SaveMallTagResponse {

    @JsonProperty("M")
    @Schema(description = "状态码")
    private Integer m;

    @JsonProperty("D")
    @Schema(description = "是否成功")
    private Boolean d;

    @JsonProperty("E")
    @Schema(description = "消息")
    private String e;
}
