package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.ZeroToNull;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 用户包装类，额外返回用户激活的项目列表
 *
 * @author YUANCHENGMAN
 * @date 2020-08-28
 */
@ZeroToNull
@ApiModel(value = "用户包装类，额外返回用户激活的项目列表")
public class UserWrapperDTO extends UserDTO {
    /**
     * 用户激活的项目列表
     */
    @ApiModelProperty(value = "用户激活的项目列表")
    private List<ProjectBaseDTO> activedProjects;

    public List<ProjectBaseDTO> getActivedProjects() {
        return activedProjects;
    }

    public void setActivedProjects(List<ProjectBaseDTO> activedProjects) {
        this.activedProjects = activedProjects;
    }
}
