package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;

/**
 * 对外第三方查询用户实时待清零绿能值响应
 */
public class GetPreClearEnergyResponse implements Serializable {

    @ApiModelProperty("用户ID")
    private long userId;

    @ApiModelProperty("是否有待清零积分")
    private boolean hasPreClearEnergy;

    @ApiModelProperty("实时待清零绿能值")
    private long preClearEnergy;

    @ApiModelProperty("清零执行日 yyyy-MM-dd")
    private String clearDate;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public boolean isHasPreClearEnergy() {
        return hasPreClearEnergy;
    }

    public void setHasPreClearEnergy(boolean hasPreClearEnergy) {
        this.hasPreClearEnergy = hasPreClearEnergy;
    }

    public long getPreClearEnergy() {
        return preClearEnergy;
    }

    public void setPreClearEnergy(long preClearEnergy) {
        this.preClearEnergy = preClearEnergy;
    }

    public String getClearDate() {
        return clearDate;
    }

    public void setClearDate(String clearDate) {
        this.clearDate = clearDate;
    }
}
