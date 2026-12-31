package com.jd.mallcoo.custom.contract.dto.xgll;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/6/12 17:54
 * @desc : 文件描述
 */
public class DoExChangeRequest extends BaseUserIdRequest {
    /**
     * 兑换积分
     */
    @ApiModelProperty(value = "兑换积分数(整数)")
    private Integer bonus;

    public Integer getBonus() {
        return bonus;
    }

    public void setBonus(Integer bonus) {
        this.bonus = bonus;
    }
}
