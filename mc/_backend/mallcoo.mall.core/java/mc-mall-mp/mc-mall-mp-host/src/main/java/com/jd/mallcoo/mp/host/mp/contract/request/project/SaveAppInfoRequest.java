package com.jd.mallcoo.mp.host.mp.contract.request.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存APP配置请求
 */
@Data
@Schema(description = "保存APP配置请求")
public class SaveAppInfoRequest {

    @Schema(description = "配置数据JSON")
    private String data;

    @Schema(description = "证书列表")
    private String certificatelist;

    @Schema(description = "证书1")
    private String certificate1;

    @Schema(description = "证书2")
    private String certificate2;

    @Schema(description = "证书3")
    private String certificate3;

    @Schema(description = "证书4")
    private String certificate4;
}
