package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author zhongjianxian
 * @date 2023-03-16
 */
@ApiModel("获取积分结算单元商户列表")
public class GetShopListRequest {
    /**
     * 项目ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目ID",required = true)
    private Long projectId;

    /**
     *结算单元ID
     */
    @ApiModelProperty(value = "结算单元ID")
    private Long unitId;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUnitId() {
        return unitId;
    }

    public void setUnitId(Long unitId) {
        this.unitId = unitId;
    }
}
