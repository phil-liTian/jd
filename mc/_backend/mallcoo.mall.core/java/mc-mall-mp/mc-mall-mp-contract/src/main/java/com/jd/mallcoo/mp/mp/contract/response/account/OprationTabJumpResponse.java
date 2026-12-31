package com.jd.mallcoo.mp.mp.contract.response.account;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "操作标签跳转响应")
public class OprationTabJumpResponse {

    @Schema(description = "视图名称")
    private String viewName;
}
