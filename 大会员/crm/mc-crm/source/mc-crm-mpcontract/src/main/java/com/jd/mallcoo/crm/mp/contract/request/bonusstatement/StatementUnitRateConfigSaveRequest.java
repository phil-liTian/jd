package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.Valid;
import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author zhongjianxian
 * @date 2023-03-14
 */
@ApiModel("保存结算单位分摊比例配置")
public class StatementUnitRateConfigSaveRequest {
    /**
     * 集团ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;
    /**
     * 项目ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目ID", required = true)
    private Long projectId;
    /**
     * 比例配置
     */
    @NotEmpty
    @Valid
    @ApiModelProperty(value = "比例配置", required = true)
    private List<RateConfigDto> rateConfigList;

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

    public List<RateConfigDto> getRateConfigList() {
        return rateConfigList;
    }

    public void setRateConfigList(List<RateConfigDto> rateConfigList) {
        this.rateConfigList = rateConfigList;
    }
}
