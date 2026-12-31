package com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool;

import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectBaseDTO;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 获取指定积分池明细返回DTO
 *
 * @author gelian
 * @date 2020/9/2 19:36
 */
@ApiModel(value = "获取指定积分池明细返回DTO")
public class BonusPoolInfoDTO {

    /**
     * 积分池Id
     */
    @ApiModelProperty(value = "积分池Id")
    private Long id;

    /**
     * 积分池名称
     */
    @ApiModelProperty(value = "积分池名称")
    private String name;

    /**
     * 包含项目集合
     */
    @ApiModelProperty(value = "包含项目集合")
    private List<ProjectBaseDTO> projects;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    @ApiModelProperty(value = "逻辑状态 0:未设置|1:正常|2:冻结|3:删除")
    private Integer bizStatus;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public List<ProjectBaseDTO> getProjects() {
        return this.projects;
    }

    public void setProjects(List<ProjectBaseDTO> projects) {
        this.projects = projects;
    }
}
