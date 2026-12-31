package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-01-14
 */
@ApiModel
public class BonusStatementExportTaskInsertRequest {
    /**
     * 积分对账单报表id
     */
    @NotNull
    @ApiModelProperty(value = "积分对账单报表id", required = true)
    private Long reportId;

    public Long getReportId() {
        return reportId;
    }

    public void setReportId(Long reportId) {
        this.reportId = reportId;
    }
}
