package com.jd.mallcoo.crm.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

public class CategoryRequest {
    /**
     * 【必填】所在商场ID
     */
    @Min(1)
    @ApiModelProperty(value = "项目id")
    @NotNull
    private Long projectId;

    /**
     * 【必填】层级，只有两级【1和2】
     */
    @ApiModelProperty(value = "【必填】层级，只有两级【1和2】")
    @NotNull
    @InList({1,2})
    private Integer level;
    /**
     * 【必填】名称
     */
    @ApiModelProperty(value = "【必填】名称")
    @NotBlank
    private String name;

    /**
     * 【必填】外部系统业态ID
     */
    @ApiModelProperty(value = "【必填】外部系统业态ID")
    @NotBlank
    private String thirdMallCategoryId;

    /**
     * 【必填】状态【0：冻结或禁用；1：正常或启用】
     */
    @ApiModelProperty(value = "【必填】状态【1：正常或启用; 2：冻结或禁用】")
    @NotNull
    @InList({1,2})
    private Integer bizStatus;

    /**
     * 【如果是二层级必填】外部系统业态父级ID（如果是一层级则可以不需要传）
     */
    @ApiModelProperty(value = "【如果是二层级必填】外部系统业态父级ID（如果是一层级则可以不需要传）")
    private String parentThirdMallCategoryId;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Integer getLevel() {
        return level;
    }

    public void setLevel(Integer level) {
        this.level = level;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getThirdMallCategoryId() {
        return thirdMallCategoryId;
    }

    public void setThirdMallCategoryId(String thirdMallCategoryId) {
        this.thirdMallCategoryId = thirdMallCategoryId;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public String getParentThirdMallCategoryId() {
        return parentThirdMallCategoryId;
    }

    public void setParentThirdMallCategoryId(String parentThirdMallCategoryId) {
        this.parentThirdMallCategoryId = parentThirdMallCategoryId;
    }
}
