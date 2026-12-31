package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@ApiModel
public class ShopSimpleDTO {
    /**
     * 商户Id
     */
    @ApiModelProperty(value = "商户ID")
    private Long id;
    /**
     * 集团Id
     */
    @ApiModelProperty(value = "集团Id")
    private Long groupId;
    /**
     * 项目Id
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;
    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称")
    private String name;

    /**
     * 业态ID 一级
     */
    @ApiModelProperty(value = "业态ID 一级")
    private Integer commercialTypeId;

    /**
     * 业态名称 一级
     */
    @ApiModelProperty(value = "业态名称 一级")
    private String commercialTypeName;

    /**
     * 业态ID 二级
     */
    @ApiModelProperty(value = "业态ID 二级")
    private Integer subCommercialTypeId;

    /**
     * 业态名称 二级
     */
    @ApiModelProperty(value = "业态名称 二级")
    private String subCommercialTypeName;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public Integer getSubCommercialTypeId() {
        return subCommercialTypeId;
    }

    public void setSubCommercialTypeId(Integer subCommercialTypeId) {
        this.subCommercialTypeId = subCommercialTypeId;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }
}
