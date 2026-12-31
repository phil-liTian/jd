package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 模型版本分页查询请求
 *
 * @author mallcoo
 */
public class VersionPageListRequest extends BasePageRequest {

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

    /** 模型名称 */
    @Schema(description = "模型名称")
    private String modelName;

    /** 能力域ID */
    @Schema(description = "能力域ID")
    private Long capabilityId;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getModelName() {
        return modelName;
    }

    public void setModelName(String modelName) {
        this.modelName = modelName;
    }

    public Long getCapabilityId() {
        return capabilityId;
    }

    public void setCapabilityId(Long capabilityId) {
        this.capabilityId = capabilityId;
    }
}
