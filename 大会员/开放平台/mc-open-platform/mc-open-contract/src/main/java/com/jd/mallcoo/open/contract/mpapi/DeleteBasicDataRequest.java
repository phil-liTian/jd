package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;

public class DeleteBasicDataRequest {

    /**
     * 主键
     */
    @NotNull(message = "id不能为空")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
