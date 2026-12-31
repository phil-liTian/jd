package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class DeleteAuthorityClassifyRequest {

    /**
     * 主键，权限分类ID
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
