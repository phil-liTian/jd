package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.ZeroToNull;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * open平台配置
 *
 * @author YUANCHENGMAN
 * @date 2020-09-01
 */
@ApiModel("开放平台配置")
@ZeroToNull
public class OpenConfigDTO extends DTOBase {
    /**
     * 集团ID from organize id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 项目D from project id
     */
    @ZeroToNull
    @ApiModelProperty(value = "项目D")
    private Long projectId;

    /**
     * 开放平台类型 0:未设置|1:mallcoo
     */
    @ApiModelProperty(value = "开放平台类型 0:未设置|1:mallcoo")
    private Integer platformType;

    /**
     * 配置
     */
    @ApiModelProperty(value = "配置")
    private OpenConfigItemDTO configItems;

    /**
     * 层级
     */
    @ApiModelProperty(value = "层级，1-系统层，2-集团层，3-项目层")
    private Integer level;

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

    public Integer getPlatformType() {
        return platformType;
    }

    public void setPlatformType(Integer platformType) {
        this.platformType = platformType;
    }

    public OpenConfigItemDTO getConfigItems() {
        return configItems;
    }

    public void setConfigItems(OpenConfigItemDTO configItems) {
        this.configItems = configItems;
    }

    public Integer getLevel() {
        if(this.getProjectId() != null && this.getProjectId() > 0){
            return 3;
        }
        if(this.getGroupId() != null && this.getGroupId() > 0){
            return 2;
        }
        return 1;
    }
}
