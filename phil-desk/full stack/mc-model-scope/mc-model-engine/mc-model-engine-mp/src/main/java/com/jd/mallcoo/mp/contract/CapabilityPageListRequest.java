package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 能力域分页查询请求
 *
 * @author mallcoo
 */
public class CapabilityPageListRequest extends BasePageRequest {

    /** 能力域code */
    @Schema(description = "能力域code")
    private String code;

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
