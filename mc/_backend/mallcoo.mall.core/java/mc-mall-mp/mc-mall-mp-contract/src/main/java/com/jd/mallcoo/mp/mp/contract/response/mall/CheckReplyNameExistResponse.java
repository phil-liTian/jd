package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 检查快捷回复名称是否存在响应DTO
 * 对应 .NET MallController.CheckReplyNameIsExist 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "检查快捷回复名称是否存在响应")
public class CheckReplyNameExistResponse {

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("Err")
    @Schema(description = "错误信息")
    private String err;
}
