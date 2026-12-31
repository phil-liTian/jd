package com.jd.mallcoo.mp.host.mp.contract.request.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存APP版本配置请求
 */
@Data
@Schema(description = "保存APP版本配置请求")
public class SaveAppVersionRequest {

    @Schema(description = "配置数据JSON")
    private String data;
}
