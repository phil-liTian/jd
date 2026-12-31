package com.jd.mallcoo.mp.host.mp.contract.request.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存APP信息配置关联请求
 */
@Data
@Schema(description = "保存APP信息配置关联请求")
public class SaveProjectAppRequest {

    @Schema(description = "配置数据JSON")
    private String data;
}
