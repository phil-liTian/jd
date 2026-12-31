package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class DeleteAuthorityRequest {

    /**
     * 主键，接口ID
     */
    @NotNull
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
