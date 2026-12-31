package com.jd.mallcoo.custom.mp.contract.request.dlsdgc;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

public class ChangeGiftActivityRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    @NotNull(message = "ID不能为空！")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "修改状态（1:上线；0:下线；-1:删除；）")
    @NotNull(message = "修改类型不能为空")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
