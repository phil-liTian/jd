package com.jd.mallcoo.mp.mp.contract.response.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 素材总列表响应DTO
 */
@Data
@Schema(description = "素材总列表响应")
public class MaterialAllListResponse {

    @Schema(description = "是否成功")
    private Boolean success;
}
