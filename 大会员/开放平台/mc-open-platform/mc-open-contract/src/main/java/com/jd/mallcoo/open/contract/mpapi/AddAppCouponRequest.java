package com.jd.mallcoo.open.contract.mpapi;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.List;

public class AddAppCouponRequest {

    /**
     * 开发者ID
     */
    @ApiModelProperty("开发者ID")
    @NotNull(message = "开发者ID不能为空")
    private Long devId;

    /**
     * 应用ID
     */
    @NotBlank(message = "应用ID不能为空")
    @ApiModelProperty("应用ID")
    private String appId;

    /**
     * 应用名称
     */
    @NotBlank(message = "应用名称不能为空")
    @ApiModelProperty("应用名称")
    private String name;

    /**
     * 投放信息集合
     */
    @NotEmpty(message = "券投放信息集合不能为空")
    @ApiModelProperty("券投放信息集合")
    private List<AddPutInInfoApp> putInfoList;

    @NotNull(message = "商场ID不能为空")
    @ApiModelProperty("商场ID")
    public Long mallId;

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<AddPutInInfoApp> getPutInfoList() {
        return putInfoList;
    }

    public void setPutInfoList(List<AddPutInInfoApp> putInfoList) {
        this.putInfoList = putInfoList;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }
}
