package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Autor： ygm
 * @date： 2022/2/25
 * @description：
 */
public class QryTaskConfigReq extends BaseMallIDRequest {

    @ApiModelProperty(value = "任务编号")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
