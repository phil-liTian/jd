package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;

/**
 * 停用能力域请求
 *
 * @author mallcoo
 */
public class CapabilityDisableRequest {

    /** 能力域ID */
    @NotNull(message = "能力域ID不能为空")
    @Schema(description = "能力域ID", required = true)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
