package com.jd.mallcoo.mp.host.mp.contract.response.aliappauth;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 应用类型启用状态项
 *
 * @author mallcoo
 */
@Data
@Schema(description = "应用类型启用状态项")
public class AppTypeEnabledItem {

    @Schema(description = "应用类型")
    private Integer appType;

    @Schema(description = "是否启用")
    private Boolean enabled;

    public AppTypeEnabledItem() {
    }

    public AppTypeEnabledItem(Integer appType, Boolean enabled) {
        this.appType = appType;
        this.enabled = enabled;
    }
}