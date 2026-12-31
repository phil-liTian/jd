package com.jd.mallcoo.custom.mp.contract.request.xidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 熙地港券核销记录详情查询请求
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@ApiModel("熙地港券核销统计查询请求")
public class XDGCouponSummationRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "结算单ID", required = true)
    @NotNull(message = "结算单ID不能为空")
    private Long settlementId;

    public Long getSettlementId() {
        return settlementId;
    }

    public void setSettlementId(Long settlementId) {
        this.settlementId = settlementId;
    }

}