package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 基础集团信息，只包含必须字段
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@ApiModel("基础集团信息，只包含必须字段")
public class OrganizeBaseDTO {
    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    private Long id;

    /**
     * 集团名称
     */
    @ApiModelProperty(value = "集团名称，不超过20个字符", required = true)
    private String name;

    /**
     * 集团类型
     */
    @ApiModelProperty(value = "集团类型，取值：1-会员积分池统一,2-会员积分池分开,3-每个项目独享会员积分体系", required = true, allowableValues = "1,2,3")
    private Integer businessPoolType;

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
}
