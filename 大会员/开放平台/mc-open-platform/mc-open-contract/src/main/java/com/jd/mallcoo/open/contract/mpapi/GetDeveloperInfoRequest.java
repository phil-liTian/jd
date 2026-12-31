package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class GetDeveloperInfoRequest {

    @NotNull
    @Min(1)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
