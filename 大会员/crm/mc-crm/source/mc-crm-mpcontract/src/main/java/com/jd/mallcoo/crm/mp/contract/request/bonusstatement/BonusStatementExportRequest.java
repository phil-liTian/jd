package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2023-03-21
 */
@ApiModel
public class BonusStatementExportRequest {
    @ApiModelProperty(value = "集团ID",required = true)
    private Long groupId;

    @ApiModelProperty(value = "会员池ID",required = true)
    private Long bonusPoolId;

    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    @ApiModelProperty(value = "积分结算单表ID",required = true)
    private Long bonusStatementId;

    @ApiModelProperty(value = "导出文件集合 1|积分明细总表 2|积分对账单明细表 3|活动生产积分汇总表 4|消费生产积分汇总表 5|积分结算表 6|历史出账表 7|结算单位表",required = true)
    private List<Integer> exportFiles;
}
