package com.jd.mallcoo.custom.contract.dto.dlsdgc;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 */
public class UsableBonusRequest extends BaseMallIDRequest {
    /**ID*/
    @ApiModelProperty(value = "活动ID")
    @NotNull(message = "ID不能为空！")
    @JsonProperty("ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
