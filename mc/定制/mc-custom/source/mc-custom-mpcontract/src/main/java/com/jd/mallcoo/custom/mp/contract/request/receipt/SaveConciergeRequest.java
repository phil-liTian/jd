package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * 保存礼宾台请求
 */
@ApiModel(value = "保存礼宾台请求")
public class SaveConciergeRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "礼宾台ID，新增时为空，编辑时必填")
    private Long id;

    @ApiModelProperty(value = "礼宾台名称", required = true)
    @NotBlank(message = "礼宾台名称不能为空")
    private String conciergeName;

    @ApiModelProperty(value = "礼宾台描述")
    private String desc;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getConciergeName() {
        return conciergeName;
    }

    public void setConciergeName(String conciergeName) {
        this.conciergeName = conciergeName;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }
}