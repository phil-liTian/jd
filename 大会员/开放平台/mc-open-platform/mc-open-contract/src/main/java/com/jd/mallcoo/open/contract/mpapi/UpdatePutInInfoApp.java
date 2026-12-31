package com.jd.mallcoo.open.contract.mpapi;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;

public class UpdatePutInInfoApp {

    @ApiModelProperty(value = "应用id")
    @NotEmpty
    private String appId;

    @ApiModelProperty(value = "券规则id")
    @NotNull
    private Long cvrId;

    /**
     * 操作库存(库存增减)
     */
    @ApiModelProperty(value = "操作库存(库存增减)")
    private int operationCount;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @ApiModelProperty(value = "每人最多领取数量（输入数字正整数）")
    @Min(value = 0, message = "每人最多领取数量必须为正整数")
    private int epMaxGet;

    /**
     * 是否开启每人无限领取
     */
    @ApiModelProperty(value = "开启每人无限领取")
    private boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @ApiModelProperty(value = "每日最多领取数量（输入数字正整数）")
    @Min(value = 0, message = "每日最多领取数量必须为正整数")
    private int edMaxGet;

    /**
     * 是否开启每日无限领取
     */
    @ApiModelProperty(value = "开启每日无限领取")
    private boolean isEDMaxGetInfinite;

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public Long getCvrId() {
        return cvrId;
    }

    public void setCvrId(Long cvrId) {
        this.cvrId = cvrId;
    }

    public int getOperationCount() {
        return operationCount;
    }

    public void setOperationCount(int operationCount) {
        this.operationCount = operationCount;
    }

    public int getEpMaxGet() {
        return epMaxGet;
    }

    public void setEpMaxGet(int epMaxGet) {
        this.epMaxGet = epMaxGet;
    }

    public boolean getIsEPMaxGetInfinite() {
        return isEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean isEPMaxGetInfinite) {
        this.isEPMaxGetInfinite = isEPMaxGetInfinite;
    }

    public int getEdMaxGet() {
        return edMaxGet;
    }

    public void setEdMaxGet(int edMaxGet) {
        this.edMaxGet = edMaxGet;
    }

    public boolean getIsEDMaxGetInfinite() {
        return isEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean isEDMaxGetInfinite) {
        this.isEDMaxGetInfinite = isEDMaxGetInfinite;
    }
}
