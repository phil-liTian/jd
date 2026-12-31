package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 集团简单信息
 *
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
@ApiModel(value = "集团简单信息")
public class OrganizeSimpleDTO {
    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    private Long id;
    /**
     * 集团名称
     */
    @ApiModelProperty(value = "集团名称")
    private String name;
    /**
     * 集团类型
     */
    @ApiModelProperty(value = "集团类型。取值：1-全集团会员积分通,2-集团下部分项目会员积分通,3-每个项目单独会员积分通", allowableValues = "1,2,3")
    private Integer businessPoolType;
    /**
     * 描述
     */
    @ApiModelProperty(value = "描述")
    private String ogDesc;
    /**
     * 集团包含的项目集合
     */
    @ApiModelProperty(value = "集团包含的项目集合")
    private List<ProjectBaseDTO> projects;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getBusinessPoolType() {
        return businessPoolType;
    }

    public void setBusinessPoolType(Integer businessPoolType) {
        this.businessPoolType = businessPoolType;
    }

    public String getOgDesc() {
        return ogDesc;
    }

    public void setOgDesc(String ogDesc) {
        this.ogDesc = ogDesc;
    }

    public List<ProjectBaseDTO> getProjects() {
        return projects;
    }

    public void setProjects(List<ProjectBaseDTO> projects) {
        this.projects = projects;
    }
}
