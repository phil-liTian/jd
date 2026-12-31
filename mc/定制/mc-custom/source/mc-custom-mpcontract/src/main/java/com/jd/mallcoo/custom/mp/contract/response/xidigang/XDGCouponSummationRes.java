package com.jd.mallcoo.custom.mp.contract.response.xidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * 熙地港券核销记录详情响应
 * 
 * @author mallcoo
 * @date 2025-09-25
 */
@ApiModel("熙地港券核销统计响应")
public class XDGCouponSummationRes extends BaseDto {


    @ApiModelProperty("核销数量")
    private Long verificationCount;

    @ApiModelProperty("券成本总金额")
    private BigDecimal couponCostSum;

    @ApiModelProperty("券补贴总金额")
    private BigDecimal couponSubsidySum;


    public Long getVerificationCount() {
        return verificationCount;
    }

    public void setVerificationCount(Long verificationCount) {
        this.verificationCount = verificationCount;
    }

    public BigDecimal getCouponCostSum() {
        return couponCostSum;
    }

    public void setCouponCostSum(BigDecimal couponCostSum) {
        this.couponCostSum = couponCostSum;
    }

    public BigDecimal getCouponSubsidySum() {
        return couponSubsidySum;
    }

    public void setCouponSubsidySum(BigDecimal couponSubsidySum) {
        this.couponSubsidySum = couponSubsidySum;
    }
}