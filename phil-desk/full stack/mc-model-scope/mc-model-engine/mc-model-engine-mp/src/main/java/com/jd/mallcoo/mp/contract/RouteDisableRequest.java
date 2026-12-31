package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;

/**
 * 停用路由模板请求
 *
 * @author mallcoo
 */
public class RouteDisableRequest {

    /** 路由模板ID */
    @NotNull(message = "路由模板ID不能为空")
    @Schema(description = "路由模板ID", required = true)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
