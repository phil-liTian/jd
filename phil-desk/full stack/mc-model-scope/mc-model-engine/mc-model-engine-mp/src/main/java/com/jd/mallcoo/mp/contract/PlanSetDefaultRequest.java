package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;

/**
 * 设为默认方案请求
 *
 * @author mallcoo
 */
public class PlanSetDefaultRequest {

    /** 方案ID */
    @NotNull(message = "方案ID不能为空")
    @Schema(description = "方案ID", required = true)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
