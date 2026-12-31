package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;

public class UpdateApiConfigStatusRequest {

    @NotNull(message = "id不能为空")
    private Long id;

    /**
     * 状态 0：待发布；1：预发布；2：已下架；3：已上线
     */
    @NotNull(message = "状态不能为空")
    private Integer status;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
