package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-14
 */
@ApiModel(value = "")
public class HuiJuServiceIDRequest extends BaseMallIDRequest {
    /**
     * 主键ID
     */
    @ApiModelProperty(value = "主键ID",name = "ID")
    @JsonProperty("ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
