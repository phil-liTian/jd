package com.jd.mallcoo.mp.mp.contract.request.home;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 首页请求
 *
 * @author mallcoo
 */
@Data
@Schema(description = "首页请求")
public class HomeIndexRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;
}
