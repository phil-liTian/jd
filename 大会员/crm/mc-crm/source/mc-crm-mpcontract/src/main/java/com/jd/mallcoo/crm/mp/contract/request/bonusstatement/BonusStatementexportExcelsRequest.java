package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author zhongjianxian
 * @date 2023-03-14
 */
@ApiModel("导出积分结算单请求参数类")
public class BonusStatementexportExcelsRequest {
    /**
     * 集团ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;
    /**
     * 会员池ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "会员池ID", required = true)
    private Long bonusPoolId;
    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;
    /**
     * 积分结算单表ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "积分结算单表ID", required = true)
    private Long bonusStatementId;
    /**
     * 导出文件集合 1|积分明细总表 2|积分对账单明细表 3|活动生产积分汇总表 4|消费生产积分汇总表 5|积分结算表 6|历史出账表 7|结算单位表
     */
    @NotEmpty
    @ApiModelProperty(value = "导出文件集合 1|积分明细总表 2|积分对账单明细表 3|活动生产积分汇总表 4|消费生产积分汇总表 5|积分结算表 6|历史出账表 7|结算单位表", required = true)
    private List<Integer> exportFiles;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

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

    public Long getBonusStatementId() {
        return bonusStatementId;
    }

    public void setBonusStatementId(Long bonusStatementId) {
        this.bonusStatementId = bonusStatementId;
    }

    public List<Integer> getExportFiles() {
        return exportFiles;
    }

    public void setExportFiles(List<Integer> exportFiles) {
        this.exportFiles = exportFiles;
    }
}
