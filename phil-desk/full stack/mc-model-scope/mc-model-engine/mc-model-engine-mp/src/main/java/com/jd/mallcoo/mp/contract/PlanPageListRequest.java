package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 方案分页查询请求
 *
 * @author mallcoo
 */
public class PlanPageListRequest extends BasePageRequest {

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

    /** 方案类型 */
    @Schema(description = "方案类型")
    private Integer type;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
