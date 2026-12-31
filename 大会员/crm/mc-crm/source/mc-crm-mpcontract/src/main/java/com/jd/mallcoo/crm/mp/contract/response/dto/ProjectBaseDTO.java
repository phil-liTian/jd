package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 项目基础信息
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
@ApiModel(value = "项目基础信息")
public class ProjectBaseDTO {

    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long id;

    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String name;

    /**
     * 会员池id
     */
    @ApiModelProperty(value = "会员池id")
    private Long memberPoolId;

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

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }
}
