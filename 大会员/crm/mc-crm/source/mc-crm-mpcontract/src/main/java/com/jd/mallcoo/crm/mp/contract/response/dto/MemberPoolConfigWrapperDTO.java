package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 会员池设置包装信息
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@ApiModel("会员池设置包装信息")
public class MemberPoolConfigWrapperDTO extends MemberPoolConfigDTO {
    /**
     * 会员池名称
     */
    @ApiModelProperty(value = "会员池名称")
    private String memberPoolName;

    /**
     * 会员池包含的项目列表
     */
    @ApiModelProperty(value = "会员池包含的项目列表")
    private List<ProjectBaseDTO> projects;

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public List<ProjectBaseDTO> getProjects() {
        return projects;
    }

    public void setProjects(List<ProjectBaseDTO> projects) {
        this.projects = projects;
    }
}
