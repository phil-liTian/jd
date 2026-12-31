package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * 保存活动分类请求
 */
@ApiModel(value = "保存活动分类请求")
public class SaveClassifyRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "活动分类ID，新增时为空，编辑时必填")
    private Long id;

    @ApiModelProperty(value = "分类名称", required = true)
    @NotBlank(message = "分类名称不能为空")
    private String classifyName;

    @ApiModelProperty(value = "分类描述")
    private String desc;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getClassifyName() {
        return classifyName;
    }

    public void setClassifyName(String classifyName) {
        this.classifyName = classifyName;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }
}