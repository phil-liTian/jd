package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author zhongjianxian
 * @date 2023-03-14
 */
@ApiModel("获取结算单元")
public class StatementUnitGetRequest {
    /**
     * 主键Id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "结算单元主键id", required = true)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
