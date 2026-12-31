package com.jd.mallcoo.mp.mp.contract.request.home;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 配置请求
 *
 * @author mallcoo
 */
@Data
@Schema(description = "配置请求")
public class ConfigRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 集团ID
     */
    @Schema(description = "集团ID")
    private Long groupID;
}
