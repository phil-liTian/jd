package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;

/**
 * 绿能清零提示响应（首页/明细页）
 */
public class GetClearTipResponse implements Serializable {

    @ApiModelProperty("是否展示清零提示")
    private boolean showTip;

    @ApiModelProperty("实时待清零绿能值")
    private long preClearEnergy;

    @ApiModelProperty("清零执行日 yyyy-MM-dd")
    private String clearDate;

    @ApiModelProperty("提示文案")
    private String tipText;

    public boolean isShowTip() {
        return showTip;
    }

    public void setShowTip(boolean showTip) {
        this.showTip = showTip;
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

    public String getTipText() {
        return tipText;
    }

    public void setTipText(String tipText) {
        this.tipText = tipText;
    }
}
