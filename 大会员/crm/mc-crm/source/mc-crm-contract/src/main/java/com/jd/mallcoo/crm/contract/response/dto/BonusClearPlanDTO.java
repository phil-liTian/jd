package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-03-08
 */
@ApiModel
public class BonusClearPlanDTO {
    /**
     * 用户id
     */
    @ApiModelProperty("用户id")
    private long userId;

    /**
     * 剩余总积分值
     */
    @ApiModelProperty("剩余总积分值")
    private BigDecimal totalUsableBonus;

    /**
     * 积分清零明细
     */
    @ApiModelProperty("积分清零明细")
    private List<BonusClearPlanDetail> list;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public BigDecimal getTotalUsableBonus() {
        return totalUsableBonus;
    }

    public void setTotalUsableBonus(BigDecimal totalUsableBonus) {
        this.totalUsableBonus = totalUsableBonus;
    }

    public List<BonusClearPlanDetail> getList() {
        return list;
    }

    public void setList(List<BonusClearPlanDetail> list) {
        this.list = list;
    }
}
