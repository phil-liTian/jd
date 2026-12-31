package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 路由模板分页查询请求
 *
 * @author mallcoo
 */
public class RoutePageListRequest extends BasePageRequest {

    /** 能力域ID */
    @Schema(description = "能力域ID")
    private Long capabilityId;

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

    public Long getCapabilityId() {
        return capabilityId;
    }

    public void setCapabilityId(Long capabilityId) {
        this.capabilityId = capabilityId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
