package com.jd.paas.custom.mp.contract.request.point;


import com.jd.paas.custom.mp.contract.request.xadyc.IdRequest;
import com.jd.paas.custom.mp.contract.response.dto.point.IntegralDeductionGlobalConfigDto;
import java.util.List;

public class SaveDeductionConfigRequest extends IdRequest {

    // 会员年度抵扣次数限制配置
    private List<IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto> yearlyDeductionLimits;

    // 店铺月度抵扣金额限制配置
    private List<IntegralDeductionGlobalConfigDto.ShopMonthlyLimitDto> shopMonthlyLimits;

    /// <summary>
    /// 付费会员
    /// </summary>
    private boolean payingMember;

    /**
     * 付费会员 次数限制
     */
    private Integer vipLimit;

    public List<IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto> getYearlyDeductionLimits() {
        return yearlyDeductionLimits;
    }

    public void setYearlyDeductionLimits(List<IntegralDeductionGlobalConfigDto.IntegralDeductionCardLimitDto> yearlyDeductionLimits) {
        this.yearlyDeductionLimits = yearlyDeductionLimits;
    }

    public List<IntegralDeductionGlobalConfigDto.ShopMonthlyLimitDto> getShopMonthlyLimits() {
        return shopMonthlyLimits;
    }

    public void setShopMonthlyLimits(List<IntegralDeductionGlobalConfigDto.ShopMonthlyLimitDto> shopMonthlyLimits) {
        this.shopMonthlyLimits = shopMonthlyLimits;
    }

    public boolean isPayingMember() {
        return payingMember;
    }

    public void setPayingMember(boolean payingMember) {
        this.payingMember = payingMember;
    }

    public Integer getVipLimit() {
        return vipLimit;
    }

    public void setVipLimit(Integer vipLimit) {
        this.vipLimit = vipLimit;
    }
}
