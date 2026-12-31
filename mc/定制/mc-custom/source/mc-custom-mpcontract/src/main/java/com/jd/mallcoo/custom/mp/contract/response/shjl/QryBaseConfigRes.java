package com.jd.mallcoo.custom.mp.contract.response.shjl;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Autor： ygm
 * @date： 2022/2/24
 * @description：
 */
public class QryBaseConfigRes extends BaseDto {

    /**
     * 提现说明设置
     */
    @ApiModelProperty(value = "提现说明设置")
    private String withdrawalDescription;

    /**
     * 金币兑换比例
     */
    @ApiModelProperty(value = "金币兑换比例")
    private Integer goldCoinsRatio;

    public String getWithdrawalDescription() {
        return withdrawalDescription;
    }

    public void setWithdrawalDescription(String withdrawalDescription) {
        this.withdrawalDescription = withdrawalDescription;
    }

    public Integer getGoldCoinsRatio() {
        return goldCoinsRatio;
    }

    public void setGoldCoinsRatio(Integer goldCoinsRatio) {
        this.goldCoinsRatio = goldCoinsRatio;
    }
}
