package com.jd.mallcoo.custom.mp.contract.response.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 礼宾台响应
 */
@ApiModel(value = "礼宾台响应")
public class ConciergeResponse extends BaseDto{

    @ApiModelProperty(value = "礼宾台名称")
    private String conciergeName;

    @ApiModelProperty(value = "状态：1-启用，0-禁用")
    private Integer status;

    public String getConciergeName() {
        return conciergeName;
    }

    public void setConciergeName(String conciergeName) {
        this.conciergeName = conciergeName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

}