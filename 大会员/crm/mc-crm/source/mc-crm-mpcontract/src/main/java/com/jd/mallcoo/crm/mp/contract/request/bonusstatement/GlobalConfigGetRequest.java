package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author zhongjianxian
 * @date 2023-03-14
 */
@ApiModel("获取全局配置请求参数类")
public class GlobalConfigGetRequest {
    /**
     * 会员池ID
     */
    @NotNull
    @ApiModelProperty(value = "会员池ID", required = true)
    private Long bonusPoolId;
    /**
     * 项目ID，注：不传或者传0时，表示查询集团层全局配置
     */
    @ApiModelProperty(value = "项目ID，注：不传或者传0时，表示查询集团层全局配置")
    private Long projectId;

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
