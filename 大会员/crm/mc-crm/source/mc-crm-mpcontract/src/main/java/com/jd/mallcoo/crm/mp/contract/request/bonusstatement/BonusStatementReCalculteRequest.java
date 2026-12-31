package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author zhongjianxian
 * @date 2023-03-14
 */
@ApiModel("积分结算单重新计算请求参数类")
public class BonusStatementReCalculteRequest {
    /**
     * 主键id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "积分结算单主键ID", required = true)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
