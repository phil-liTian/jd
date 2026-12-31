package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 活动分类列表分页查询请求
 */
@ApiModel(value = "活动分类列表分页查询请求")
public class ClassifyPagerRequest extends BasePageRequest {

    @ApiModelProperty(value = "分类名称（模糊查询）")
    private String classifyName;

    @ApiModelProperty(value = "状态：1-启用，0-禁用")
    private Integer status;

    public String getClassifyName() {
        return classifyName;
    }

    public void setClassifyName(String classifyName) {
        this.classifyName = classifyName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

}