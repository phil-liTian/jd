package com.jd.mallcoo.open.contract.mpapi;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

@ApiModel
public class UpdateSimApiConfigRequest {

    @NotNull(message = "id不能为空")
    private Long id;

    @ApiModelProperty("业务ID")
    @NotNull(message = "业务ID不能为空")
    private Integer bizId;

    @ApiModelProperty("业务")
    @NotNull(message = "业务名称不能为空")
    private String bizName;

    @ApiModelProperty("使用属性 1：标准；2：定制")
    @NotNull(message = "使用属性不能为空")
    private Integer useType;

    @ApiModelProperty("接口名称")
    @NotNull(message = "接口名称不能为空")
    private String apiName;

    @ApiModelProperty("接口描述")
    @NotNull(message = "接口描述不能为空")
    private String desc;

    @ApiModelProperty("备注")
    private String remark;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getBizId() {
        return bizId;
    }

    public void setBizId(Integer bizId) {
        this.bizId = bizId;
    }

    public String getBizName() {
        return bizName;
    }

    public void setBizName(String bizName) {
        this.bizName = bizName;
    }

    public Integer getUseType() {
        return useType;
    }

    public void setUseType(Integer useType) {
        this.useType = useType;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
