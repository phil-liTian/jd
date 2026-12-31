package com.jd.mallcoo.service.inner.contract.v1.taskz.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("券状态更新模块")
public class UploadCardVoucherUseStatuModel {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "验证码（券平台自己的码）", required = false)
    private String VCode;

    @ApiModelProperty(value = "券平台类别", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "使用状态（单券状态）", required = false)
    private int UseState;

    @ApiModelProperty(value = "操作来源", required = false)
    private int ChangeChannel;

    @ApiModelProperty(value = "变更平台", required = false)
    private int ChangePlatform;

    @ApiModelProperty(value = "变更人ID【必传】", required = true)
    private long OperatorID;

    @ApiModelProperty(value = "变更人名称【必传】", required = true)
    private String OperatorName;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int PlatformType) {
        this.PlatformType = PlatformType;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int UseState) {
        this.UseState = UseState;
    }

    public int getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(int ChangeChannel) {
        this.ChangeChannel = ChangeChannel;
    }

    public int getChangePlatform() {
        return ChangePlatform;
    }

    public void setChangePlatform(int ChangePlatform) {
        this.ChangePlatform = ChangePlatform;
    }

    public long getOperatorID() {
        return OperatorID;
    }

    public void setOperatorID(long OperatorID) {
        this.OperatorID = OperatorID;
    }

    public String getOperatorName() {
        return OperatorName;
    }

    public void setOperatorName(String OperatorName) {
        this.OperatorName = OperatorName;
    }
}
