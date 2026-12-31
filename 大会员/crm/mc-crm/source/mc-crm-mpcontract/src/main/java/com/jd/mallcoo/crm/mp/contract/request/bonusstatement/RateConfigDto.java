package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import java.math.BigDecimal;

/**
 * @author zhongjianxian
 * @date 2023-03-14
 */
@ApiModel("比例配置")
public class RateConfigDto {
    /**
     *积分分摊比例
     */
    @ApiModelProperty("积分分摊比例")
    @Min(0)
    private BigDecimal rate;
    /**
     *结算单位Id
     */
    @ApiModelProperty("结算单位Id")
    private long unitId;
    /**
     *结算单位类型 1|项目默认 2|结算单位
     */
    @ApiModelProperty("结算单位类型 1|项目默认 2|结算单位")
    private Integer unitType;

    public BigDecimal getRate() {
        return rate;
    }

    public void setRate(BigDecimal rate) {
        this.rate = rate;
    }

    public long getUnitId() {
        return unitId;
    }

    public void setUnitId(long unitId) {
        this.unitId = unitId;
    }

    public Integer getUnitType() {
        return unitType;
    }

    public void setUnitType(Integer unitType) {
        this.unitType = unitType;
    }
}
