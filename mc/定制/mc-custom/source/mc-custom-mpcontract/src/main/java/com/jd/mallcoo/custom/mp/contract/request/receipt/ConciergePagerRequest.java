package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 礼宾台列表分页查询请求
 */
@ApiModel(value = "礼宾台列表分页查询请求")
public class ConciergePagerRequest extends BasePageRequest {

    @ApiModelProperty(value = "礼宾台名称（模糊查询）")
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