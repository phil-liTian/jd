package com.jd.mallcoo.custom.contract.dto.xtd.exchangePoints;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author : liuxiaoqing45
 * @description 住宅积分转化-积分兑换
 */
public class XTDDoExChangeRequest extends BaseUserIdRequest {

    /**
     * 兑换原积分数
     */
    @ApiModelProperty(value = "兑换原积分数", required = true)
    private Integer bonus;

    public Integer getBonus() {
        return bonus;
    }

    public void setBonus(Integer bonus) {
        this.bonus = bonus;
    }
}