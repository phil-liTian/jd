package com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool;

import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectBaseDTO;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 获取积分池列表返回DTO
 *
 * @author gelian
 * @date 2020/9/2 16:29
 */
@ApiModel(value = "获取积分池列表返回DTO")
public class GetBonusPoolPageDTO {
    /**
     * 主键ID
     */
    @ApiModelProperty(value = "主键ID")
    private Long id;

    /**
     * 名称
     */
    @ApiModelProperty(value = "名称")
    private String name;

    /**
     * 状态
     */
    @ApiModelProperty(value = "名称")
    private Integer bizStatus;

    /**
     * 状态描述
     */
    @ApiModelProperty(value = "状态描述")
    private String bizStatusDesc;

    /**
     * 包含项目集合
     */
    @ApiModelProperty(value = "包含项目集合")
    private List<ProjectBaseDTO> projects;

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

    public String getBizStatusDesc() {
        return bizStatusDesc;
    }

    public void setBizStatusDesc(String bizStatusDesc) {
        this.bizStatusDesc = bizStatusDesc;
    }

    public List<ProjectBaseDTO> getProjects() {
        return projects;
    }

    public void setProjects(List<ProjectBaseDTO> projects) {
        this.projects = projects;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
