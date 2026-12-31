package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.io.Serializable;

public class QryMonthCarUserReq implements Serializable {

    @ApiModelProperty(value = "id")
    @NotNull(message = "id必传")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
