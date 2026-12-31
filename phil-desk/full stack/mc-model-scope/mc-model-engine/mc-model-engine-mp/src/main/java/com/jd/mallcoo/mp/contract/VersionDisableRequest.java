package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;

/**
 * 停用版本请求
 *
 * @author mallcoo
 */
public class VersionDisableRequest {

    /** 版本ID */
    @NotNull(message = "版本ID不能为空")
    @Schema(description = "版本ID", required = true)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
